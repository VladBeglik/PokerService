using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.Domain;

namespace Poker.App.Lobbies.Commands;

internal class Run3RoundOfBettingCommand : IRequest
{
    public int LobbyId { get; set; }
}
internal class Run3RoundOfBettingCommandHandler : IRequestHandler<Run3RoundOfBettingCommand>
{
    #region Fields
    readonly IClock _clock;
    readonly IClientHub _clientHub;
    readonly ILobbyState _lobbyState;
    readonly ILobbyQueue _lobbyQueue;
    readonly ILogger<Run3RoundOfBettingCommandHandler> _logger;
    #endregion

    #region Ctor
    public Run3RoundOfBettingCommandHandler(IClientHub clientHub, IClock clock, ILobbyState lobbyState, ILobbyQueue lobbyQueue, ILogger<Run3RoundOfBettingCommandHandler> logger)
    {
        _clientHub = clientHub;
        _clock = clock;
        _lobbyState = lobbyState;
        _lobbyQueue = lobbyQueue;
        _logger = logger;
    }
    #endregion

    public async Task<Unit> Handle(Run3RoundOfBettingCommand r, CancellationToken cancellationToken)
    {
        var round = _lobbyState.GetCurrentRound(r.LobbyId);

        if (round == default)
            return Unit.Value;

        if (round.Phase == RoundPhase.River)
            return Unit.Value;

        round.Phase = (RoundPhase)((int)round.Phase + 1);

        if(round.Phase != RoundPhase.PreFlop)
        {
            RoundExtentions.CleanOldRoundForBettingState(round);
            await RoundExtentions.GiveCardsOnTable(_clientHub ,round);
        }

        //зарегистрировать первых ход игрока в раунде торгов
        await RegisterPlayerMove(round);

        return Unit.Value;
    }

    public async Task RegisterPlayerMove(Round round)
    {
        var roundPlayer = DeterminePlayerCurrentMove(round);
        round.CurrMoverUserId = roundPlayer.UserId;
        round.CurrMoveId++;
        await _clientHub.PlayerTurn(PlayerTurnVm.Map(round.LobbyId, roundPlayer, round, round.CurrMoveId, _clock.GetNow()));
        _lobbyQueue.Add(round.LobbyId, new MakeBetCommand { LobbyId = round.LobbyId, UserId = roundPlayer.UserId, MoveId = round.CurrMoveId }, roundPlayer.MoveTimePerMs);
    }

    public RoundPlayer DeterminePlayerCurrentMove(Round round)
    {
        var lastSeatNumber = 0;

        if(round.Phase == RoundPhase.PreFlop)
        {
            if(round.WasStradle)
            {
                lastSeatNumber = round.RoundPlayers.First(x => x.StraddleMove == StraddleMove.Accepted).SeatNumber;
            }
            else
            {
                lastSeatNumber = round.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.BigBlind)).SeatNumber;
            }
        }
        else
        {
            lastSeatNumber = round.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.Button)).SeatNumber;
        }

        var player = round.RoundPlayers.FirstOrDefault(_ => _.SeatNumber > lastSeatNumber && !_.IsLeave
            && _.FixedActionType != PlayerActionType.Fold && _.FixedActionType != PlayerActionType.AllIn);
        player ??= round.RoundPlayers.First(_ => !_.IsLeave
            && _.FixedActionType != PlayerActionType.Fold && _.FixedActionType != PlayerActionType.AllIn);

        return player;
    }

    public void CleanOldRoundFoBettingStateV2(Round round)
    {
        var lastBankTopUp = 0M;
        var lastBank = round.Banks.LastOrDefault();
        var bankTopUps = default(List<decimal>);

        foreach (var player in round.RoundPlayers.OrderBy(_ => _.FixedBet))
        {
            if (player.FixedActionType == PlayerActionType.AllIn && player.FixedBet != 0)
            {
                if (lastBankTopUp == default)
                {
                    lastBankTopUp = player.FixedBet;
                    lastBank += player.FixedBet;
                }
                else if (lastBankTopUp < player.FixedBet)
                {
                    bankTopUps ??= new List<decimal>();
                    bankTopUps.Add(player.FixedBet - lastBankTopUp);
                }
            }
            round.Bank += player.FixedBet;
            player.Pot += player.FixedBet;
            player.FixedBet = 0;

            if (player.FixedActionType is not (PlayerActionType.AllIn or PlayerActionType.Fold))
            {
                player.FixedActionType = default;
            }
        }

        round.MaxFixedBet = default;
        round.PreMaxFixedBet = default;
    }
}
