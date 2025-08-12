namespace Poker.Domain;
public class RoundPlayer : IPayoutDistribion
{

    public string UserId { get; set; } = null!;
    public int SeatNumber { get; set; }

    public Player? Player { get; set; }

    public byte[]? Cards { get; set; }

    /// <summary>
    /// Фиксированная ставка игрока
    /// </summary>
    /// <remarks>Данную ставку игрок уже не может забрать назад, но она еще не числится в банке</remarks>
    public decimal FixedBet { get; set; }

    public StraddleMove StraddleMove { get; set; }

    public bool IsLeave { get; set; }

    public PlayerActionType FixedActionType { get; set; }

    public int MoveTimePerMs { get; set; }

    public BestHand? BestHand { get; set; }
    public decimal Payout { get; set; }
    public decimal Pot { get; set; }
    public decimal VariablePot { get; set; }
    public decimal ReturnedAmount { get; set; }
    public decimal Rake { get; set; }
    public bool HasPayBB { get; set; }
}

public enum StraddleMove
{
    None,
    Declared,
    Accepted,
    DeclaredInTheNextRound,
    AcceptedInTheNextRound,
}
