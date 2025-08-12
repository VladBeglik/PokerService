using Poker.App.Infrastructure;
using Poker.App.Lobbies.Commands;
using Poker.App.Test.Infrastructure;
using Poker.Domain;

namespace Poker.App.Test.Lobbies.Commands;

public class Run1RoundInitCommandTest : TestBase
{

    /*
    g1 Состав игроков не изменился, тогда перед началом новой раздачи баттон переходит на 1 место,
    МБ ставит 2 место, ББ ставит 3 место, 4 место по желанию может поставить Страдл, если 4 место не ставит Страдл,
    1 место может поставить Миссисипи (так как находится на позиции BUTTON), тоже по желанию.
    */
    [Fact]
    public void MoveBlindTestG1()
    {
        var oldRound = CreateOldRound();
        var newRound = CreateNewRound(oldRound);


        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.NotNull(newRound.Blinds!);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });
    }

    /*
    g2 Выбыли игроки с мест 5 или 6 или оба, все перестановки происходят также как в пункте g1.
    */
    [Fact]
    public void MoveBlindTestG2()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 5, 6 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.NotNull(newRound.Blinds!);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });
    }

    /*
    g3    Если выбыл игрок с места 4, тогда страдл может поставить игрок на месте 5, если и он выбыл, тогда игрок на месте 6,
    если и он выбыл тогда игрок на месте 1 (последний кто может поставить страдл это игрок у которого на месте стоит баттон).
    Остальные перестановки происходят также как в пункте 1.
    */
    [Fact]
    public void MoveBlindTestG3()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 4 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.NotNull(newRound.Blinds!);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });
    }
    /*
    g4 Если выбыл игрок с места 3, тогда ББ ставит игрок на месте 4, если и он выбыл, тогда ББ ставит игрок на месте 5 и т.д.
    Соответственно страдл может поставить игрок на следующем месте после ББ (последнее место где можно поставить страдл это место где баттон),
    все остальные движения происходят согласно пункту g1
    */
    [Fact]
    public void MoveBlindTestG4()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 3 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.BigBlind });
    }
    /*
    g5  Если выбыл игрок с места 2, раздача происходит без МБ, все остальные перестановки происходят согласно вышеизложенным пунктам
    */
    [Fact]
    public void MoveBlindTestG5()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 2 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind, RoundPlayer: null });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });
    }
    /*
    g6  Если выбыл игрок с места 1, баттон остается на пустом месте, Миссисипи невозможен, все остальные перестановки происходят согласно вышеизложенным пунктам.
    */
    [Fact]
    public void MoveBlindTestG6()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 1 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button, RoundPlayer: null });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });
    }
    /*
    g7  Если в игре осталось два человека на 1 и 2 месте, тогда баттон переходит  на 2 место (минуя первое место), а игрок на 2 месте ставит МБ,
    а игрок на месте 1 ставит ББ (стандартная расстановка при игре вдвоем игрок на баттоне ставит МБ, его противник ставит ББ)
    Затем в новой раздачи баттон переходит на другого игрока он также ставит МБ, а игрок на месте 1 ставит ББ (получается стандартная расстановка при игре вдвоем)
    */
    [Fact]
    public void MoveBlindTestG7()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 3, 4, 5, 6 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.BigBlind });
    }
    /*
    g8  Если остались два игрока на 1 месте и любом другом, кроме 2_го, баттон стоит на 1 месте,
    а игрок на любом другом месте кроме второго ставит ББ,
    игра происходит без МБ. Затем в новой раздачи баттон переходит на другого игрока он также ставит МБ,
    а игрок на месте 1 ставит ББ (получается стандартная расстановка при игре вдвоем).
    */
    [Fact]
    public void MoveBlindTestG8()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 2, 3, 5, 6 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 2);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind, RoundPlayer: null });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.BigBlind });

        var secondRound = CreateNewRound(newRound);
        Run1IRoundInitCommandHandler.MoveBlinds(newRound, secondRound);

        Assert.Distinct(secondRound.Blinds!.Select(x => x.BlindType));
        Assert.True(secondRound.Blinds!.Count == 3);
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.Button });
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.SmallBlind });
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.BigBlind });
    }
    /*
    g9  Если остались два игрока на 2 месте и любом другом кроме 1_го, тогда 2 место ставит МБ, а любое другое кроме 1_го ставит ББ,
    баттон при этом переходит сразу на 2 место (минуя первое место). Затем в новой раздаче баттон переходит на оставшегося игрока и он же ставит МБ,
    а игрок на 2 месте ставит ББ. (получается стандартная расстановка при игре вдвоем)
    */
    [Fact]
    public void MoveBlindTestG9()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 1, 3, 5, 6 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 2);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.BigBlind });

        var secondRound = CreateNewRound(newRound);
        Run1IRoundInitCommandHandler.MoveBlinds(newRound, secondRound);

        Assert.Distinct(secondRound.Blinds!.Select(x => x.BlindType));
        Assert.True(secondRound.Blinds!.Count == 3);
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.Button });
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.SmallBlind });
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.BigBlind });
    }
    /*
    g10  Если осталось два игрока на любых местах, кроме 1 и 2, игрок на ближайшем по часовой стрелке месте к баттону ставит ББ,
    игра проходит без МБ, а баттон стоит на пустом 1 месте. Затем в новой раздаче баттон переходит на игрока, который ставил ББ и он же ставит МБ,
     а другой игрок ставит ББ. (получается стандартная расстановка при игре вдвоем)
    */
    [Fact]
    public void MoveBlindTestG10()
    {
        var oldRound = CreateOldRound();
        var leaveSetNumbers = new[] { 1, 2, 5, 6 };
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => leaveSetNumbers.Contains(_.SeatNumber)).Select(_ => _.UserId).ToArray();
        var newRound = CreateNewRound(oldRound, leavePlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);

        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 2);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });

        var secondRound = CreateNewRound(newRound);

        Run1IRoundInitCommandHandler.MoveBlinds(newRound, secondRound);

        Assert.Distinct(secondRound.Blinds!.Select(x => x.BlindType));
        Assert.True(secondRound.Blinds!.Count == 3);
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.Button });
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.SmallBlind });
        Assert.Contains(secondRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.BigBlind });
    }
    /*
    g11  Было свободно или освободилось место 4, 5 или 6. Игрок туда садится, все передвижения баттона и блайндов происходят согласно пункту g1.
    */
    [Fact]
    public void MoveBlindTestG11()
    {
        var oldRound = CreateOldRound();
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => _.SeatNumber == 4).Select(_ => _.UserId).ToArray();

        var newPlayers = new List<RoundPlayer>()
        {
            new RoundPlayer()
            {
                Player =  new Player()
                {
                    LobbyId = 1,
                    SeatNumber = 4,
                    IsReservation = false,
                    UserId = Guid.NewGuid().ToString(),
                    SessionId = Guid.NewGuid().ToString(),
                    SeatingTime = _clock.GetNow()
                }
            }
        };

        foreach (var roundPlayer in newPlayers)
        {
            roundPlayer.SeatNumber = roundPlayer.Player!.SeatNumber;
            roundPlayer.UserId = roundPlayer.UserId;
        }

        var newRound = CreateNewRound(oldRound, leavePlayers, newPlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });
    }
    /*
    g12  Если освободилось место 3 и игрок туда садится он ставит ББ, все остальное происходит как обычно.
    */
    [Fact]
    public void MoveBlindTestG12()
    {
        var oldRound = CreateOldRound();
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => _.SeatNumber == 3).Select(_ => _.UserId).ToArray();

        var newPlayers = new List<RoundPlayer>()
        {
            new RoundPlayer()
            {
                Player =  new Player()
                {
                    LobbyId = 1,
                    SeatNumber = 3,
                    IsReservation = false,
                    UserId = Guid.NewGuid().ToString(),
                    SessionId = Guid.NewGuid().ToString(),
                    SeatingTime = _clock.GetNow()
                }
            }
        };

        foreach (var roundPlayer in newPlayers)
        {
            roundPlayer.SeatNumber = roundPlayer.Player!.SeatNumber;
            roundPlayer.UserId = roundPlayer.UserId;
        }

        var newRound = CreateNewRound(oldRound, leavePlayers, newPlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind } && _.RoundPlayer!.UserId == newPlayers.First().UserId);
    }
    /*
    g13  Если освободилось несколько мест подряд начиная с 3_го,то игрок если садится на 3_е или ближайшее к нему по часовой стрелке место ставит ББ,
    если заходят сразу несколько игроков, то игрок если садящийся на 3_е или ближайшее к нему по часовой стрелке место ставит ББ,
    остальные новенькие ставят гостевой равный ББ
    */
    [Fact]
    public void MoveBlindTestG13()
    {
        var oldRound = CreateOldRound();
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => _.SeatNumber is 3 or 4).Select(_ => _.UserId).ToArray();

        var newPlayers = new List<RoundPlayer>()
        {
            new RoundPlayer()
            {
                Player =  new Player()
                {
                    LobbyId = 1,
                    SeatNumber = 4,
                    IsReservation = false,
                    UserId = Guid.NewGuid().ToString(),
                    SessionId = Guid.NewGuid().ToString(),
                    SeatingTime = _clock.GetNow()
                }
            }
        };

        foreach (var roundPlayer in newPlayers)
        {
            roundPlayer.SeatNumber = roundPlayer.Player!.SeatNumber;
            roundPlayer.UserId = roundPlayer.UserId;
        }

        var newRound = CreateNewRound(oldRound, leavePlayers, newPlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.BigBlind } && _.RoundPlayer!.UserId == newPlayers.First().UserId);
    }
    /*
    g14  Если освободилось только 2 место, игрок на него садится, он пропускает одну раздачу. В первой раздача ББ будет на 3 месте, баттон на 1,
    на место 2 карты не раздают и игра проходит без МБ. Вторая раздача( следующая за первой) баттон переходит на 2 место,
    этот игрок ставит гостевой BB и входит в игру, МБ ставит 3 место, ББ ставит 4 место. Дальнейшие раздачи происходят по стандартным правилам
    */
    [Fact]
    public void MoveBlindTestG14()
    {
        var oldRound = CreateOldRound();
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => _.SeatNumber is 2).Select(_ => _.UserId).ToArray();

        var newPlayers = new List<RoundPlayer>()
        {
            new RoundPlayer()
            {
                Player =  new Player()
                {
                    LobbyId = 1,
                    SeatNumber = 2,
                    IsReservation = false,
                    UserId = Guid.NewGuid().ToString(),
                    SessionId = Guid.NewGuid().ToString(),
                    SeatingTime = _clock.GetNow()
                }
            }
        };

        foreach (var roundPlayer in newPlayers)
        {
            roundPlayer.SeatNumber = roundPlayer.Player!.SeatNumber;
            roundPlayer.UserId = roundPlayer.UserId;
        }

        var newRound = CreateNewRound(oldRound, leavePlayers, newPlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 2);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });

        var secondRound = CreateNewRound(newRound);

        Run1IRoundInitCommandHandler.MoveBlinds(newRound, secondRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.BigBlind });
    }
    /*
    g15  Если освободилось место 1 и игрок туда садится, он ставит гостевой равный ББ и вступает в игру на позиции баттон,
    МБ будет на месте 2, ББ на месте 3. Дальнейшие раздачи происходят по стандартным правилам
    */
    [Fact]
    public void MoveBlindTestG15()
    {
        var oldRound = CreateOldRound();
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => _.SeatNumber is 1).Select(_ => _.UserId).ToArray();

        var newPlayers = new List<RoundPlayer>()
        {
            new RoundPlayer()
            {
                Player =  new Player()
                {
                    LobbyId = 1,
                    SeatNumber = 1,
                    IsReservation = false,
                    UserId = Guid.NewGuid().ToString(),
                    SessionId = Guid.NewGuid().ToString(),
                    SeatingTime = _clock.GetNow()
                }
            }
        };

        foreach (var roundPlayer in newPlayers)
        {
            roundPlayer.SeatNumber = roundPlayer.Player!.SeatNumber;
            roundPlayer.UserId = roundPlayer.UserId;
        }

        var newRound = CreateNewRound(oldRound, leavePlayers, newPlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 3);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.SmallBlind });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.BigBlind });
    }
    /*
    g16  Если освободились сразу места 2 и 3, то игрок садящийся на место 2 ставит ББ, баттон стоит на месте 1,
    игра проходит без МБ. В следующий раздаче место 2 ставит МБ, следующее за ним по часовой стрелке место ставит ББ,
    баттон остается на 1 месте. Дальнейшие раздачи происходят по стандартным правилам.
    */
    [Fact]
    public void MoveBlindTestG16()
    {
        var oldRound = CreateOldRound();
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => _.SeatNumber is 2 or 3).Select(_ => _.UserId).ToArray();

        var newPlayers = new List<RoundPlayer>()
        {
            new RoundPlayer()
            {
                Player =  new Player()
                {
                    LobbyId = 1,
                    SeatNumber = 2,
                    IsReservation = false,
                    UserId = Guid.NewGuid().ToString(),
                    SessionId = Guid.NewGuid().ToString(),
                    SeatingTime = _clock.GetNow()
                }
            }
        };

        foreach (var roundPlayer in newPlayers)
        {
            roundPlayer.SeatNumber = roundPlayer.Player!.SeatNumber;
            roundPlayer.UserId = roundPlayer.UserId;
        }

        var newRound = CreateNewRound(oldRound, leavePlayers, newPlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 2);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 1, BlindType: BlindType.Button });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 2, BlindType: BlindType.BigBlind } && _.RoundPlayer!.UserId == newPlayers.First().UserId);
    }
    /*
    g17  Если освободилось несколько мест начиная с 1_го по часовой стрелке, то баттон переходит сразу на место перед ближайшим (оставшимся) игроком,
    ближайший (оставшийся) игрок ставит ББ, игра проходит без МБ. В этом случае все новые игроки вступают в игру сразу, поставив гостевой равный ББ.
    Дальнейшие раздачи происходят по стандартным правилам.
    */
    [Fact]
    public void MoveBlindTestG17()
    {
        var oldRound = CreateOldRound();
        var leavePlayers = oldRound.RoundPlayers!.Where(_ => _.SeatNumber is 1 or 2 or 3).Select(_ => _.UserId).ToArray();

        var newPlayers = new List<RoundPlayer>()
        {
            new RoundPlayer()
            {
                Player =  new Player()
                {
                    LobbyId = 1,
                    SeatNumber = 2,
                    IsReservation = false,
                    UserId = Guid.NewGuid().ToString(),
                    SessionId = Guid.NewGuid().ToString(),
                    SeatingTime = _clock.GetNow()
                }
            }
        };

        foreach (var roundPlayer in newPlayers)
        {
            roundPlayer.SeatNumber = roundPlayer.Player!.SeatNumber;
            roundPlayer.UserId = roundPlayer.UserId;
        }

        var newRound = CreateNewRound(oldRound, leavePlayers, newPlayers);

        Run1IRoundInitCommandHandler.MoveBlinds(oldRound, newRound);
        Assert.Distinct(newRound.Blinds!.Select(x => x.BlindType));
        Assert.True(newRound.Blinds!.Count == 2);
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 3, BlindType: BlindType.Button, RoundPlayer: null });
        Assert.Contains(newRound.Blinds!, _ => _ is { SeatNumber: 4, BlindType: BlindType.BigBlind });
    }

    #region CreateOldRound

    /// <summary>
    ///  Дефолтный раунд после которого нужно двигать блаинды пункт G ТЗ
    ///  Возьмем, для примера, что у нас за столом сидят 6 игроков, на 1,2,3,4,5 и 6 местах.
    ///  Была завершена раздача где, баттон был на 6 месте, МБ был на 1 месте, ББ был на 2 месте
    /// </summary>
    /// <returns>Round</returns>
    private Round CreateOldRound()
    {
        var sessionId = Guid.NewGuid().ToString();

        var lobby = new Lobby()
        {
            Id = 1,
            GameType = GameTypeSys.NoLimitHoldem
        };
        var round = new Round() { LobbyId = lobby.Id, Lobby = lobby };

        var playerStateList = new List<Player>()
        {
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                LobbyId = lobby.Id,
                SeatNumber = 1,
                IsReservation = false,
                SeatingTime = _clock.GetNow(),
                SessionId = sessionId
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                LobbyId = lobby.Id,
                SeatNumber = 2,
                IsReservation = false,
                SeatingTime = _clock.GetNow(),
                SessionId = sessionId
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                LobbyId = lobby.Id,
                SeatNumber = 3,
                IsReservation = false,
                SeatingTime = _clock.GetNow(),
                SessionId = sessionId
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                LobbyId = lobby.Id,
                SeatNumber = 4,
                IsReservation = false,
                SeatingTime = _clock.GetNow(),
                SessionId = sessionId
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                LobbyId = lobby.Id,
                SeatNumber = 5,
                IsReservation = false,
                SeatingTime = _clock.GetNow(),
                SessionId = sessionId
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                LobbyId = lobby.Id,
                SeatNumber = 6,
                IsReservation = false,
                SeatingTime = _clock.GetNow(),
                SessionId = sessionId
            }
        };

        round.RoundPlayers = new List<RoundPlayer>()
        {
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                SeatNumber = 1,
                Player = playerStateList.First(_=> _.SeatNumber == 1),
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                SeatNumber = 2,
                Player = playerStateList.First(_=> _.SeatNumber == 2),
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                SeatNumber = 3,
                Player = playerStateList.First(_=> _.SeatNumber == 3),
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                SeatNumber = 4,
                Player = playerStateList.First(_=> _.SeatNumber == 4),
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                SeatNumber = 5,
                Player = playerStateList.First(_=> _.SeatNumber == 5),
            },
            new()
            {
                UserId = Guid.NewGuid().ToString(),
                SeatNumber = 6,
                Player = playerStateList.First(_=> _.SeatNumber == 6),
            },
        };

        round.Blinds = new List<Blind>()
        {
            new()
            {
                BlindType = BlindType.Button,
                SeatNumber = 6,
                RoundPlayer = round.RoundPlayers.First(_ => _.SeatNumber == 6)
            },
            new()
            {
                BlindType = BlindType.SmallBlind,
                SeatNumber = 1,
                RoundPlayer = round.RoundPlayers.First(_ => _.SeatNumber == 6)
            },
            new()
            {
                BlindType = BlindType.BigBlind,
                SeatNumber = 2,
                RoundPlayer = round.RoundPlayers.First(_ => _.SeatNumber == 6)
            },
        };

        return round;
    }

    #endregion

    #region CreateNewRound

    private Round CreateNewRound(Round oldRound, string[]? leavePlayers = null, List<RoundPlayer>? newPlayers = null)
    {
        leavePlayers ??= Array.Empty<string>();
        newPlayers ??= new List<RoundPlayer>();

        var newRound = new Round()
        {
            LobbyId = oldRound.LobbyId,
            Lobby = oldRound.Lobby,
            RoundPlayers = oldRound.RoundPlayers!.Where(_ => !leavePlayers.Contains(_.UserId)).ToList()
        };

        foreach (var player in newPlayers!)
            newRound.RoundPlayers.Add(player);

        return newRound;
    }

    #endregion
}
