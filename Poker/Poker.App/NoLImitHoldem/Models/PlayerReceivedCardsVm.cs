namespace Poker.App.NoLImitHoldem.Models;

public class PlayerReceivedCardsVm
{
    public string UserId { get; init; } = null!;

    public int SeatNumber { get; init; }

    public decimal Stack { get; init; }
    public int ActionTime { get; init; }

    public byte FirstCard { get; init; }

    public byte SecondCard { get; init; }
}
