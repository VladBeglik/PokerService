using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Poker.API.Hubs.Interfaces;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Commands;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Sessions.Commands;
using Poker.App.WaitList.Commands;
using Poker.Domain;

namespace Poker.API.Hubs;

[Authorize(JwtBearerDefaults.AuthenticationScheme)]
public class PokerHub : Hub<IHubClient>, IPokerHub
{
    #region Fields
    readonly IMediator _mediator;
    readonly ILobbyQueue _lobbyQueue;
    readonly HashSet<int> _lobbyIds = new();
    readonly ICurrentUserService _currUser;
    readonly IHttpContextAccessor _httpContextAccesor;
    #endregion

    #region Ctor
    public PokerHub(IMediator mediator, ILobbyQueue lobbyQueue, ICurrentUserService currUser, IHttpContextAccessor httpContextAccesor)
    {
        _mediator = mediator;
        _lobbyQueue = lobbyQueue;
        _currUser = currUser;
        _httpContextAccesor = httpContextAccesor;
    }
    #endregion

    public async Task JoinLobby(JoinLobbyCommand r)
    {
        await _mediator.Send(r);
        _lobbyIds.Add(r.LobbyId);
        await Groups.AddToGroupAsync(Context.ConnectionId, r.LobbyId.ToString());
    }

    public async Task LeaveLobby(LeaveLobbyCommand r)
    {
        _lobbyIds.Remove(r.LobbyId);
        await _mediator.Send(r);
    }

    public void CreateSession(CreateSessionCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        r.Auth = _httpContextAccesor.HttpContext?
            .Request.Headers["Authorization"];

        _lobbyQueue.Add(r.LobbyId, r);
    }

    public void CloseSession(CloseSessionCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        _lobbyQueue.Add(r.LobbyId, r);
    }

    public void MakeBet(MakeBetCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        _lobbyQueue.Add(r.LobbyId, r);
    }

    public void MakeStraddle(MakeStraddleCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        _lobbyQueue.Add(r.LobbyId, r);
    }

    public void PayBigBlind(PayBigBlindCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        _lobbyQueue.Add(r.LobbyId, r);
    }

    public void MakePreBet(MakePreBetCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        _lobbyQueue.Add(r.LobbyId, r);
    }

    public async Task RestoreState(int lobbyId)
    {
        var lobbyIds = _lobbyIds;
        if (!lobbyIds.Contains(lobbyId))
        {
            lobbyIds.Add(lobbyId);
            await Groups.AddToGroupAsync(Context.ConnectionId, lobbyId.ToString());
        }

        await _mediator.Send(new RestoreLobbyStateCommand { LobbyId = lobbyId });
    }

    public void AddToWaitList(AddToWaitListCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        r.Auth = _httpContextAccesor.HttpContext?
            .Request.Headers["Authorization"];
        _lobbyQueue.Add(r.LobbyId, r);
    }

    public void RemoveFromWaitList(RemoveFromWaitListCommand r)
    {
        r.UserId = _currUser.UserId;
        _lobbyQueue.Add(r.LobbyId, r);
    }

    public async Task<List<WaitingUser>?> GetWaitListUsers(GetWaitListUsersCommand r)
    {
        return await _mediator.Send(r);
    }


    //public async Task DisconnectFromLobby(ToLeaveTheTableCommand r)
    //{
    //    var lobbyIds = LobbyIds;
    //    if (lobbyIds.Contains(r.LobbyId))
    //    {
    //        await _mediator.Send(r);

    //        await _mediator.Send(new FinishWatchinglobbyCommand { LobbyId = r.LobbyId });

    //        lobbyIds.Remove(r.LobbyId);
    //        await Groups.RemoveFromGroupAsync(Context.ConnectionId, r.LobbyId.ToString());
    //    }
    //}

    public async Task StartGame(StartGameCommand r)
    {
        r.UserId = _currUser.UserId;
        r.UserLocale = _currUser.Locale;
        await _mediator.Send(r);
    }

    //public async Task BookReBuy(BookReBuyInCommand r)
    //{
    //    await _mediator.Send(r);
    //}

    //public async Task<IEnumerable<string>> GetViewerIdsInLobby(GetViewerIdsInLobbyQuery r)
    //{
    //    return await _mediator.Send(r);
    //}

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            await _mediator.Send(new LeaveAllLobbiesCommand { LobbiesIds = _lobbyIds });
        }
        finally
        {
            await base.OnDisconnectedAsync(exception);
        }
    }

    //public async Task TossBigBlind(TossBigBlindCommand request)
    //{
    //    await _mediator.Send(request);
    //}
}
