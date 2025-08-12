namespace Poker.App.Test.NoLImitHoldem.Commands;

public class RunRoundSysCommandTest
{
    ////[Fact]
    ////public void Handle_WithStandartSetup_ShouldCorrectHandle()
    ////{
    ////    //act
    ////    var lobbyState = GenerateNoLimitHoldemLobbyState();
    ////    lobbyState.LobbySeats[0].IsPlay = true;
    ////    lobbyState.LobbySeats[0].SeatStatus = SeatStatus.Button;
    ////    lobbyState.LobbySeats[0].PlayerState = new PlayerState
    ////    {
    ////        UserId = "button",
    ////        ActionTime = 10,
    ////        //SeatStatus = SeatStatus.Button,
    ////        LobbyId = lobbyState.Lobby.Id,
    ////        Stack = 1000,
    ////    };
    ////    lobbyState.LobbySeats[1].IsPlay = true;
    ////    lobbyState.LobbySeats[1].PlayerState = new PlayerState
    ////    {
    ////        UserId = "sb",
    ////        ActionTime = 10,
    ////        //SeatStatus = SeatStatus.SmallBlind,
    ////        LobbyId = lobbyState.Lobby.Id,
    ////        Stack = 1000,
    ////    };
    ////    lobbyState.LobbySeats[1].SeatStatus = SeatStatus.SmallBlind;
    ////    lobbyState.LobbySeats[2].IsPlay = true;
    ////    lobbyState.LobbySeats[2].PlayerState = new PlayerState
    ////    {
    ////        UserId = "bb",
    ////        ActionTime = 10,
    ////        //SeatStatus = SeatStatus.BigBlind,
    ////        LobbyId = lobbyState.Lobby.Id,
    ////        Stack = 1000,
    ////    };
    ////    lobbyState.LobbySeats[2].SeatStatus = SeatStatus.BigBlind;

    ////    var runRoundCommand = new StartRoundSysCommand
    ////    {
    ////        LobbyState = lobbyState,
    ////    };
    ////    var runRoundCommandHandler = GenerateRunRoundCommandHandler();
    ////    //arrange

    ////    runRoundCommandHandler.Handle(runRoundCommand, default).Wait();
    ////    //assert
    ////    var round = lobbyState.CurrRoundState;
    ////    Assert.NotNull(round);
    ////    if (round == null) return;
    ////    Assert.Collection(round.Players,
    ////        item =>
    ////        {
    ////            Assert.Equal(lobbyState.LobbySeats[0].PlayerState, item);
    ////            Assert.Equal(SeatStatus.Button, item.SeatStatus);
    ////            Assert.True(!item.IsBetAccepted);
    ////            Assert.Equal(PlayerActionType.None, item.ActionType);
    ////            Assert.Equal(0, item.RoundStageBet);
    ////            Assert.Equal(1000, item.Stack);
    ////            Assert.NotNull(item.CardGr);
    ////            if (item.CardGr == null) return;
    ////            Assert.True(item.CardGr.CardsCount == 2);
    ////            Assert.True(item.CardGr.Cards.Length == 2);

    ////        },
    ////        item =>
    ////        {
    ////            Assert.Equal(lobbyState.LobbySeats[1].PlayerState, item);
    ////            Assert.Equal(SeatStatus.SmallBlind, item.SeatStatus);
    ////            Assert.True(!item.IsBetAccepted);
    ////            Assert.Equal(PlayerActionType.None, item.ActionType);
    ////            Assert.Equal((decimal)lobbyState.Lobby.SmallBlind, item.RoundStageBet);
    ////            Assert.Equal(1000 - lobbyState.Lobby.SmallBlind, item.Stack);
    ////            Assert.NotNull(item.CardGr);
    ////            if (item.CardGr == null) return;
    ////            Assert.True(item.CardGr.CardsCount == 2);
    ////            Assert.True(item.CardGr.Cards.Length == 2);
    ////        },
    ////        item =>
    ////        {
    ////            Assert.Equal(lobbyState.LobbySeats[2].PlayerState, item);
    ////            Assert.Equal(SeatStatus.BigBlind, item.SeatStatus);
    ////            Assert.True(!item.IsBetAccepted);
    ////            Assert.Equal(PlayerActionType.None, item.ActionType);
    ////            Assert.Equal((decimal)lobbyState.Lobby.BigBlind, item.RoundStageBet);
    ////            Assert.Equal(1000 - lobbyState.Lobby.BigBlind, item.Stack);
    ////            Assert.NotNull(item.CardGr);
    ////            if (item.CardGr == null) return;
    ////            Assert.True(item.CardGr.CardsCount == 2);
    ////            Assert.True(item.CardGr.Cards.Length == 2);
    ////        }
    ////    );
    ////    Assert.NotNull(round.LobbyState);
    ////    Assert.True(lobbyState.IsStarted);
    ////    Assert.True(round.UsedCards.Count == 6);
    ////    Assert.True(round.OpenCards.Count == 0);
    ////    Assert.Equal(round.CurrBetter, round.Players[0]);
    ////    //Assert.Equal(3, round.CurrBetIndex);
    ////    Assert.Equal(2, round.Bets.Count);
    ////}
    //[Fact]
    //public void MoveBlinds_With2Players_ShouldCorrectBlind()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyState();
    //    var lobbySeats = lobbyState.LobbySeats;
    //    //arrange
    //    static void Clear(LobbySeat[] lobbySeats)
    //    {
    //        foreach (var lobbySeat in lobbySeats)
    //        {
    //            lobbySeat.IsPlay = false;
    //            lobbySeat.PlayerState = null;
    //            lobbySeat.SeatStatus = default;
    //        }
    //    }

