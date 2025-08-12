using Poker.App.Infrastructure;

namespace Poker.App.Test.Infrastructure;

public class PayoutDistributorTest
{
    //[Fact]
    //public void Distribute_with4thAllIns_ShouldBeCorrectDistribute()
    //{
    //    //act
    //    var cardsOnTheTable = new List<byte>
    //    {
    //        (byte)Card.QueenOfSpades,
    //        (byte)Card.JackOfHearts,
    //        (byte)Card.NineOfClubs,
    //        (byte)Card.EightOfDiamonds,
    //        (byte)Card.SevenOfHearts
    //    };

    //    var playerStates = new List<PlayerState>
    //    {
    //        new PlayerState
    //        {
    //            UserId = "sb",
    //            Pot = 10 + 40 + 50 + 100,
    //            VariablePot = 200,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]//пара
    //                {
    //                    (byte)Card.AceOfSpades,
    //                    (byte)Card.AceOfHearts
    //                }
    //            }
    //        },
    //        new PlayerState
    //        {
    //            UserId = "bb",
    //            Pot = 10 + 40,
    //            VariablePot = 50,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]//тройка
    //                {
    //                    (byte)Card.QueenOfDiamonds,
    //                    (byte)Card.QueenOfHearts
    //                }
    //            }
    //        },
    //        new PlayerState
    //        {
    //            UserId = "UTG",
    //            Pot = 10 + 40,
    //            VariablePot = 50,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]//стрит
    //                {
    //                    (byte)Card.SixOfHearts,
    //                    (byte)Card.FiveOfDiamonds
    //                }
    //            }
    //        },
    //        new PlayerState
    //        {
    //            UserId = "UTG1",
    //            Pot = 10 + 40 + 50,
    //            VariablePot = 100,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]//стрит (старший)
    //                {
    //                    (byte)Card.TenOfDiamonds,
    //                    (byte)Card.JackOfDiamonds
    //                }
    //            }
    //        }
    //    };

    //    //Act
    //    foreach (var playerState in playerStates)
    //    {
    //        var handRationg = HandEvaluator.EvalSevenCard(cardsOnTheTable, playerState.CardGr?.Cards ?? Array.Empty<byte>());
    //        playerState.BestHand = new BestHand
    //        {
    //            HandRating = handRationg,
    //            HandRank = HandEvaluator.HandRank(handRationg)
    //        };
    //    }
    //    PayoutDistributor.Distribute(playerStates, RoundStageType.Showdown, Domain.Enum.RakeType.None, 10, 0);

    //    var userIdPlayerState = playerStates
    //        .ToDictionary(k => k.UserId, v => v);
    //    //Assert
    //    Assert.Equal(0, userIdPlayerState["sb"].Payout);
    //    Assert.Equal(100, userIdPlayerState["sb"].ReturnedAmount);
    //    Assert.Equal(0, userIdPlayerState["bb"].Payout);
    //    Assert.Equal(0, userIdPlayerState["UTG"].Payout);
    //    Assert.Equal(100 + 50 + 50 + 100, userIdPlayerState["UTG1"].Payout);
    //}

    //[Fact]
    //public void Distribute_with4thAllIns_ShouldBeCorrectDistribute2()
    //{
    //    //act
    //    var cardsOnTheTable = new List<byte>
    //    {
    //        (byte)Card.FiveOfClubs,
    //        (byte)Card.ThreeOfHearts,
    //        (byte)Card.ThreeOfClubs,
    //        (byte)Card.NineOfSpades,
    //        (byte)Card.KingOfClubs,
    //    };

