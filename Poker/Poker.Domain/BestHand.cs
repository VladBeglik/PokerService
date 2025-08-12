using Poker.Domain.Enums;

namespace Poker.Domain;

public class BestHand
{
    public int HandRating { get; init; }
    public HandRankType HandRank { get; init; }
}
