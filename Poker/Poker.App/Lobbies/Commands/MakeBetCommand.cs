using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.Domain;

namespace Poker.App.Lobbies.Commands;

/// <summary>
/// Сделать ставку (для игрока) во время своего хода
/// </summary>
/// <remarks>Ставка принимается только в момент своего хода</remarks>
public class MakeBetCommand : IRequest
{
    public PlayerActionType PlayerActionType { get; set; }
    public string? UserId { get; set; }
    public int LobbyId { get; init; }
    public decimal? FixedBet { get; init; }

    public int MoveId { get; init; }
    public string? UserLocale { get; set; }
}

public class MakeBetCommandHandler : IRequestHandler<MakeBetCommand>
{
    #region Fields
    readonly ILobbyState _lobbyState;
    readonly ILogger<MakeBetCommandHandler> _logger;
    readonly IClientHub _clientHub;
    readonly IClock _clock;
    readonly IMediator _mediator;
    readonly ILobbyQueue _lobbyQueue;
    #endregion

    #region Ctor
    public MakeBetCommandHandler(ILobbyState lobbyState, ILobbyQueue lobbyQueue, ILogger<MakeBetCommandHandler> logger, IClock clock, IClientHub clientHub, IMediator mediator)
    {
        _lobbyState = lobbyState;
        _logger = logger;
        _clock = clock;
        _clientHub = clientHub;
        _mediator = mediator;
        _lobbyQueue = lobbyQueue;
    }
    #endregion

