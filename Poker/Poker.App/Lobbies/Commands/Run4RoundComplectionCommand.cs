using Poker.App.Infrastructure;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.Domain;

namespace Poker.App.Lobbies.Commands;

internal class Run4RoundComplectionCommand : IRequest
{
    public int LobbyId { get; set; }
}
internal class Run4RoundOverCommandHandler : IRequestHandler<Run4RoundComplectionCommand, Unit>
{
    #region Fields
    readonly IClientHub _clientHub;
    readonly IKafkaProducer _kafkaProducer;
    readonly IClock _clock;
    readonly IPokerDbContext _ctx;
    readonly ILobbyState _lobbyState;
    readonly ILobbyQueue _lobbyQueue;
    #endregion

    #region Ctor
    public Run4RoundOverCommandHandler(IClientHub clientHub, IKafkaProducer kafkaProducer, IClock clock, IPokerDbContext ctx, ILobbyState lobbyState, ILobbyQueue lobbyQueue)
    {
        _clientHub = clientHub;
        _kafkaProducer = kafkaProducer;
        _clock = clock;
        _ctx = ctx;
        _lobbyState = lobbyState;
        _lobbyQueue = lobbyQueue;
    }
    #endregion

    public async Task<Unit> Handle(Run4RoundComplectionCommand r, CancellationToken ct)
    {
        var round = _lobbyState.GetCurrentRound(r.LobbyId);
        var players = round!.RoundPlayers;

        round.EndDatetime = _clock.GetNow();
        round.CurrMoverUserId = default;
        round.CurrMoveId++;

        if (round.RoundPlayers.All(_ => !_.IsLeave && _.FixedActionType is PlayerActionType.Fold or PlayerActionType.AllIn or PlayerActionType.Bet
                or PlayerActionType.Call or PlayerActionType.Raise) &&
            round.RoundPlayers.Count(_ => _.FixedActionType == PlayerActionType.AllIn) > 0)
        {
            while (round.Phase != RoundPhase.Showdown)
            {
                RoundExtentions.CleanOldRoundForBettingState(round);
                await RoundExtentions.GiveCardsOnTable(_clientHub ,round);
                round.Phase = (RoundPhase)((int)round.Phase + 1);
            }
        }
        else
        {
            round.Phase = round.Phase == RoundPhase.River && round.RoundPlayers.Where(_ => !_.IsLeave && _.FixedActionType != PlayerActionType.Fold).Skip(1).Any()
                ? RoundPhase.Showdown
                : RoundPhase.RoundCompletionWithoutShowdown;
        }

        if (round.Phase == RoundPhase.Showdown)
        {
            SetBestHandsOfPlayers(round);
        }

        RoundExtentions.CleanOldRoundForBettingState(round);
        var rakeOff = PayoutDistributor.IsRakeOff(round);
        PayoutDistributor.Distribute(players, round.Phase, (RakeType)round.Lobby!.RakeType, round.Lobby.RakeValue, round.Lobby.BigBlind, rakeOff);
        //UpdateLocalVpip(round);

        await _clientHub.RoundComplected(RoundComplectedVm.Map(round));
        //await _kafkaProducer.RoundIsOver(round);

        _lobbyQueue.Add(r.LobbyId, new Run1RoundInitCommand { LobbyId = r.LobbyId }, 10_000);

        return Unit.Value;
    }

    private static void SetBestHandsOfPlayers(Round round)
    {
        var isSevenCards = round.RoundPlayers.First(_ => _.Cards != default).Cards!.Count() == 2;

        foreach (var player in round.RoundPlayers)
        {
            if (player.FixedActionType != PlayerActionType.Fold && !player.IsLeave)
            {
                var handRating = isSevenCards
                    ? HandEvaluator.EvalSevenCard(round.TableCards, player.Cards!)
                    : HandEvaluator.EvalNineCard(round.TableCards, player.Cards!);

                player.BestHand = new BestHand
                {
                    HandRating = handRating,
                    HandRank = HandEvaluator.HandRank(handRating)
                };
            }

        }
    }

