namespace Poker.App.Lobbies.Infrastructure;

//public class LobbyExtensions
//{
//    public static PlayerState? SetCurrentBetter(NoLimitHoldemRound round, LocalDateTime now)
//    {
//        var nextBetter = default(PlayerState?);

//        if (round.CurrBetter == null)
//        {
//            if (round.Players.Count(x => (x.ActionType is PlayerActionType.Fold or PlayerActionType.AllIn) || x.IsLeave) + 1 >= round.Players.Length)
//                return default;

//            nextBetter = round.Players.FirstOrDefault(x => (x.ActionType != PlayerActionType.Fold && x.ActionType != PlayerActionType.AllIn) || x.IsLeave);
//        }
//        else if (!round.CurrBetter.IsBetAccepted)
//        {
//            return round.CurrBetter;
//        }
//        else
//        {
//            var currBetterIndex = default(int?);
//            var firstBeforeCurrBetterIndex = default(int?);
//            var firstAfterCurrBetterIndex = default(int?);

//            for (var i = 0; i < round.Players.Length; i++)
//            {
//                var player = round.Players[i];

//                if (player.UserId == round.CurrBetter.UserId)
//                {
//                    currBetterIndex = i;
//                }

//                if (!player.IsBetAccepted)
//                {
//                    if (currBetterIndex == null)//если алгоритм не дошел до текущего игрока
//                    {
//                        if (firstBeforeCurrBetterIndex == null)
//                            firstBeforeCurrBetterIndex = i;//заполнить самого первого игрока
//                    }
//                    else
//                    {
//                        if (firstAfterCurrBetterIndex == null && currBetterIndex != i)//взять только самого первого игрока после текущего
//                            firstAfterCurrBetterIndex = i;
//                    }
//                }
//            }

//            if (firstAfterCurrBetterIndex != null)
//            {
//                nextBetter = round.Players[firstAfterCurrBetterIndex.Value];
//            }
//            else if (firstBeforeCurrBetterIndex != null)
//            {
//                nextBetter = round.Players[firstBeforeCurrBetterIndex.Value];
//            }
//        }

//        if (nextBetter == null)
//        {
//        }
//        else if (round.CurrBetter == nextBetter)
//        {
//            round.CurrBetter = default;
//        }
//        else
//        {
//            nextBetter.StartDateTimeOfBet = now;
//            round.CurrBetter = nextBetter;
//        }
//        return nextBetter;
//    }

//    public static PlayerState? SetCurrentBetterWhenStartingRoundOfBetting(NoLimitHoldemRound round, LocalDateTime now)
//    {
//        var currBetter = default(PlayerState?);
//        if(round.RoundStageType != RoundStageType.PreFlop)
//        {
//            if (round.Players.Length == 2)
//            {
//                if (round.Players[0].SeatStatus.HasFlag(BlindType.Button))
//                {
//                    var player = round.Players[1];
//                    if (player.IsLeave)
//                        return default;
//                    currBetter = player;
//                }
//                else if (round.Players[1].SeatStatus.HasFlag(BlindType.Button))
//                {
//                    var player = round.Players[0];
//                    if (player.IsLeave)
//                        return default;
//                    currBetter = player;
//                }
//                else
//                {
//                    //TODO: Проверить кейс
//                    var button = round.LobbyState.LobbySeats.First(x => x.SeatStatus.HasFlag(BlindType.Button));
//                    currBetter = round.LobbyState.LobbySeats.Skip(button.SeatNumber + 1).FirstOrDefault(x => x.IsPlay)?.PlayerState
//                        ?? round.LobbyState.LobbySeats.FirstOrDefault(x => x.IsPlay)?.PlayerState;
//                }
//            }
//            else
//            {
//                currBetter = round.Players
//                    .FirstOrDefault(x => x.ActionType != PlayerActionType.AllIn && x.ActionType != PlayerActionType.Fold && !x.IsLeave);
//            }
//        }
//        else
//        {
//            currBetter = round.Players
//                .SkipWhile(x => x.SeatStatus == BlindType.BigBlind).Skip(2).FirstOrDefault(x => !x.IsLeave) ?? round.Players.FirstOrDefault(x => !x.IsLeave);
//        }

//        round.CurrBetter = currBetter;
//        return currBetter;
//    }
//}
