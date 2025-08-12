using Microsoft.AspNetCore.Authentication;
using Poker.App.Infrastructure;
using Poker.Domain;

namespace Poker.App.WaitList.Commands;

public class GetWaitListUsersCommand : IRequest<List<WaitingUser>?>
{
    public int LobbyId { get; set; }

    public string? UserId { get; set; }
}

public class GetWaitListUsersCommandHandler : IRequestHandler<GetWaitListUsersCommand, List<WaitingUser>?>
{
    readonly IClientHub _clientHub;
    readonly ILobbyState _lobbyState;

    public GetWaitListUsersCommandHandler(ILobbyState lobbyState, IClientHub clientHub)
    {
        _lobbyState = lobbyState;
        _clientHub = clientHub;
    }


    public Task<List<WaitingUser>?> Handle(GetWaitListUsersCommand r, CancellationToken ct)
    {
        var waitingUsers = _lobbyState.GetWaitingUsers(r.LobbyId);
        return Task.FromResult(waitingUsers);
    }
}
