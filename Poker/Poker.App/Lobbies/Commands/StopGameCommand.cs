using Microsoft.EntityFrameworkCore;
using Poker.App.Infrastructure;

namespace Poker.App.Lobbies.Commands;

/// <summary>
/// Команда остановки игр за столом
/// </summary>
/// <remarks>После этой прекращается игра за столом</remarks>
internal class StopGameCommand : IRequest
{
    public int LobbyId { get; set; }
}

internal class StopGameCommandHandler : IRequestHandler<StopGameCommand>
{
    readonly ILobbyState _lobbyState;
    public StopGameCommandHandler(ILobbyState lobbyState)
    {
        _lobbyState = lobbyState;
    }

    public async Task<Unit> Handle(StopGameCommand r, CancellationToken cancellationToken)
    {
        var lobby = await _lobbyState.GetLobby(r.LobbyId);

        var round = _lobbyState.GetCurrentRound(r.LobbyId);

        if(round != default)
        {
            _lobbyState.RemoveRound(r.LobbyId);
        }

        //lobby.IsStarted = false;

        return Unit.Value;
    }

    ///// <summary>
    ///// Остановить игру в данной лобби
    ///// </summary>
    ///// <remarks>Откатывает в дефолтное состояние</remarks>
    //public async Task StopGameInLobby(NoLimitHoldemLobbyState lobbyState, bool kickPlayers)
    //{
    //    lobbyState.CurrRoundState = default;
    //    lobbyState.IsStarted = false;

    //    foreach (var lobbySeat in lobbyState.LobbySeats)
    //    {
    //        var player = lobbySeat.PlayerState;

    //        if (player != default
    //            && (kickPlayers && !player.IsLeave
    //                || player.CalltimeTrigger))
    //        {
    //            await ToLeaveTheTableCommandHandler.SendNotificationsWhenPlayerIsLeave(player, lobbyState, _notificationHandler, _kafkaProducer, _clock, false);
    //            await ReturnBalance(player, lobbyState);
    //        }

    //        lobbySeat.SeatStatus = default;
    //    }
    //}

    //public async Task DeleteLobby(NoLimitHoldemLobbyState lobbyState)
    //{
    //    var lobby = lobbyState.Lobby;

    //    await StopGameInLobby(lobbyState, kickPlayers: true);

    //    var lobbyDb = await _ctx.Lobbies.FindAsync(lobby.Id);

    //    if (lobbyDb != null && lobby.IsAutoRecreated)
    //        return;

    //    lobby.IsDeleted = true;
    //    await _storage.Delete(lobby.Id);
    //    await _kafkaProducer.LobbyDeleted(lobby.Id, lobby.EndDateTime);


    //    if (lobbyDb != null)
    //    {
    //        lobbyDb.Data = lobby.ToByteArray();
    //        lobbyDb.EndDateTime = lobby.EndDateTime;
    //        lobbyDb.IsAutoRecreated = lobby.IsAutoRecreated;
    //        await _ctx.SaveChangesAsync();
    //    }
    //}

}