    public async Task<Unit> Handle(MakeBetCommand r, CancellationToken ct)
    {
        try
        {
            var round = _lobbyState.GetCurrentRound(r.LobbyId);

            if (round == null)
                return Unit.Value;

            var roundPlayer = round.RoundPlayers.FirstOrDefault(_ => _.UserId == r.UserId);

            if (roundPlayer == null //только для текущих игроков в раунде
                || roundPlayer.IsLeave //после "встать из-за стола" ставки не принимаются
                || round.CurrMoveId != r.MoveId //ход должен быть актуальным
                || round.CurrMoverUserId != r.UserId)//если делает ставку не текущий игрок
                return Unit.Value;

            await MakeBet(r, round, roundPlayer);

            if(roundPlayer.FixedBet > round.MaxFixedBet)
            {
                round.PreMaxFixedBet = round.MaxFixedBet;
                round.MaxFixedBet = roundPlayer.FixedBet;

                var prebets = _lobbyState.GetAllPrebets(round.LobbyId);

                var nextMoveId = round.CurrMoveId + 1;

                //Некоторые предварительные ставки не теряют актуальности даже после RAISE
                foreach (var prebet in prebets!)
                {
                    if(prebet.MoveId == round.CurrMoveId)
                    {
                        if(prebet.ActionType == PlayerActionType.WillBeCallAnyway
                            || prebet.ActionType == PlayerActionType.WillBeFoldOrCheck
                            || prebet.ActionType == PlayerActionType.WillBeFold)
                        {
                            prebet.MoveId = nextMoveId;

                            if (prebet.ActionType == PlayerActionType.WillBeFoldOrCheck)
                                prebet.ActionType = PlayerActionType.WillBeFold;
                        }
                    }
                }

                round.CurrMoveId = nextMoveId;

                foreach(var player in round.RoundPlayers)
                {
                    if (player != roundPlayer
                        && player.FixedActionType != PlayerActionType.AllIn && player.FixedActionType != PlayerActionType.Fold)
                    {
                        player.FixedActionType = default;
                    }
                }
            }

            if(IsRoundOfBettingCompleted(round))
            {
                //Раунд оканчивается в двух случаях:
                //1. Остается 1 игрок, остальные ливают или в фолдят
                //2. Это был последний круг (ривер)
                //3. Или все пошли в All-in или Fold
                if(round.Phase == RoundPhase.River)
                {
                    await _mediator.Send(new Run4RoundComplectionCommand { LobbyId = round.LobbyId });
                }
                else if(!round.RoundPlayers.Where(_ => !_.IsLeave && _.FixedActionType != PlayerActionType.Fold).Skip(1).Any())
                {
                    await _mediator.Send(new Run4RoundComplectionCommand { LobbyId = round.LobbyId });
                }
                else if (round.RoundPlayers.All(_ => !_.IsLeave
                        && _.FixedActionType is PlayerActionType.Fold or PlayerActionType.AllIn or PlayerActionType.Bet
                            or PlayerActionType.Call or PlayerActionType.Raise)
                         && round.RoundPlayers.Count(_ => _.FixedActionType == PlayerActionType.AllIn) > 0)
                {
                    await _mediator.Send(new Run4RoundComplectionCommand { LobbyId = round.LobbyId });
                }
                else
                {
                    await _mediator.Send(new Run3RoundOfBettingCommand { LobbyId = round.LobbyId });
                }
            }
            else
            {
                await RegisterPlayerMove(round, roundPlayer);
            }

            return Unit.Value;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public bool IsRoundOfBettingCompleted(Round round)
    {
        if(!round.RoundPlayers.Where(_ => _.FixedActionType != PlayerActionType.Fold && !_.IsLeave).Skip(1).Any())
            return true;

        return !round.RoundPlayers.Any(_ => !_.IsLeave && (_.FixedActionType == default || _.FixedActionType == PlayerActionType.Straddle
                                                                               ||  _.FixedActionType == PlayerActionType.MissisipiStradle));
    }

    public async Task RegisterPlayerMove(Round round, RoundPlayer oldMover)
    {
        var nextPlayer = DeterminePlayerCurrentMove(round, oldMover);

        if (nextPlayer == default)
            return;

        round.CurrMoverUserId = nextPlayer.UserId;
        await _clientHub.PlayerTurn(PlayerTurnVm.Map(round.LobbyId, nextPlayer, round, round.CurrMoveId, _clock.GetNow()));

        var preBet = _lobbyState.GetPreBet(round.LobbyId, nextPlayer.UserId);

        if(BetExtensions.CheckPreBetAndGenerateMakeBetCommand(round, nextPlayer, preBet, out var makeBetCommand))
        {
            await _mediator.Send(makeBetCommand);
        }
        else
        {
            _lobbyQueue.Add(round.LobbyId, makeBetCommand, nextPlayer.MoveTimePerMs);
        }
    }

    private RoundPlayer? DeterminePlayerCurrentMove(Round round, RoundPlayer oldMover)
    {
        var lastSeatNumberTrigger = false;
        for (var i = 0; ; i++)
        {
            if (i == round.RoundPlayers.Count)
                i = 0;

            var player = round.RoundPlayers[i];

            if (!lastSeatNumberTrigger)
            {
                if (player.SeatNumber == oldMover.SeatNumber)
                    lastSeatNumberTrigger = true;
            }
            else if (!player.IsLeave && (player.FixedActionType == default
                     || player.FixedActionType == PlayerActionType.MissisipiStradle || player.FixedActionType == PlayerActionType.Straddle))
            {
                return player;
            }
            else if (player.SeatNumber == oldMover.SeatNumber)
                return default;
        }
    }

    public async Task MakeBet(MakeBetCommand r, Round round, RoundPlayer roundPlayer)
    {
        switch (r.PlayerActionType)
        {
            case PlayerActionType.Bet:
            case PlayerActionType.Raise:
                if (r.FixedBet > round.MaxFixedBet)
                {
                    if (roundPlayer.Player!.Stack <= r.FixedBet - roundPlayer.FixedBet)
                    {
                        roundPlayer.FixedActionType = PlayerActionType.AllIn;
                        //ставка за столом пополняется на сумму стека игрока
                        roundPlayer.FixedBet += roundPlayer.Player!.Stack;
                        //стек игрока обнуляется
                        roundPlayer.Player.Stack = 0;
                    }
                    else
                    {
                        roundPlayer.FixedActionType = r.PlayerActionType;
                        roundPlayer.Player.Stack -= (r.FixedBet.Value - roundPlayer.FixedBet);
                        roundPlayer.FixedBet = r.FixedBet.Value;
                    }
                }
                else
                {
                    //Признак неккоректного запроса
                    roundPlayer.FixedActionType = PlayerActionType.Fold;
                }
                break;
            case PlayerActionType.AllIn:
            case PlayerActionType.Call when roundPlayer.Player!.Stack <= round.MaxFixedBet - roundPlayer.FixedBet:
                roundPlayer.FixedActionType = PlayerActionType.AllIn;
                //ставка за столом пополняется на сумму стека игрока
                roundPlayer.FixedBet += roundPlayer.Player!.Stack;
                //стек игрока обнуляется
                roundPlayer.Player.Stack = 0;
                break;
            case PlayerActionType.Call:
                roundPlayer.FixedActionType = PlayerActionType.Call;
                //стек игрока уменьшается на разницу между максимальной ставкой в раунде и предыдущей ставкой игрока
                roundPlayer.Player.Stack -= (round.MaxFixedBet - roundPlayer.FixedBet);
                roundPlayer.FixedBet = round.MaxFixedBet;
                break;
            case PlayerActionType.Fold:
                roundPlayer.FixedActionType = PlayerActionType.Fold;
                break;
            case PlayerActionType.Check:
            default:
                if (roundPlayer.FixedBet != round.MaxFixedBet)
                    roundPlayer.FixedActionType = PlayerActionType.Fold;
                else
                    roundPlayer.FixedActionType = PlayerActionType.Check;
                break;
        }

        await _clientHub.BetMade(BetMadeVm.Map(roundPlayer));
    }
}
