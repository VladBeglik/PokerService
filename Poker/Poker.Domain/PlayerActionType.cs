namespace Poker.Domain;

/// <summary>
/// Тип события
/// </summary>
/// <remarks>Произойдет нарушение логики при добавлении новых значений enum</remarks>
public enum PlayerActionType
{
    None = 0,
    WillBeFoldOrCheck = 1,
    WillBeCheck = 2,
    WillBeCall = 3,
    WillBeCallAnyway = 4,
    Fold = 5,
    Check = 6,
    Call = 7,
    Bet = 8,
    Raise = 9,
    AllIn = 10,
    SmallBlind = 11,
    BigBlind = 12,
    WillBeFold = 13,
    /// <summary>
    /// Биг блайд вне очереди (если игрок не захотел ждать)
    /// </summary>
    UnqueueBigBlind = 14,
    Straddle = 15,
    MissisipiStradle = 16
}