    //    lobbySeats[0].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[1].PlayerState = new PlayerState { Stack = 10 };
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case1 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    Clear(lobbySeats);
    //    lobbySeats[1].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[2].PlayerState = new PlayerState { Stack = 10 };
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case2 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    Clear(lobbySeats);
    //    lobbySeats[0].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[4].PlayerState = new PlayerState { Stack = 10 };
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case3 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    //assert
    //    Assert.Collection(case1,
    //        item => Assert.Equal(BlindType.Button | BlindType.SmallBlind, item),//0
    //        item => Assert.Equal(BlindType.BigBlind, item),//1
    //        item => Assert.Equal(BlindType.None, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );

    //    //assert
    //    Assert.Collection(case2,
    //        item => Assert.Equal(BlindType.None, item),//0
    //        item => Assert.Equal(BlindType.Button | BlindType.SmallBlind, item),//1
    //        item => Assert.Equal(BlindType.BigBlind, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );

    //    //assert
    //    Assert.Collection(case3,
    //        item => Assert.Equal(BlindType.Button | BlindType.SmallBlind, item),//0
    //        item => Assert.Equal(BlindType.None, item),//1
    //        item => Assert.Equal(BlindType.None, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.BigBlind, item)//4
    //    );
    //}
    //[Fact]
    //public void Move_With3Players_ShouldShiftBlind()
    //{
    //    //act
    //    var lobbySeats = GenerateNoLimitHoldemLobbyState().LobbySeats;
    //    //arrange
    //    static void Clear(LobbySeat[] lobbySeats)
    //    {
    //        foreach (var lobbySeat in lobbySeats)
    //        {
    //            lobbySeat.IsPlay = false;
    //            lobbySeat.PlayerState = null;
    //            lobbySeat.SeatStatus = default;
    //        }
    //    }

    //    lobbySeats[0].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[1].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[2].PlayerState = new PlayerState { Stack = 10 };
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case1 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    Clear(lobbySeats);
    //    lobbySeats[1].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[2].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[3].PlayerState = new PlayerState { Stack = 10 };
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case2 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    Clear(lobbySeats);
    //    lobbySeats[0].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[2].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[4].PlayerState = new PlayerState { Stack = 10 };
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case3 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    //assert
    //    Assert.Collection(case1,
    //        item => Assert.Equal(BlindType.Button, item),//0
    //        item => Assert.Equal(BlindType.SmallBlind, item),//1
    //        item => Assert.Equal(BlindType.BigBlind, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );

