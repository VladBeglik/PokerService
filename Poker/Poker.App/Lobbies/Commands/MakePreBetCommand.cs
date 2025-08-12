using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.Domain;

namespace Poker.App.Lobbies.Commands
{
    /// <summary>
    /// Сделать предварительную ставку
    /// </summary>
    /// <remarks>Ставку можно сделать не в свой ход, предварительно</remarks>
    public class MakePreBetCommand : IRequest
    {
        public PlayerActionType PlayerActionType { get; init; }
        public string? UserId { get; set; }
        public int LobbyId { get; init; }
        public decimal? FixedBet { get; init; }

        public int MoveId { get; init; }
        public string? UserLocale { get; set; }
    }

    public class MakePreBetCommandHandler : IRequestHandler<MakePreBetCommand>
    {
        #region Fields
        readonly ILobbyState _lobbyState;
        readonly ICurrentUserService _currentUser;
        readonly ILogger<MakePreBetCommandHandler> _logger;
        #endregion

        #region Ctor
        public MakePreBetCommandHandler(ILobbyState lobbyState, ICurrentUserService currentUser, ILogger<MakePreBetCommandHandler> logger)
        {
            _lobbyState = lobbyState;
            _currentUser = currentUser;
            _logger = logger;
        }
        #endregion

        public Task<Unit> Handle(MakePreBetCommand r, CancellationToken ct)
        {
            var preBet = new PreBet
            {
                UserId = r.UserId!,
                ActionType = r.PlayerActionType,
                FixedBet = r.FixedBet,
                LobbyId = r.LobbyId,
                MoveId = r.MoveId
            };


            _lobbyState.AddPreBet(preBet);
            return Task.FromResult(Unit.Value);
        }
    }
}