    ///// <summary>
    ///// Исключить пассивных игроков
    ///// </summary>
    ///// <remarks>
    ///// Исключить игроков:
    ///// 1. пасивно играли более 3 раунда
    ///// 2. с нулевым стеком
    ///// 3. маленький localVpip
    ///// нельзя исключать если не прошло установленное время call time
    ///// </remarks>
    ///// <returns></returns>
    ////private async Task AutoLeavingForPassivePlayers(NoLimitHoldemLobbyState lobbyState, LobbySeat[] LobbySeats)
    ////{
    ////    var vPipLevel = lobbyState.Lobby.VPipLevel;
    ////    var now = _clock.GetNow();
    ////    foreach (var lobbySeat in LobbySeats)
    ////    {
    ////        if (lobbySeat.IsPlay)
    ////        {
    ////            var playerState = lobbySeat.PlayerState;

    ////            if (playerState == null)
    ////            {
    ////                lobbySeat.IsPlay = false;
    ////                continue;
    ////            }

    ////            обработка calltime
    ////            if (playerState.CalltimeTrigger
    ////                && (playerState.Stack <= playerState.StartBuyIn
    ////                    || playerState.SeatingTime.PlusMinutes(lobbyState.Lobby.Calltime) < now))
    ////            {
    ////                playerState.CalltimeTrigger = false;
    ////                await ReturnBalance(playerState, lobbyState);
    ////                continue;
    ////            }


    ////            Исключить игроков:
    ////            1.пасивно играли более 3 раунда
    ////            2.с нулевым стеком
    ////            3.маленький localVpip
    ////            нельзя исключать если не прошло установленное время call time

    ////            if (vPipLevel > 0
    ////                    && playerState.RoundIndex > 3
    ////                    && playerState.LocalVpipIndex / playerState.RoundIndex * 100 < vPipLevel
    ////                || playerState.Stack < 1
    ////                || playerState.PassiveRoundsCount > 3)

    ////            {
    ////                await ReturnBalance(playerState, lobbyState);
    ////            }
    ////        }
    ////    }
    ////}

    ////private async Task DealMoreCards(NoLimitHoldemRound round)
    ////{
    ////    if (!round.Players.Where(x => x.ActionType != PlayerActionType.Fold && !x.IsLeave).Skip(1).Any())
    ////        return;

    ////    while (round.RoundStageType != RoundStageType.River)
    ////    {
    ////        round.RoundStageType = (RoundStageType)((int)round.RoundStageType + 1);
    ////        await Task.Delay(1500);
    ////        await StartRoundOfBettingCommandHandler.GiveCardsOnTheTable(round, _notificationHandler);
    ////    }

    ////    round.RoundStageType = RoundStageType.Showdown;
    ////}


    ////public async Task ReturnBalanceOfLeftPlayers(PlayerState[] players, int lobbyId, int? clubId, int? allianceId)
    ////{
    ////    var userIdLeftUserPairs = players
    ////        .Where(x => x.IsLeave)
    ////        .ToDictionary(k => k.UserId, v => v);

    ////    if (!userIdLeftUserPairs.Any())
    ////        return;

    ////    var bookings = await _ctx.Sessions
    ////        .Where(x => x.LobbyId == lobbyId && userIdLeftUserPairs.Keys.Contains(x.UserId) && !x.IsDeleted)
    ////        .ToListAsync();

    ////    var now = _clock.GetNow();
    ////    var transactionIds = new List<string>();

    ////    foreach (var userIdGr in bookings.GroupBy(x => x.UserId))
    ////    {
    ////        foreach (var booking in userIdGr)
    ////        {
    ////            if (booking.BalanceReservedId != null)
    ////            {
    ////                transactionIds.Add(booking.BalanceReservedId);
    ////            }
    ////            booking.IsDeleted = true;
    ////        }

    ////        await _kafkaProducer.SessionClosed(userIdLeftUserPairs[userIdGr.Key], transactionIds, clubId, allianceId, now);

    ////        transactionIds.Clear();
    ////    }

    ////    await _ctx.SaveChangesAsync();
    ////}

    ////public void UpdateLocalVpip(NoLimitHoldemRound round)
    ////{
    ////    foreach (var player in round.Players)
    ////    {
    ////        player.RoundIndex++;

    ////        if (player.SeatStatus == default && player.Pot > 0
    ////            || player.SeatStatus.HasFlag(BlindType.SmallBlind) && player.Pot > round.Lobby.SmallBlind
    ////            || player.SeatStatus.HasFlag(BlindType.BigBlind) && player.Pot > round.Lobby.BigBlind)
    ////        {
    ////            player.LocalVpipIndex++;
    ////        }
    ////    }
    ////}
}