    //    //assert
    //    Assert.Collection(case2,
    //        item => Assert.Equal(BlindType.None, item),//0
    //        item => Assert.Equal(BlindType.Button, item),//1
    //        item => Assert.Equal(BlindType.SmallBlind, item),//2
    //        item => Assert.Equal(BlindType.BigBlind, item),//3
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );

    //    //assert
    //    Assert.Collection(case3,
    //        item => Assert.Equal(BlindType.Button, item),//0
    //        item => Assert.Equal(BlindType.None, item),//1
    //        item => Assert.Equal(BlindType.SmallBlind, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.BigBlind, item)//4
    //    );
    //}

    //[Fact]
    //public void MoveBlinds_With2Players_ShouldShiftBlind()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyState();
    //    var lobbySeats = lobbyState.LobbySeats;
    //    for (var i = 0; i < 2; i++)
    //    {
    //        var lobbySeat = lobbySeats[i];
    //        lobbySeat.PlayerState = new PlayerState { Stack = 10 };
    //        lobbySeat.IsPlay = true;
    //    }

    //    //arrange
    //    lobbySeats[0].SeatStatus = BlindType.Button | BlindType.SmallBlind;
    //    lobbySeats[1].SeatStatus = BlindType.BigBlind;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case1 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    //assert
    //    Assert.Collection(case1,
    //        item => Assert.Equal(BlindType.BigBlind, item),//0
    //        item => Assert.Equal(BlindType.Button | BlindType.SmallBlind, item),//1
    //        item => Assert.Equal(BlindType.None, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );
    //}

    //[Fact]
    //public void MoveBlinds_With2PlayersAndAdd1Player_ShouldShiftBlind()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyState();
    //    lobbyState.SetPrivate(x => x.IsStarted, true);
    //    var lobbySeats = lobbyState.LobbySeats;

    //    lobbySeats[4].SeatStatus = BlindType.BigBlind;
    //    lobbySeats[4].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[4].IsPlay = true;

    //    lobbySeats[0].SeatStatus = BlindType.SmallBlind | BlindType.Button;
    //    lobbySeats[0].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[0].IsPlay = true;

    //    //arrange
    //    lobbySeats[1].PlayerState = new PlayerState { Stack = 10 };

    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case1 = lobbySeats.Select(x => (x.SeatStatus, x.IsPlay)).ToList();

    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case2 = lobbySeats.Select(x => (x.SeatStatus, x.IsPlay)).ToList();

    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case3 = lobbySeats.Select(x => (x.SeatStatus, x.IsPlay)).ToList();

    //    //assert
    //    //case1
    //    Assert.Collection(case1,
    //        item => Assert.Equal((BlindType.BigBlind, true), item),//0
    //        item => Assert.Equal((BlindType.None, false), item),//1
    //        item => Assert.Equal((BlindType.None, false), item),//2
    //        item => Assert.Equal((BlindType.None, false), item),//3
    //        item => Assert.Equal((BlindType.SmallBlind | BlindType.Button, true), item)//4
    //    );

    //    Assert.Collection(case2,
    //        item => Assert.Equal((BlindType.SmallBlind, true), item),//0
    //        item => Assert.Equal((BlindType.BigBlind, true), item),//1
    //        item => Assert.Equal((BlindType.None, false), item),//2
    //        item => Assert.Equal((BlindType.None, false), item),//3
    //        item => Assert.Equal((BlindType.Button, true), item)//4
    //    );

    //    Assert.Collection(case3,
    //        item => Assert.Equal((BlindType.Button, true), item),//0
    //        item => Assert.Equal((BlindType.SmallBlind, true), item),//1
    //        item => Assert.Equal((BlindType.None, false), item),//2
    //        item => Assert.Equal((BlindType.None, false), item),//3
    //        item => Assert.Equal((BlindType.BigBlind, true), item)//4
    //    );
    //}

    //[Fact]
    //public void MoveDefaultBlinds_With5Players_ShouldCorrectBlinds()
    //{
    //    var lobbySeats = new LobbySeat[]
    //    {
    //        new LobbySeat { SeatNumber = 0, PlayerState = new PlayerState { SeatingTime = default(LocalDateTime).PlusMilliseconds(60) } },
    //        new LobbySeat { SeatNumber = 1 },
    //        new LobbySeat { SeatNumber = 2, PlayerState = new PlayerState { SeatingTime = default(LocalDateTime).PlusMilliseconds(30) } },
    //        new LobbySeat { SeatNumber = 3, PlayerState = new PlayerState { SeatingTime = default(LocalDateTime).PlusMilliseconds(10) } },
    //        new LobbySeat { SeatNumber = 4, PlayerState = new PlayerState { SeatingTime = default(LocalDateTime).PlusMilliseconds(50) } },
    //    };

    //    Run1InitRoundHandler.MoveDefaultBlinds(lobbySeats);

    //    Assert.Equal(BlindType.BigBlind, lobbySeats[0].SeatStatus);
    //    Assert.Equal(BlindType.SmallBlind, lobbySeats[4].SeatStatus);
    //    Assert.Equal(BlindType.Button, lobbySeats[3].SeatStatus);
    //}

    //[Fact]
    //public void MoveDefaultBlinds_With2Players_ShouldCorrectBlinds()
    //{
    //    var lobbySeats = new LobbySeat[]
    //    {
    //        new LobbySeat { SeatNumber = 0, PlayerState = new PlayerState { SeatingTime = default(LocalDateTime).PlusMilliseconds(60) } },
    //        new LobbySeat { SeatNumber = 1 },
    //        new LobbySeat { SeatNumber = 2 },
    //        new LobbySeat { SeatNumber = 3 },
    //        new LobbySeat { SeatNumber = 4, PlayerState = new PlayerState { SeatingTime = default(LocalDateTime).PlusMilliseconds(50) } },
    //    };

    //    Run1InitRoundHandler.MoveDefaultBlinds(lobbySeats);

    //    Assert.Equal(BlindType.BigBlind, lobbySeats[0].SeatStatus);
    //    Assert.Equal(BlindType.SmallBlind | BlindType.Button, lobbySeats[4].SeatStatus);
    //}

    //[Fact]
    //public void MoveBlinds_With5Players_ShouldShiftBlind()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyState();
    //    var lobbySeats = lobbyState.LobbySeats;
    //    foreach (var lobbySeat in lobbySeats)
    //    {
    //        lobbySeat.PlayerState = new PlayerState { Stack = 10 };
    //        lobbySeat.IsPlay = true;
    //    }

    //    //arrange
    //    lobbySeats[0].SeatStatus = BlindType.Button;
    //    lobbySeats[1].SeatStatus = BlindType.SmallBlind;
    //    lobbySeats[2].SeatStatus = BlindType.BigBlind;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case1 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    ClearStatus(lobbySeats);
    //    lobbySeats[1].SeatStatus = BlindType.Button;
    //    lobbySeats[2].SeatStatus = BlindType.SmallBlind;
    //    lobbySeats[3].SeatStatus = BlindType.BigBlind;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case2 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    ClearStatus(lobbySeats);
    //    lobbySeats[2].SeatStatus = BlindType.Button;
    //    lobbySeats[3].SeatStatus = BlindType.SmallBlind;
    //    lobbySeats[4].SeatStatus = BlindType.BigBlind;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case3 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    ClearStatus(lobbySeats);
    //    lobbySeats[3].SeatStatus = BlindType.Button;
    //    lobbySeats[4].SeatStatus = BlindType.SmallBlind;
    //    lobbySeats[0].SeatStatus = BlindType.BigBlind;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case4 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    ClearStatus(lobbySeats);
    //    lobbySeats[4].SeatStatus = BlindType.Button;
    //    lobbySeats[0].SeatStatus = BlindType.SmallBlind;
    //    lobbySeats[1].SeatStatus = BlindType.BigBlind;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case5 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    //assert
    //    Assert.Collection(case1,
    //        item => Assert.Equal(BlindType.None, item),//0
    //        item => Assert.Equal(BlindType.Button, item),//1
    //        item => Assert.Equal(BlindType.SmallBlind, item),//2
    //        item => Assert.Equal(BlindType.BigBlind, item),//3
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );
    //    Assert.Collection(case2,
    //        item => Assert.Equal(BlindType.None, item),//0
    //        item => Assert.Equal(BlindType.None, item),//1
    //        item => Assert.Equal(BlindType.Button, item),//2
    //        item => Assert.Equal(BlindType.SmallBlind, item),//3
    //        item => Assert.Equal(BlindType.BigBlind, item)//4
    //    );

    //    Assert.Collection(case3,
    //        item => Assert.Equal(BlindType.BigBlind, item),//0
    //        item => Assert.Equal(BlindType.None, item),//1
    //        item => Assert.Equal(BlindType.None, item),//2
    //        item => Assert.Equal(BlindType.Button, item),//3
    //        item => Assert.Equal(BlindType.SmallBlind, item)//4
    //    );

    //    Assert.Collection(case4,
    //        item => Assert.Equal(BlindType.SmallBlind, item),//0
    //        item => Assert.Equal(BlindType.BigBlind, item),//1
    //        item => Assert.Equal(BlindType.None, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.Button, item)//4
    //    );

    //    Assert.Collection(case5,
    //        item => Assert.Equal(BlindType.Button, item),//0
    //        item => Assert.Equal(BlindType.SmallBlind, item),//1
    //        item => Assert.Equal(BlindType.BigBlind, item),//2
    //        item => Assert.Equal(BlindType.None, item),//3
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );
    //}

    //[Fact]
    //public void MoveBlinds_With3PlayersAndButtonLeft_ShouldShiftBlind()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyState();
    //    var lobbySeats = lobbyState.LobbySeats;

    //    lobbySeats[0].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[0].SeatStatus = BlindType.SmallBlind;
    //    lobbySeats[0].IsPlay = true;

    //    lobbySeats[2].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[2].SeatStatus = BlindType.BigBlind;
    //    lobbySeats[2].IsPlay = true;

    //    lobbySeats[3].SeatStatus = BlindType.Button;

    //    //arrange
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case1 = lobbySeats.Select(x => x.SeatStatus).ToList();
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case2 = lobbySeats.Select(x => x.SeatStatus).ToList();
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case3 = lobbySeats.Select(x => x.SeatStatus).ToList();

    //    //0 - sb
    //    //1
    //    //2 - bb
    //    //3 - d (to leave)
    //    //4

    //    //assert
    //    Assert.Collection(case1,
    //        item => Assert.Equal(BlindType.BigBlind, item),//0 sb -> bb
    //        item => Assert.Equal(BlindType.None, item),//1
    //        item => Assert.Equal(BlindType.SmallBlind | BlindType.Button, item),//2 bb -> sb/d
    //        item => Assert.Equal(BlindType.None, item),//3 leave, none
    //        item => Assert.Equal(BlindType.None, item)//4
    //    );
    //}

    //[Fact]
    //public void MoveBlinds_With2PlayersAndOnePlayerHasNotPlayed_ShouldShiftBlind()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyState();
    //    var lobbySeats = lobbyState.LobbySeats;

    //    lobbySeats[0].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[0].SeatStatus = BlindType.BigBlind;
    //    lobbySeats[0].IsPlay = true;

    //    lobbySeats[2].PlayerState = new PlayerState { Stack = 10 };
    //    lobbySeats[2].SeatStatus = BlindType.SmallBlind | BlindType.Button;
    //    lobbySeats[2].IsPlay = false;

    //    //arrange
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case1 = lobbySeats.Select(x => (x.SeatStatus, x.IsPlay)).ToList();

    //    lobbySeats[2].IsPlay = false;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case2 = lobbySeats.Select(x => (x.SeatStatus, x.IsPlay)).ToList();

    //    lobbySeats[0].IsPlay = false;
    //    lobbySeats[2].IsPlay = false;
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    var case3 = lobbySeats.Select(x => (x.SeatStatus, x.IsPlay)).ToList();

    //    //assert

    //    Assert.Collection(case1,
    //        item => Assert.Equal((BlindType.SmallBlind | BlindType.Button, true), item),//0
    //        item => Assert.Equal((BlindType.None, false), item),//1
    //        item => Assert.Equal((BlindType.BigBlind, true), item),//2
    //        item => Assert.Equal((BlindType.None, false), item),//3
    //        item => Assert.Equal((BlindType.None, false), item)//4
    //    );

    //    Assert.Collection(case2,
    //        item => Assert.Equal((BlindType.SmallBlind | BlindType.Button, true), item),//0
    //        item => Assert.Equal((BlindType.None, false), item),//1
    //        item => Assert.Equal((BlindType.BigBlind, true), item),//2
    //        item => Assert.Equal((BlindType.None, false), item),//3
    //        item => Assert.Equal((BlindType.None, false), item)//4
    //    );

    //    Assert.Collection(case2,
    //        item => Assert.Equal((BlindType.SmallBlind | BlindType.Button, true), item),//0
    //        item => Assert.Equal((BlindType.None, false), item),//1
    //        item => Assert.Equal((BlindType.BigBlind, true), item),//2
    //        item => Assert.Equal((BlindType.None, false), item),//3
    //        item => Assert.Equal((BlindType.None, false), item)//4
    //    );
    //}

    //[Fact]
    //public void MoveBlinds_With5PlayersAndBottonIsAndLeaveSb_ShouldShiftBlind()
    //{
    //    //act
    //    var lobbyState = GenerateNoLimitHoldemLobbyState();
    //    var lobbySeats = lobbyState.LobbySeats;
    //    for (var i = 0; i < lobbySeats.Length; i++)
    //    {
    //        var lobbySeat = lobbySeats[i];
    //        if (i == 0)
    //        {
    //            lobbySeat.SeatStatus = BlindType.Button;
    //        }
    //        else if (i == 1)
    //        {
    //            lobbySeat.SeatStatus = BlindType.SmallBlind;
    //            continue;
    //        }
    //        else if (i == 2)
    //        {
    //            lobbySeat.SeatStatus = BlindType.BigBlind;
    //        }
    //        lobbySeat.PlayerState = new PlayerState { Stack = 10 };
    //        lobbySeat.IsPlay = true;

    //    }
    //    //arrange
    //    StaticMethod(typeof(Run1InitRoundHandler), "MoveBlinds", new object[] { lobbySeats });
    //    //assert
    //    Assert.True(lobbySeats[0].SeatStatus == BlindType.None || lobbySeats[4].SeatStatus == BlindType.None);
    //    Assert.True(lobbySeats[1].SeatStatus == BlindType.Button);
    //    Assert.True(lobbySeats[2].SeatStatus == BlindType.SmallBlind);
    //    Assert.True(lobbySeats[3].SeatStatus == BlindType.BigBlind);
    //}

    //[Fact]
    //public void GetSortedPlayerStates_VarPlayers_ShouldCorrectSort()
    //{
    //    //act
    //    var lobbySeats = new LobbySeat[]
    //    {
    //        new LobbySeat
    //        {
    //            SeatNumber = 0,
    //            IsPlay = true,
    //            LobbyId = 5,
    //            SeatStatus = BlindType.BigBlind,
    //            PlayerState = new PlayerState { SeatNumber = 0, Stack = 10 }
    //        },
    //        new LobbySeat
    //        {
    //            SeatNumber = 1,
    //            IsPlay = true,
    //            LobbyId = 5,
    //            SeatStatus = BlindType.Button,
    //            PlayerState = new PlayerState { SeatNumber = 1, Stack = 10 }
    //        },
    //        new LobbySeat
    //        {
    //            SeatNumber = 2,
    //            IsPlay = false,
    //            LobbyId = 5,
    //        },
    //        new LobbySeat
    //        {
    //            SeatNumber = 3,
    //            IsPlay = false,
    //            LobbyId = 5,
    //        },
    //        new LobbySeat
    //        {
    //            SeatNumber = 4,
    //            IsPlay = true,
    //            LobbyId = 5,
    //            SeatStatus = BlindType.SmallBlind,
    //            PlayerState = new PlayerState { SeatNumber = 4, Stack = 10 }
    //        },
    //    };

    //    //arrange
    //    var case1 = StaticMethod<IEnumerable<PlayerState>>(typeof(Run1InitRoundHandler), "SortPlayersForRound", new object[] { lobbySeats })
    //        ?.Select(x => x.SeatNumber)
    //        .ToList();

    //    //assert
    //    Assert.Collection(case1,
    //        item => Assert.Equal(4, item),
    //        item => Assert.Equal(0, item),
    //        item => Assert.Equal(1, item)
    //    );
    //}

    //#region Infrastructure
    //private static NoLimitHoldemLobbyState GenerateNoLimitHoldemLobbyState()
    //{
    //    var clock = new Mock<IClock>();
    //    var lobbyStore = new Mock<INLHLobbyStorage>();
    //    var scope = new Mock<IServiceScopeFactory>();

    //    var state = new NoLimitHoldemLobbyState(clock.Object, lobbyStore.Object, scope.Object);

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
    //    state.Handle(lobby, default);
    //    return state;
    //}

    //static void ClearStatus(LobbySeat[] lobbySeats)
    //{
    //    foreach (var lobbySeat in lobbySeats)
    //        lobbySeat.SeatStatus = BlindType.None;
    //}

    //private static Run1InitRoundHandler GenerateRunRoundCommandHandler()
    //{
    //    var notificationService = new Mock<IClientHub>();
    //    var mediator = new Mock<IMediator>();
    //    var mapper = new Mock<IMapper>();
    //    var clock = new Mock<IClock>();

    //    var logger = new Mock<ILogger<Run1InitRoundHandler>>();
    //    var kafkaNotificationService = new Mock<IKafkaProducer>();
    //    var storage = new Mock<INLHLobbyStorage>();
    //    var ctx = new Mock<IPokerDbContext>();
    //    return new StartRoundSysCommandHandler(notificationService.Object, mapper.Object, clock.Object, logger.Object, kafkaNotificationService.Object, storage.Object, ctx.Object, mediator.Object);
    //}
    //#endregion
}
