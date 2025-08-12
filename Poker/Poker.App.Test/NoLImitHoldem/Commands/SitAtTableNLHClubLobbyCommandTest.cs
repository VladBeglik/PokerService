using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Poker.App.Infrastructure;

namespace Poker.App.Test.NoLImitHoldem.Commands;

public class SitAtTableNLHClubLobbyCommandTest
{
    //[Fact]
    //public void Handle_WithSitAndStartRound_ShouldSat()
    //{
    //    //act
    //    var clock = new Mock<IClock>();
    //    var lobbyStore = new Mock<INLHLobbyStorage>();
    //    var scope = new Mock<IServiceScopeFactory>();

    //    var lobbyState = new NoLimitHoldemLobbyState(clock.Object, lobbyStore.Object, scope.Object);
    //    var lobby = new NoLimitHoldemLobbyDto
    //    {
    //        Id = 1,
    //        ActionTime = 10,
    //        SmallBlind = 5,
    //        BigBlind = 10,
    //        GameType = NoLimitHoldemLobbyDto.Types.GameType.NoLimitHoldem,
    //        StartDateTime = new LocalDateTime(2022, 1, 1, 1, 1),
    //        BuyInMin = 1,
    //        BuyInMax = 100000,
    //        EndDateTime = new LocalDateTime(2100, 1, 1, 1, 1),
    //        MaxPlayersCount = 5
    //    };
    //    lobbyState.Handle(lobby, default).Wait();
    //    lobbyState.LobbySeats[0].PlayerState = new PlayerState
    //    {
    //        UserId = "b-sb",
    //        ActionTime = 10,
    //        SeatStatus = BlindType.Button | BlindType.SmallBlind,
    //        LobbyId = lobbyState.Lobby.Id,
    //        Stack = 1000,
    //    };

    //    var SitAtTableNLHClubLobbyCommand = new CreateSessionCommand
    //    {
    //        LobbyId = lobby.Id,
    //        BuyIn = lobby.BuyInMin,
    //        SeatNumber = 1
    //    };

    //    var store = new Mock<INLHLobbyStorage>();
    //    store
    //        .Setup(e => e.TryGet(It.IsAny<int>(), out lobbyState))
    //        .Returns(true);

    //    var noLImitHoldemNotificationService = new Mock<IClientHub>();

    //    var currentUser = new Mock<ICurrentUserService>();
    //    currentUser.SetupGet(e => e.UserId).Returns("bb");

    //    var kafkaProducer = new Mock<IKafkaProducer>();
    //    var logger = new Mock<ILogger<CreateSessionCommand>>();
    //    var ctx = new Mock<IPokerDbContext>();

    //    //var SitAtTableNLHClubLobbyCommandHandler = new BookBuyInCommandHandler(logger.Object, store.Object, noLImitHoldemNotificationService.Object, currentUser.Object, clock.Object, kafkaProducer.Object, ctx.Object);
    //    //arrange
    //    //SitAtTableNLHClubLobbyCommandHandler.Handle(SitAtTableNLHClubLobbyCommand, default).Wait();
    //    //assert
    //    Assert.Null(lobbyState.CurrRoundState);
    //}
}