    //    var playerStates = new List<PlayerState>
    //    {
    //        new PlayerState //loser
    //        {
    //            UserId = "sb",
    //            Pot = 50 + 100 + 100,
    //            VariablePot = 250,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.TwoOfSpades,
    //                    (byte)Card.FourOfDiamonds
    //                }
    //            }
    //        },
    //        new PlayerState//win 1
    //        {
    //            UserId = "bb",
    //            Pot = 50,
    //            VariablePot = 50,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.QueenOfDiamonds,
    //                    (byte)Card.FiveOfHearts
    //                }
    //            }
    //        },
    //        new PlayerState//win2
    //        {
    //            UserId = "UTG",
    //            Pot = 50 + 100,
    //            VariablePot = 150,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.JackOfSpades,
    //                    (byte)Card.TenOfSpades
    //                }
    //            }
    //        }
    //    };

    //    //Act
    //    foreach (var playerState in playerStates)
    //    {
    //        var handRationg = HandEvaluator.EvalSevenCard(cardsOnTheTable, playerState.CardGr?.Cards ?? Array.Empty<byte>());
    //        playerState.BestHand = new BestHand
    //        {
    //            HandRating = handRationg,
    //            HandRank = HandEvaluator.HandRank(handRationg)
    //        };
    //    }
    //    PayoutDistributor.Distribute(playerStates, RoundStageType.Showdown, Domain.Enum.RakeType.None, 50, 0);

    //    var userIdPlayerState = playerStates
    //        .ToDictionary(k => k.UserId, v => v);
    //    //Assert
    //    Assert.Equal(0, userIdPlayerState["sb"].Payout);
    //    Assert.Equal(100, userIdPlayerState["sb"].ReturnedAmount);
    //    Assert.Equal(150, userIdPlayerState["bb"].Payout);
    //    Assert.Equal(200, userIdPlayerState["UTG"].Payout);

    //    Assert.Equal(100, userIdPlayerState["sb"].Stack);
    //    Assert.Equal(150, userIdPlayerState["bb"].Stack);
    //    Assert.Equal(200, userIdPlayerState["UTG"].Stack);
    //}

    //[Fact]
    //public void Distribute_with2thAllIns_ShouldBeCorrectDistribute3()
    //{
    //    //act
    //    var cardsOnTheTable = new List<byte>
    //    {
    //        (byte)Card.AceOfHearts,
    //        (byte)Card.SixOfHearts,
    //        (byte)Card.FiveOfClubs,
    //        (byte)Card.EightOfDiamonds,
    //        (byte)Card.FiveOfDiamonds,
    //    };

    //    var playerStates = new List<PlayerState>
    //    {
    //        new PlayerState //win1
    //        {
    //            UserId = "sb",
    //            Pot = 300,
    //            VariablePot = 300,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.SixOfClubs,
    //                    (byte)Card.AceOfDiamonds
    //                }
    //            }
    //        },
    //        new PlayerState//win 1
    //        {
    //            UserId = "bb",
    //            Pot = 300,
    //            VariablePot = 300,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.SixOfSpades,
    //                    (byte)Card.AceOfClubs
    //                }
    //            }
    //        }
    //    };

    //    //Act
    //    foreach (var playerState in playerStates)
    //    {
    //        var handRationg = HandEvaluator.EvalSevenCard(cardsOnTheTable, playerState.CardGr?.Cards ?? Array.Empty<byte>());
    //        playerState.BestHand = new BestHand
    //        {
    //            HandRating = handRationg,
    //            HandRank = HandEvaluator.HandRank(handRationg)
    //        };
    //    }
    //    PayoutDistributor.Distribute(playerStates, RoundStageType.Showdown, Domain.Enum.RakeType.None, 50, 0);

    //    var userIdPlayerState = playerStates
    //        .ToDictionary(k => k.UserId, v => v);
    //    //Assert
    //    Assert.Equal(300, userIdPlayerState["sb"].Payout);
    //    Assert.Equal(300, userIdPlayerState["sb"].Stack);
    //    Assert.Equal(300, userIdPlayerState["bb"].Payout);
    //    Assert.Equal(300, userIdPlayerState["bb"].Stack);
    //}

