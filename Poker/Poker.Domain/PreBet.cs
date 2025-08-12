namespace Poker.Domain;
public class PreBet
{
    public int MoveId { get; set; }
    public int LobbyId { get; set; }
    public string UserId { get; set; } = null!;
    public PlayerActionType ActionType { get; set; }

    public decimal? FixedBet { get; set; }
}
