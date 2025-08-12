using Poker.App.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.Domain;

namespace Poker.App.Lobbies.Infrastructure;

public static class RoundExtentions
{
    /// <summary>
    /// Выдать карты на стол (в открытую)
    /// </summary>
    public static async Task GiveCardsOnTable(IClientHub clientHub ,Round round)
    {
        var count = round.Phase switch
        {
            RoundPhase.Flop => 3,
            RoundPhase.Turn => 1,
            RoundPhase.River => 1,
            _ => 0
        };
        if(count == 0)
            return;

        var cards = RangesGenerator.Generate(count, 52, round.UsedCards!);

        round.UsedCards!.AddRange(cards);
        round.TableCards.AddRange(cards);

        await clientHub.CardsGivenOnTable(TableGivenCardsVm.Map(round.LobbyId, cards));
    }

    public static void CleanOldRoundForBettingState(Round round)
    {
        round.MaxFixedBet = default;
        round.PreMaxFixedBet = default;
        round.CurrMoverUserId = default;

        foreach(var player in round.RoundPlayers)
        {
            round.Bank += player.FixedBet;
            player.Pot += player.FixedBet;
            player.FixedBet = 0;

            if(player.FixedActionType != PlayerActionType.AllIn && player.FixedActionType != PlayerActionType.Fold)
            {
                player.FixedActionType = default;
            }
        }
    }
}