    //[Fact]
    //public void Distribute_with3thAllIns_ShouldBeCorrectDistribute3()
    //{
    //    //act
    //    var cardsOnTheTable = new List<byte>
    //    {
    //        (byte)Card.AceOfHearts,
    //        (byte)Card.SixOfHearts,
    //        (byte)Card.FiveOfClubs,
    //        (byte)Card.EightOfDiamonds,
    //        (byte)Card.FiveOfDiamonds,
    //    };

    //    var playerStates = new List<PlayerState>
    //    {
    //        new PlayerState //win1
    //        {
    //            UserId = "sb",
    //            Pot = 300,
    //            VariablePot = 250,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.FiveOfSpades,
    //                    (byte)Card.NineOfSpades
    //                }
    //            }
    //        },
    //        new PlayerState//win 1
    //        {
    //            UserId = "bb",
    //            Pot = 300,
    //            VariablePot = 50,
    //            ActionType = PlayerActionType.AllIn,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.NineOfHearts,
    //                    (byte)Card.FiveOfHearts
    //                }
    //            }
    //        },
    //        new PlayerState//win2
    //        {
    //            UserId = "UTG",
    //            Pot = 50 + 100,
    //            VariablePot = 150,
    //            ActionType = PlayerActionType.Fold,
    //            CardGr = new CardGr
    //            {
    //                Cards = new byte[]
    //                {
    //                    (byte)Card.JackOfSpades,
    //                    (byte)Card.TenOfSpades
    //                }
    //            }
    //        }
    //    };

    //    //Act
    //    foreach (var playerState in playerStates)
    //    {
    //        var handRationg = HandEvaluator.EvalSevenCard(cardsOnTheTable, playerState.CardGr?.Cards ?? Array.Empty<byte>());
    //        playerState.BestHand = new BestHand
    //        {
    //            HandRating = handRationg,
    //            HandRank = HandEvaluator.HandRank(handRationg)
    //        };
    //    }
    //    PayoutDistributor.Distribute(playerStates, RoundStageType.Showdown, Domain.Enum.RakeType.None, 50, 0);

    //    var userIdPlayerState = playerStates
    //        .ToDictionary(k => k.UserId, v => v);
    //    //Assert
    //    Assert.Equal(375, userIdPlayerState["sb"].Payout);
    //    Assert.Equal(375, userIdPlayerState["bb"].Payout);
    //    Assert.Equal(0, userIdPlayerState["UTG"].Payout);

    //    Assert.Equal(375, userIdPlayerState["sb"].Stack);
    //    Assert.Equal(375, userIdPlayerState["bb"].Stack);
    //    Assert.Equal(0, userIdPlayerState["UTG"].Stack);
    //}

    //[Fact]
    //public void Distribute_with4thAllIns_ShouldBeCorrectDistribute3()
    //{
    //    //act
    //    var playerStates = new List<PlayerState>
    //    {
    //        new PlayerState //loser
    //        {
    //            UserId = "sb",
    //            Pot = 50 + 100,
    //            VariablePot = 250,
    //            ActionType = PlayerActionType.Fold,
    //        },
    //        new PlayerState//win 1
    //        {
    //            UserId = "bb",
    //            Pot = 50 + 100,
    //            VariablePot = 50,
    //            ActionType = PlayerActionType.AllIn,
    //        }
    //    };

    //    //Act
    //    PayoutDistributor.Distribute(playerStates, RoundStageType.Flop, Domain.Enum.RakeType.None, 50, 0);

    //    var userIdPlayerState = playerStates
    //        .ToDictionary(k => k.UserId, v => v);
    //    //Assert
    //    Assert.Equal(0, userIdPlayerState["sb"].Payout);
    //    Assert.Equal(300, userIdPlayerState["bb"].Payout);

    //    Assert.Equal(0, userIdPlayerState["sb"].Stack);
    //    Assert.Equal(300, userIdPlayerState["bb"].Stack);
    //}

