using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollection;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Commands;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.App.NoLImitHoldem.Models;
using Poker.App.WaitList.Commands;
using Poker.Domain;

namespace Poker.App.Sessions.Commands;

/// <summary>
/// Закрыть сессию
/// </summary>
/// <remarks>Данная команда обрабатывается только в очереди запросов!</remarks>
public class CloseSessionCommand : IRequest
{
    public string? UserId { get; set; }
    public string? UserLocale { get; set; }
    public int LobbyId { get; set; }
}

public class CloseSessionCommandHandler : IRequestHandler<CloseSessionCommand>
{
    #region Fields
    readonly IClientHub _clientHub;
    readonly ILobbyState _lobbyState;
    readonly IKafkaProducer _kafkaProducer;
    readonly IClock _clock;
    readonly IPokerDbContext _ctx;
    readonly IMediator _mediator;
    readonly ILobbyQueue _lobbyQueue;
    #endregion

    #region Ctor
    public CloseSessionCommandHandler(IMediator mediator, IClientHub clientHub, IKafkaProducer kafkaProducer, IClock clock, IPokerDbContext ctx, ILobbyState lobbyState, ILobbyQueue lobbyQueue)
    {
        _clientHub = clientHub;
        _kafkaProducer = kafkaProducer;
        _clock = clock;
        _ctx = ctx;
        _lobbyState = lobbyState;
        _mediator = mediator;
        _lobbyQueue = lobbyQueue;
    }
    #endregion

    public async Task<Unit> Handle(CloseSessionCommand r, CancellationToken ct)
    {
        var players = _lobbyState.GetPlayers(r.LobbyId);
        var player = players.FirstOrDefault(_ => _.IsReservation && _.UserId == r.UserId);
        if (player == default)
        {
            var session = await CloseDbSession(r);

            await RemovePlayerFromTable(r, session.Id);
        }
        else
        {
            await RemovePlayerFromTable(r, player.SessionId);
        }

        await SendNewPrevStraddles(r);

        await _ctx.SaveChangesAsync();

        return Unit.Value;
    }

    public async Task RemovePlayerFromTable(CloseSessionCommand r, string sessionId)
    {
        var players = _lobbyState.GetPlayers(r.LobbyId);
        var player = players
            .FirstOrDefault(_ => _.SessionId == sessionId);

        if (player == default)
            return;

        var currRound = _lobbyState.GetCurrentRound(r.LobbyId);

        if (currRound != default)
        {
            var roundPlayer = currRound.RoundPlayers.FirstOrDefault(_ => _.Player == player);

            if (roundPlayer != default)
            {
                var hisTurn = currRound.CurrMoverUserId == r.UserId;

                if (hisTurn)
                {
                    await _mediator.Send(new MakeBetCommand
                    {
                        LobbyId = currRound.LobbyId,
                        MoveId = currRound.CurrMoveId,
                        PlayerActionType = PlayerActionType.Fold,
                        UserId = r.UserId,
                        UserLocale = r.UserLocale
                    });
                }

                roundPlayer.IsLeave = true;
                currRound.Bank += roundPlayer.FixedBet;
                roundPlayer.FixedBet = 0;
                currRound.RoundPlayers.Remove(roundPlayer);
                if (currRound.RoundPlayers.Count < 2)
                {
                    if (currRound.Phase is not (RoundPhase.Showdown or RoundPhase.RoundCompletionWithoutShowdown))
                    {
                        await _mediator.Send(new Run4RoundComplectionCommand {LobbyId = currRound.LobbyId});
                    }
                }
            }
        }

        players.Remove(player);

        await _kafkaProducer.PlayerHasMovedToLobby(new PlayerHasMovedToLobbyDto
        {
            UserId = r.UserId,
            LobbyId = r.LobbyId,
            //IsGameOn = isGameOn,
            MoveType = PlayerHasMovedToLobbyDto.Types.MoveType.ToLeaveTheTable,
            DateTime = _clock.GetNow()
        });

        await _kafkaProducer.LobbyPlayersCountChange(new LobbyPlayersCountChangeDto
        {
            LobbyId = r.LobbyId,
            Count = players.Count
        });

        await _clientHub.PlayerLeftTable(r.LobbyId, r.UserId!);

        await AddPlayerToTableFromWaitList(r.LobbyId, players, player.SeatNumber);
    }

    /// <summary>
    /// Посадить за стол игрока из списка ожидания
    /// </summary>
    private async Task AddPlayerToTableFromWaitList(int lobbyId, List<Player> players, int seatNumber)
    {
        var waitingUser = _lobbyState.GetFirstOrDefaultWaitingUser(lobbyId);
        if (waitingUser != null)
        {
            players.Add(new Player
            {
                IsReservation = true,
                LobbyId = lobbyId,
                SeatingTime = _clock.GetNow(),
                SeatNumber = seatNumber,
                UserId = waitingUser.UserId,
            });
            _lobbyState.RemoveFromWaitList(waitingUser);
            await _clientHub.SeatReserved(lobbyId, waitingUser.UserId, seatNumber);

            _lobbyQueue.Add(lobbyId, new RemoveFromWaitListCommand
            {
                LobbyId = lobbyId,
                UserId = waitingUser.UserId
            }, 60_000);
        }
    }

    public bool IsRoundOfBettingCompleted(Round round)
    {
        return round.RoundPlayers.All(_ => _.FixedActionType == PlayerActionType.Fold
            || _.FixedActionType == PlayerActionType.AllIn
            || (_.FixedActionType == default || _.IsLeave)
            || round.MaxFixedBet == round.MaxFixedBet);
    }

    public async Task SendNewPrevStraddles(CloseSessionCommand r)
    {
        var currRound = _lobbyState.GetCurrentRound(r.LobbyId);
        var lobby = await _lobbyState.GetLobby(r.LobbyId);
        if (currRound != default)
        {
            StraddleExtensions.SetStradlesInTheNextRound(lobby, currRound);
            var blinds =
                currRound.Blinds.Where(_ =>
                    _.Straddle is Straddle.GeneralInTheNextRound or Straddle.MississippiInTheNextRound).ToList();

            await _clientHub.ChangeNextRoundStraddles(ChangePrevStraddlesVm.Map(blinds));
        }
    }

    public async Task<Session> CloseDbSession(CloseSessionCommand r)
    {
        var session = await _ctx.Sessions
            .Include(x => x.Lobby)
            .Where(_ => _.LobbyId == r.LobbyId && _.UserId == r.UserId && !_.IsDeleted)
            .FirstOrDefaultAsync();

        if (session == null || session.IsDeleted)
            //throw new Exception();
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Player.NotFound(r.UserLocale));

        session.IsDeleted = true;
        session.EndDateTime = _clock.GetNow();

        return session;
    }
}
