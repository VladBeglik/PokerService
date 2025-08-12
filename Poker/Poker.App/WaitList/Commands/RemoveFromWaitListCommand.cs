using Microsoft.EntityFrameworkCore;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Sessions.Commands;
using Poker.App.WaitList.Models;
using Poker.Domain;

namespace Poker.App.WaitList.Commands;
public class RemoveFromWaitListCommand : IRequest
{
    public int LobbyId { get; set; }

    public string? UserId { get; set; }
}

public class RemoveFromWaitListCommandHandler : IRequestHandler<RemoveFromWaitListCommand>
{
    readonly ILobbyState _lobbyState;
    readonly IClock _clock;
    readonly IClientHub _clientHub;
    readonly ILobbyQueue _lobbyQueue;
    public RemoveFromWaitListCommandHandler(IClock clock, ILobbyState lobbyState, IClientHub clientHub, ILobbyQueue lobbyQueue)
    {
        _clock = clock;
        _lobbyState = lobbyState;
        _clientHub = clientHub;
        _lobbyQueue = lobbyQueue;
    }

    public async Task<Unit> Handle(RemoveFromWaitListCommand r, CancellationToken cancellationToken)
    {
        var waitingUser = _lobbyState.GetWaitingUser(r.LobbyId, r.UserId!);

        var players = _lobbyState.GetPlayers(r.LobbyId);

        if (waitingUser != null)
        {
            _lobbyState.RemoveFromWaitList(waitingUser);
            await _clientHub.LeftFromWaitList(LeftFromWaitList.Map(r.LobbyId, r.UserId!));
        }
        var player = players.FirstOrDefault(_ => _.IsReservation && _.UserId == r.UserId);

        if (player != default)
        {
            players.Remove(player);
            await _clientHub.SeatReservationReverted(r.LobbyId, player.UserId, player.SeatNumber);
            await AddPlayerToTableFromWaitList(r.LobbyId, players, player.SeatNumber);
        }

        return Unit.Value;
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
                UserId = waitingUser.UserId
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
}
