namespace Poker.Domain;

public interface IPayoutDistribion
{
    string UserId { get; }
    decimal Payout { get; set; }
    bool IsLeave { get; }
    /// <summary>
    /// Фишки, поставленные игроками в качестве ставок, за которые идёт борьба в раздаче.
    /// </summary>
    decimal Pot { get; set; }
    decimal VariablePot { get; set; }
    decimal FixedBet { get; set; }
    PlayerActionType FixedActionType { get; set; }
    BestHand? BestHand { get; set; }
    decimal ReturnedAmount { get; set; }
    decimal Rake { get; set; }

    public Player? Player { get; set; }
}
