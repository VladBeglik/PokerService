namespace Poker.Domain;

public class Blind
{
    public int LobbyId { get; set; }

    public int SeatNumber { get; set; }

    public BlindType BlindType { get; set; }

    public Straddle Straddle { get; set; }

    public RoundPlayer? RoundPlayer { get; set; }
}
