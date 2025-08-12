using Poker.Domain;

namespace Poker.App.Lobbies.Models;

public class BetMadeVm
{
    public int LobbyId { get; set; }
    public PlayerActionType FixedActionType { get; set; }

    public string UserId { get; set; } = null!;

    public int SeatNumber { get; set; }

    public decimal FixedBet { get; set; }

    public decimal Stack { get; set; }

    public static BetMadeVm Map(RoundPlayer roundPlayer)
    {
        return new BetMadeVm
        {
            LobbyId = roundPlayer.Player!.LobbyId,
            FixedActionType = roundPlayer.FixedActionType,
            UserId = roundPlayer.UserId,
            SeatNumber = roundPlayer.SeatNumber,
            FixedBet = roundPlayer.FixedBet,
            Stack = roundPlayer.Player.Stack
        };
    }
}
