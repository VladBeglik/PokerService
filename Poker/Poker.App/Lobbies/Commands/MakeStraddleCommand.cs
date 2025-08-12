using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Infrastructure;
using Poker.Domain;

namespace Poker.App.Lobbies.Commands;

public class MakeStraddleCommand : IRequest
{
    public int LobbyId { get; init; }

    public StraddleMove StraddleMove { get; set; }

    public string? UserId { get; set; }

    public string? UserLocale { get; set; }
}

public class MakeStraddleCommandHandler : IRequestHandler<MakeStraddleCommand>
{
    #region Fields
    readonly ILobbyState _lobbyState;
    #endregion

    #region Ctor
    public MakeStraddleCommandHandler(ILobbyState lobbyState)
    {
        _lobbyState = lobbyState;
    }
    #endregion

    public Task<Unit> Handle(MakeStraddleCommand r, CancellationToken ct)
    {
        var round = _lobbyState.GetCurrentRound(r.LobbyId);

        if (round == null)
            return Task.FromResult(Unit.Value);

        var roundPlayer = round.RoundPlayers.FirstOrDefault(_ => _.UserId == r.UserId);

        if (roundPlayer == null //только для текущих игроков в раунде
            || roundPlayer.IsLeave) //после "встать из-за стола" ставки не принимаются
            return Task.FromResult(Unit.Value);

        roundPlayer.StraddleMove = r.StraddleMove;

        return Task.FromResult(Unit.Value);
    }
}
