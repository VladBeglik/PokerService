using System.Security.AccessControl;
using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.Domain;

namespace Poker.App.Lobbies.Commands;

internal class Run2RoundInProcCommand : IRequest
{
    public int LobbyId { get; init; }
}

internal class Run2RoundInProcCommandHandler : IRequestHandler<Run2RoundInProcCommand>
{
    #region Fields
    readonly ILogger<Run2RoundInProcCommandHandler> _logger;
    readonly IClock _clock;
    readonly IClientHub _clientHub;
    readonly ILobbyState _lobbyState;
    readonly IMediator _mediator;
    #endregion

    #region Ctor
    public Run2RoundInProcCommandHandler(IClientHub notificationHandler, IClock clock, ILogger<Run2RoundInProcCommandHandler> logger, ILobbyState lobbyState, IMediator mediator)
    {
        _clientHub = notificationHandler;
        _clock = clock;
        _logger = logger;
        _lobbyState = lobbyState;
        _mediator = mediator;
    }
    #endregion


    public async Task<Unit> Handle(Run2RoundInProcCommand r, CancellationToken ct)
    {
        var lobby = await _lobbyState.GetLobby(r.LobbyId);

        var round = _lobbyState.GetCurrentRound(r.LobbyId);

        if (round == default)
            return Unit.Value;

        //Примечание. Не нужно проверять на завершение игры, т.к. эта проверка будет в уходе из-за стола

        await GiveCardsToPlayer(lobby, round);

        await MakeStradle(round);

        round.Phase = RoundPhase.InProc;

        await _mediator.Send(new Run3RoundOfBettingCommand { LobbyId = lobby.Id });

        return Unit.Value;
    }

    public async Task MakeStradle(Round round)
    {
        var stradlePlayer = default(RoundPlayer);
        var isStraddle = false;
        var isMississippiStraddle = false;
        if (round.RoundPlayers.Count > 2)
        {
            if (round.Lobby!.IsMississippiStraddleAllowed)
            {
                var bSeatNumber = round.Blinds.FirstOrDefault(_ => _.Straddle.HasFlag(Straddle.Mississippi));
                if (bSeatNumber != default && bSeatNumber.RoundPlayer != default)
                {
                    stradlePlayer = bSeatNumber.RoundPlayer;
                    if (stradlePlayer.StraddleMove == StraddleMove.Accepted)
                    {
                        isMississippiStraddle = true;
                    }
                    else
                    {
                        stradlePlayer = null;
                    }
                }
            }
        }
        if (round.RoundPlayers.Count > 3)
        {
            if (round.Lobby!.IsStraddleAllowed)
            {
                //сначала провряем страдл
                var bbSeatNumber = round.Blinds!.FirstOrDefault(_ => _.Straddle.HasFlag(Straddle.General));

                if (bbSeatNumber != default && bbSeatNumber.RoundPlayer != default)
                {
                    if (bbSeatNumber.RoundPlayer.StraddleMove == StraddleMove.Accepted)
                    {
                        if (isMississippiStraddle)
                        {
                            if (stradlePlayer != default)
                            {
                                stradlePlayer.StraddleMove = StraddleMove.Declared;
                            }
                            isMississippiStraddle = false;
                        }
                        isStraddle = true;
                        stradlePlayer = bbSeatNumber.RoundPlayer;
                    }
                }
            }
        }

        if (stradlePlayer != null && stradlePlayer.Player!.Stack >= round.Lobby.BigBlind * 2 && stradlePlayer.FixedBet == 0)
        {
            stradlePlayer.FixedBet = round.Lobby.BigBlind * 2;
            stradlePlayer.Player.Stack -= stradlePlayer.FixedBet;
            round.WasStradle = true;

            if (round.MaxFixedBet < stradlePlayer.FixedBet)
            {
                round.PreMaxFixedBet = round.MaxFixedBet;
                round.MaxFixedBet = stradlePlayer.FixedBet;
            }

            stradlePlayer.FixedActionType = isStraddle ? PlayerActionType.Straddle : PlayerActionType.MissisipiStradle;
            await _clientHub.BetMade(BetMadeVm.Map(stradlePlayer));
        }
    }

    /// <summary>
    /// Раздать карты игрокам
    /// </summary>
    private async Task GiveCardsToPlayer(Lobby lobby, Round round)
    {
        var cardsCount = lobby.GameType == GameTypeSys.Omaha ? 4 : 2;
        var cards = RangesGenerator.Generate(cardsCount * round.RoundPlayers!.Count, 52);

        round.UsedCards = new HashSet<byte>(cardsCount * round.RoundPlayers!.Count + 5);

        for (var i = 0; i < round.RoundPlayers.Count; i++)
        {
            var roundPlayer = round.RoundPlayers[i];
            if(!roundPlayer.IsLeave)
            {
                roundPlayer.Cards = cards[(i * cardsCount)..(i * cardsCount + cardsCount)];
                await _clientHub.PlayerGivenCards(PlayerGivenCardsVm.Map(lobby.Id, roundPlayer));
                round.UsedCards.AddRange(roundPlayer.Cards);
            }
        }
    }
}
