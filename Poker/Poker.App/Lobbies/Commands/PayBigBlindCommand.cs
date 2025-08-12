using Poker.App.Infrastructure;

namespace Poker.App.Lobbies.Commands;

public class PayBigBlindCommand : IRequest
{
    public int LobbyId { get; set; }

    public string? UserLocale { get; set; }
    public string? UserId { get; set; }
}

public class PayBigBlindHandler : IRequestHandler<PayBigBlindCommand>
{
    #region Fields
    readonly ILobbyState _lobbyState;
    #endregion

    #region Ctor
    public PayBigBlindHandler(ILobbyState lobbyState)
    {
        _lobbyState = lobbyState;
    }
    #endregion
    public Task<Unit> Handle(PayBigBlindCommand r, CancellationToken ct)
    {
        if (r.UserId == null)
        {
            throw new CustomException(ExMsg.Player.Unauthorized);
        }
        var players = _lobbyState.GetPlayers(r.LobbyId);

        var player = players.FirstOrDefault(_ => _.UserId == r.UserId);
        if (player == default)
        {
            throw new CustomException(ExMsg.Player.NotFound());
        }
        else
        {
            player.HasPayBB = true;
        }

        return Task.FromResult(Unit.Value);
    }
}
