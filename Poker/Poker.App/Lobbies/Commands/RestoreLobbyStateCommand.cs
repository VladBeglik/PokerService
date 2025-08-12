using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Models;

namespace Poker.App.Lobbies.Commands
{
    public class RestoreLobbyStateCommand : IRequest
    {
        public int LobbyId { get; init; }
    }

    public class RestoreLobbyStateCommandHandler : IRequestHandler<RestoreLobbyStateCommand>
    {
        #region Fields
        readonly ILobbyState _lobbyState;
        readonly IClientHub _clientHub;
        readonly ICurrentUserService _currentUser;
        readonly ILogger _logger;
        #endregion

        #region Ctor
        public RestoreLobbyStateCommandHandler(IClientHub clientHub, ILobbyState lobbyState, ICurrentUserService currentUser, ILogger<RestoreLobbyStateCommandHandler> logger)
        {
            _lobbyState = lobbyState;
            _clientHub = clientHub;
            _currentUser = currentUser;
            _logger = logger;
        }
        #endregion

        public async Task<Unit> Handle(RestoreLobbyStateCommand r, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new CustomException(ExMsg.Player.Unauthorized);
            var players = _lobbyState.GetPlayers(r.LobbyId);
            var currRound = _lobbyState.GetCurrentRound(r.LobbyId);

            await _clientHub.RestoreState(userId, RestoreLobbyStateVm.Map(userId, r.LobbyId, players, currRound));
            return Unit.Value;
        }
    }
}
