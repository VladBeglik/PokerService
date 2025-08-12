using Poker.Domain;

namespace Poker.App.Lobbies.Infrastructure;

public static class PayoutDistributor
{
    public static void Distribute(IEnumerable<IPayoutDistribion> players, RoundPhase roundPhase, RakeType rakeType, int rakeValue, decimal bigBlind, bool rakeOff = false)
    {
        foreach (var player in players)
            player.VariablePot = player.Pot;

        if (!players.Any(x => x.FixedActionType != PlayerActionType.Fold && !x.IsLeave))
        {
            foreach (var player in players)
            {
                player.ReturnedAmount = player.VariablePot;
                player.Player!.Stack += player.ReturnedAmount;
            }
        }
        else if (roundPhase != RoundPhase.Showdown)
        {
            var winner = players.First(x => x.FixedActionType != PlayerActionType.Fold && !x.IsLeave);

            ReturnExcess(players, bigBlind);

            if (!rakeOff)
                DistributeRake(players, rakeType, rakeValue);

            winner.Payout = players.Sum(x => x.VariablePot);
            winner.Player!.Stack += winner.Payout;
        }
        else
        {
            ReturnExcess(players, bigBlind);

            if (!rakeOff)
                DistributeRake(players, rakeType, rakeValue);

            Distribute(players);
        }
    }

    private static void ReturnExcess(IEnumerable<IPayoutDistribion> players, decimal bigBlind)
    {
        var topBetters = players.OrderByDescending(x => x.Pot).Take(2).ToList();
        var topBetter = topBetters.First();
        if (topBetter.Pot <= bigBlind)
            return;
        var preTopPot = topBetters.Last();
        if (topBetter.Pot > preTopPot.Pot)
        {
            topBetter.ReturnedAmount = topBetter.Pot - preTopPot.Pot;
            topBetter.Player!.Stack += topBetter.ReturnedAmount;
            topBetter.Pot = topBetter.VariablePot = preTopPot.Pot;
        }
    }

    private static void Distribute(IEnumerable<IPayoutDistribion> players)
    {
        var donorPlayers = players
            .Where(x => x.VariablePot > 0)
            .ToList();

        var donorPlayersCount = donorPlayers.Count;

        var winners = new List<IPayoutDistribion>();

        foreach (var winningGr in players.Where(x => x.FixedActionType != PlayerActionType.Fold && !x.IsLeave).GroupBy(x => x.BestHand?.HandRating ?? 0).OrderBy(x => x.Key).Select(x => x.OrderByDescending(x => x.VariablePot)))
        {
            var winnersCount = default(int);
            foreach (var winner in winningGr)
            {
                if (winner.VariablePot != 0)
                {
                    ++winnersCount;
                    winners.Add(winner);
                    donorPlayers.Remove(winner);
                    --donorPlayersCount;
                }
            }

            if (!winners.Any())
                continue;

            if (donorPlayersCount == 0)
            {
                foreach (var winner in winners)
                {
                    if (winner.VariablePot > 0)
                    {
                        winner.Player!.Stack += winner.VariablePot;
                        winner.Payout += winner.VariablePot;
                        winner.VariablePot = 0;
                    }
                }
                break;
            }

            var minWinningPot = winners[winnersCount - 1].VariablePot;

            for (var i = winnersCount - 1; i >= 0; i--)
            {
                var winner = winners[i];

                if (winner.VariablePot == 0)
                {
                    --winnersCount;
                    winners.RemoveAt(i);
                    continue;
                }
                else
                {
                    minWinningPot = winner.VariablePot;
                }

                for (var j = donorPlayersCount - 1; j >= 0; --j)
                {
                    var donorPlayer = donorPlayers[j];

                    decimal donorPartPot;
                    decimal surplus;

                    if (winner.VariablePot < donorPlayer.VariablePot)
                    {
                        donorPartPot = decimal.Round(winner.VariablePot / winnersCount, 2);
                        surplus = winner.VariablePot - donorPartPot * winnersCount;
                        donorPlayer.VariablePot -= winner.VariablePot;
                    }
                    else
                    {
                        donorPartPot = decimal.Round(donorPlayer.VariablePot / winnersCount, 2);
                        surplus = donorPlayer.VariablePot - donorPartPot * winnersCount;
                        donorPlayer.VariablePot = 0;
                    }

                    foreach (var el in winners)
                    {
                        if (j == 0)
                        {
                            el.Payout += winner.VariablePot;
                            el.Player!.Stack += winner.VariablePot;
                            el.VariablePot -= winner.VariablePot;
                        }

                        var amount = donorPartPot;
                        if (surplus != 0)
                        {
                            if (surplus > 0)
                            {
                                surplus -= 0.01M;
                                amount += 0.01M;
                            }
                            else
                            {
                                surplus += 0.01M;
                                amount -= 0.01M;
                            }
                        }

                        el.Payout += amount;
                        el.Player!.Stack += amount;
                    }

                    if (donorPlayer.VariablePot == 0)
                    {
                        donorPlayers.RemoveAt(j);
                        --donorPlayersCount;

                        if (donorPlayersCount == 0)
                            break;
                    }
                }

                --winnersCount;
                winners.RemoveAt(i);
            }
        }
    }

    private static void DistributeRake(IEnumerable<IPayoutDistribion> players, RakeType rakeType, int rakeValue)
    {
        if (rakeType == default)
            return;

        if (rakeType == RakeType.WeightedContributed)
        {
            foreach (var player in players)
            {
                if (player.VariablePot > 0)
                {
                    player.Rake = decimal.Round(player.VariablePot * rakeValue / 100, 2);
                    player.VariablePot -= player.Rake;
                }
            }
        }
    }

    public static bool IsRakeOff(Round round)
    {
        //if (round.Lobby!.RakeType == default)
        //    return true;

        //if (round.Phase is RoundPhase.PreFlop or RoundPhase.InProc)
        //{
        //    var wasRaise = false;
        //    foreach (var bet in round.Bets)
        //    {
        //        if (bet.Stage == default || bet.PlayerActionType == NoLimitHoldemBetDto.Types.PlayerActionType.Fold)
        //            continue;
        //        if (wasRaise)
        //        {
        //            if (bet.PlayerActionType != NoLimitHoldemBetDto.Types.PlayerActionType.Fold)
        //                return false;
        //        }
        //        else
        //        {
        //            if (bet.PlayerActionType == NoLimitHoldemBetDto.Types.PlayerActionType.Raise
        //                || bet.PlayerActionType == NoLimitHoldemBetDto.Types.PlayerActionType.Bet
        //                || bet.PlayerActionType == NoLimitHoldemBetDto.Types.PlayerActionType.AllIn && bet.BetAmount > round.Lobby.BigBlind)
        //            {
        //                wasRaise = true;
        //            }
        //            else
        //                return false;
        //        }
        //    }
        //    return true;
        //}

        return false;
    }
}
