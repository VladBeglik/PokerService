namespace Poker.App.Lobbies.Queries;

//public class GetViewerIdsInLobbyQuery : IRequest<IEnumerable<string>>
//{
//    public int LobbyId { get; init; }
//}

//public class GetViewerIdsInLobbyQueryHandler : IRequestHandler<GetViewerIdsInLobbyQuery, IEnumerable<string>>
//{
//    #region Fields
//    readonly INLHLobbyStorage _store;
//    readonly ICurrentUserService _currentUser;
//    #endregion

//    #region Ctor
//    public GetViewerIdsInLobbyQueryHandler(INLHLobbyStorage store, ICurrentUserService currentUser)
//    {
//        _store = store;
//        _currentUser = currentUser;
//    }
//    #endregion

//    public Task<IEnumerable<string>> Handle(GetViewerIdsInLobbyQuery r, CancellationToken ct)
//    {
//        _ = _currentUser.UserId ?? throw new CustomException(ExMsg.Player.Unauthorized);

//        if (!_store.TryGet(r.LobbyId, out var lobbyState))
//            throw new CustomException(ExMsg.Lobby.NotFound(_currentUser.Locale));

//        return Task.FromResult((IEnumerable<string>)lobbyState.ViewersIds);
//    }
//}