    //[Fact]
    //public void Distribute_with4thAllIns_ShouldBeCorrectDistribute4()
    //{
    //    //act
    //    var playerStates = new List<PlayerState>
    //    {
    //        new PlayerState //loser
    //        {
    //            UserId = "sb",
    //            Pot = 150,
    //            VariablePot = 250,
    //            ActionType = PlayerActionType.Fold,
    //        },
    //        new PlayerState//win 1
    //        {
    //            UserId = "bb",
    //            Pot = 150+200,
    //            VariablePot = 50,
    //            ActionType = PlayerActionType.AllIn,
    //        }
    //    };

    //    //Act
    //    PayoutDistributor.Distribute(playerStates, RoundStageType.Flop, Domain.Enum.RakeType.None, 50, 0);

    //    var userIdPlayerState = playerStates
    //        .ToDictionary(k => k.UserId, v => v);
    //    //Assert
    //    Assert.Equal(0, userIdPlayerState["sb"].Payout);
    //    Assert.Equal(300, userIdPlayerState["bb"].Payout);
    //    Assert.Equal(200, userIdPlayerState["bb"].ReturnedAmount);

    //    Assert.Equal(0, userIdPlayerState["sb"].Stack);
    //    Assert.Equal(500, userIdPlayerState["bb"].Stack);
    //}

    //[Fact]
    //public void Distribute_with4thAllIns_ShouldBeCorrectDistribute5()
    //{
    //    //act
    //    var playerStates = new List<PlayerState>
    //    {
    //        new PlayerState //loser
    //        {
    //            UserId = "sb",
    //            Pot = 0.04M,
    //            Stack = 0.86M,
    //            VariablePot = 0.04M,
    //            BestHand = new BestHand{ HandRating = 5 },
    //            ActionType = PlayerActionType.Call,
    //        },
    //        new PlayerState//win 1
    //        {
    //            UserId = "bb",
    //            Pot = 0.04M,
    //            Stack = 0.76M,
    //            BestHand = new BestHand{ HandRating = 15},
    //            VariablePot = 0.04M,
    //            ActionType = PlayerActionType.Call,
    //        }
    //    };

    //    //Act
    //    PayoutDistributor.Distribute(playerStates, RoundStageType.Showdown, Domain.Enum.RakeType.None, 50, 0);

    //    var userIdPlayerState = playerStates
    //        .ToDictionary(k => k.UserId, v => v);
    //    //Assert
    //    Assert.Equal(0.08M, userIdPlayerState["sb"].Payout);
    //    Assert.Equal(0, userIdPlayerState["bb"].Payout);
    //    Assert.Equal(0, userIdPlayerState["bb"].ReturnedAmount);

    //    Assert.Equal(0.94M, userIdPlayerState["sb"].Stack);
    //    Assert.Equal(0.76M, userIdPlayerState["bb"].Stack);
    //}

    //[Fact]
    //public void IsRakeOff_WhenBBhasLeft_ShouldBeRakeOffTrue()
    //{
    //    var lobby = new NoLimitHoldemLobbyDto
    //    {
    //        RakeType = NoLimitHoldemLobbyDto.Types.RakeType.ContributedRake
    //    };
    //    var round = new NoLimitHoldemRound
    //    {
    //        RoundStageType = RoundStageType.PreFlop,
    //        Lobby = lobby,
    //    };
    //    round.Bets.Add(new NoLimitHoldemBetDto
    //    {
    //        Stage = default,
    //        PlayerActionType = NoLimitHoldemBetDto.Types.PlayerActionType.SmallBlind,
    //        BetAmount = 1M
    //    });
    //    round.Bets.Add(new NoLimitHoldemBetDto
    //    {
    //        Stage = default,
    //        PlayerActionType = NoLimitHoldemBetDto.Types.PlayerActionType.BigBlind,
    //        BetAmount = 2M
    //    });

    //    var rakeOff = PayoutDistributor.IsRakeOff(round);

    //    Assert.True(rakeOff);
    //}
}
