using Microsoft.AspNetCore.SignalR;
using Poker.API.Hubs.Interfaces;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.App.NoLImitHoldem.Models;
using Poker.App.Sessions.Models;
using Poker.App.WaitList.Models;

namespace Poker.API.Hubs.Notifications;

public class PokerClientHub : IClientHub
{
    #region Fields
    readonly IHubContext<PokerHub, IHubClient> _hubContext;
    #endregion

    #region Ctor
    public PokerClientHub(IHubContext<PokerHub, IHubClient> hubContext)
    {
        _hubContext = hubContext;

    }
    #endregion

    public async Task RoundComplected(RoundComplectedVm vm)
    {
        await _hubContext.Clients.Groups(vm.LobbyId.ToString()).RoundComplected(vm);
    }

    public async Task PlayerGivenCards(PlayerGivenCardsVm vm)
    {
        await _hubContext.Clients.User(vm.UserId).PlayerGivenCards(vm);
    }

    public async Task CardsGivenOnTable(PlayerGivenCardsVm cardGr)
    {
        await _hubContext.Clients.Groups(cardGr.LobbyId.ToString()).PlayerGivenCards(cardGr);
    }

    public async Task BetMade(BetMadeVm vm)
    {
        await _hubContext.Clients.Groups(vm.LobbyId.ToString()).BetMade(vm);
    }

    public async Task PlayerSatDownAtTable(PlayerVm player)
    {
        await _hubContext.Clients.Groups(player.LobbyId.ToString()).PlayerSatDownAtTable(player);
    }

    public async Task RestoreState(string userId, RestoreLobbyStateVm state)
    {
        await _hubContext.Clients.User(userId).RestoreState(state);
    }

    public async Task PlayerLeftTable(int lobbyId, string userId)
    {
        await _hubContext.Clients.Groups(lobbyId.ToString()).PlayerLeftTable(userId);
    }

    public async Task PlayerTurn(PlayerTurnVm vm)
    {
        await _hubContext.Clients.Groups(vm.LobbyId.ToString()).PlayerTurn(vm);
    }

    //public async Task ReBuy(ReBuyStackVm reBuyStack)
    //{
    //    await _hubContext.Clients.Groups(reBuyStack.LobbyId.ToString()).ReBuy(reBuyStack);
    //}

    public async Task RoundInitialized(RoundInitializedVm r)
    {
        await _hubContext.Clients.Groups(r.LobbyId.ToString()).RoundInitialized(r);
    }

    public async Task LobbyWillBeClosed(int lobbyId, int afterNRound)
    {
        await _hubContext.Clients.Groups(lobbyId.ToString()).LobbyWillBeClosed(new LobbyClosedVm
        {
            Id = lobbyId,
            AfterNRound = afterNRound
        });
    }

    public async Task LobbyClosed(int lobbyId)
    {
        await _hubContext.Clients.Groups(lobbyId.ToString()).LobbyWillBeClosed(new LobbyClosedVm
        {
            Id = lobbyId,
            IsClosedNow = true
        });
    }

    public async Task Exception(int lobbyId, string userId, string errMsg)
    {
        await _hubContext.Clients.User(userId).Exception(lobbyId, errMsg);
    }

    public async Task Exception(int lobbyId, string errMsg)
    {
        await _hubContext.Clients.Groups(lobbyId.ToString()).Exception(lobbyId, errMsg);
    }

    public async Task CardsGivenOnTable(TableGivenCardsVm vm)
    {
        await _hubContext.Clients.Groups(vm.LobbyId.ToString()).CardsGivenOnTable(vm);
    }

    public async Task SeatReserved(int lobbyId, string userId, int seatNumber)
    {
        await _hubContext.Clients.Groups(lobbyId.ToString()).SeatReserved(lobbyId, userId,seatNumber);
    }

    public async Task SeatReservationReverted(int lobbyId, string userId, int seatNumber)
    {
        await _hubContext.Clients.Groups(lobbyId.ToString()).SeatReservationReverted(lobbyId, userId, seatNumber);
    }

    public async Task JoinedToWaitList(JoinedToWaitListVm vm)
    {
        await _hubContext.Clients.Groups(vm.LobbyId.ToString()).JoinedToWaitList(vm);
    }

    public async Task LeftFromWaitList(LeftFromWaitList vm)
    {
        await _hubContext.Clients.Groups(vm.LobbyId.ToString()).LeftFromWaitList(vm);
    }

    public async Task ChangeNextRoundStraddles(ChangePrevStraddlesVm vm)
    {
        await _hubContext.Clients.Groups(vm.LobbyId.ToString()).ChangeNextRoundStraddles(vm);
    }
}
