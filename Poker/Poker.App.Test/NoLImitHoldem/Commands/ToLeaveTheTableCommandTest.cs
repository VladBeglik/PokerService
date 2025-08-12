using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;

namespace Poker.App.Test.NoLImitHoldem.Commands;

public class ToLeaveTheTableCommandTest
{
    //[Fact]
    //public void Handle_With2PlayersAndWhenRoundIsRunning_ShouldStoppingRound()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyStateWith2Players();
    //    var currentSeat = lobbyState.LobbySeats[0];
    //    var currentBetter = currentSeat.PlayerState!;
    //    lobbyState.CurrRoundState = new NoLimitHoldemRound
    //    {
    //        Lobby = lobbyState.Lobby,
    //        RoundStageType = RoundStageType.Flop,
    //        CurrBetter = currentBetter,
    //        LobbyState = lobbyState,
    //        Bets = Enumerable.Range(0, 3).Select(x => new NoLimitHoldemBetDto()).ToList(),
    //        Players = lobbyState.LobbySeats.Where(x => x.PlayerState != null).Select(x => x.PlayerState!).ToArray(),
    //    };
    //    var round = lobbyState.CurrRoundState;

    //    var store = new Mock<INLHLobbyStorage>();
    //    store
    //        .Setup(e => e.TryGet(It.IsAny<int>(), out lobbyState))
    //        .Returns(true);

    //    var currentUser = new Mock<ICurrentUserService>();
    //    currentUser.SetupGet(e => e.UserId).Returns(currentBetter.UserId);

    //    var noLImitHoldemNotificationService = new Mock<IClientHub>();
    //    var kafkaNotification = new Mock<IKafkaProducer>();

    //    var mediator = new Mock<IMediator>();
    //    var clock = new Mock<IClock>();
    //    var toLeaveTheTableCommand = new ToLeaveTheTableCommand { LobbyId = lobbyState.Lobby.Id };
    //    var logger = new Mock<ILogger<ToLeaveTheTableCommandHandler>>();
    //    var ctx = new Mock<IPokerDbContext>();
    //    var accessor = new Mock<IHttpContextAccessor>();
    //    //var toLeaveTheTableCommandHandler = new ToLeaveTheTableCommandHandler(store.Object, noLImitHoldemNotificationService.Object, currentUser.Object, kafkaNotification.Object, clock.Object, ctx.Object, accessor.Object);
    //    ////arrange

    //    //toLeaveTheTableCommandHandler.Handle(toLeaveTheTableCommand, default).Wait();
    //    //assert
    //    Assert.False(currentSeat.IsPlay);
    //    Assert.Null(currentSeat.PlayerState);
    //    Assert.True(currentBetter.IsBetAccepted);
    //    Assert.Equal(PlayerActionType.Fold, currentBetter.ActionType);
    //    Assert.Equal(0, currentBetter.Bet);
    //}

    //#region Infrastructure
    //private static NoLimitHoldemLobbyState GenerateNoLimitHoldemLobbyStateWith2Players()
    //{
    //    var clock = new Mock<IClock>();
    //    var lobbyStore = new Mock<INLHLobbyStorage>();
    //    var scope = new Mock<IServiceScopeFactory>();

    //    var lobbyState = new NoLimitHoldemLobbyState(clock.Object, lobbyStore.Object, scope.Object)
    //    {
    //        IsStarted = true
    //    };
    //    var lobby = new NoLimitHoldemLobbyDto
    //    {
    //        Id = 1,
    //        ActionTime = 10,
    //        SmallBlind = 5,
    //        BigBlind = 10,
    //        GameType = NoLimitHoldemLobbyDto.Types.GameType.NoLimitHoldem,
    //        EndDateTime = new LocalDateTime(2100, 1, 1, 1, 1),
    //        MaxPlayersCount = 5
    //    };
    //    lobbyState.Handle(lobby, default);
    //    lobbyState.LobbySeats[0].IsPlay = true;
    //    lobbyState.LobbySeats[0].SeatStatus = BlindType.Button | BlindType.SmallBlind;
    //    lobbyState.LobbySeats[0].PlayerState = new PlayerState
    //    {
    //        UserId = "b-sb",
    //        ActionTime = 10,
    //        SeatStatus = BlindType.Button | BlindType.SmallBlind,
    //        LobbyId = lobbyState.Lobby.Id,
    //        Stack = 1000,
    //    };
    //    lobbyState.LobbySeats[1].IsPlay = true;
    //    lobbyState.LobbySeats[1].PlayerState = new PlayerState
    //    {
    //        UserId = "bb",
    //        ActionTime = 10,
    //        SeatStatus = BlindType.BigBlind,
    //        LobbyId = lobbyState.Lobby.Id,
    //        Stack = 1000,
    //    };
    //    return lobbyState;
    //}
    //#endregion
}
