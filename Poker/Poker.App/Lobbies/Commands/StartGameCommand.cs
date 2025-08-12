using Poker.App.Infrastructure;

namespace Poker.App.Lobbies.Commands;

/// <summary>
/// Команда запуска игры в лобби
/// </summary>
/// <remarks>После этой команды начинают циклично идти раунды</remarks>
public class StartGameCommand : IRequest
{
    public int LobbyId { get; init; }
    public string? UserId { get; set; }
    public string? UserLocale { get; set; }
}

public class StartGameCommandHandler : IRequestHandler<StartGameCommand>
{
    #region Fields
    readonly ILobbyState _lobbyState;
    readonly IMediator _mediator;
    #endregion

    #region Ctor
    public StartGameCommandHandler(ILobbyState lobbyState, IMediator mediator)
    {
        _lobbyState = lobbyState;
        _mediator = mediator;
    }
    #endregion

    public async Task<Unit> Handle(StartGameCommand r, CancellationToken ct)
    {
        var lobby = await _lobbyState.GetLobby(r.LobbyId);

        if (lobby == default)
            throw new CustomException(ExMsg.Lobby.NotFound());
        //if (lobbyState.Lobby.PlayersCountForAutoStart != 0)
        //    throw new CustomException(ExMsg.Lobby.AutoStartOn(_currentUser.Locale));
        //if (lobby.IsStarted)
        //    throw new CustomException(ExMsg.Lobby.GameOn(_currentUser.Locale));

        var players = _lobbyState.GetPlayers(r.LobbyId);
        if (r.UserId != null && !players.Any(x => x.UserId == r.UserId))
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.AccessDenied(r.UserLocale));
        if (players.Count(_ => _.Stack > 0 && !_.IsReservation) <= 1)
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.AccessDenied(r.UserLocale));

        await _mediator.Send(new Run1RoundInitCommand { LobbyId = r.LobbyId });

        return Unit.Value;
    }
}
