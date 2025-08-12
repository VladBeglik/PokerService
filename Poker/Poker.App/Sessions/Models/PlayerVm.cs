using Poker.Domain;

namespace Poker.App.Sessions.Models;
public class PlayerVm
{
    public int LobbyId { get; set; }

    public int SeatNumber { get; set; }

    public string UserId { get; set; } = null!;

    public decimal Stack { get; set; }

    public string SessionId { get; set; } = null!;

    //public bool? Straddle { get; set; }

    public LocalDateTime SeatingTime { get; set; }

    public bool IsReservation { get; set; }

    public static PlayerVm Map(Player player)
    {
        return new PlayerVm
        {
            LobbyId = player.LobbyId,
            SeatNumber = player.SeatNumber,
            UserId = player.UserId,
            SessionId = player.SessionId,
            SeatingTime = player.SeatingTime,
            IsReservation = player.IsReservation,
            Stack = player.Stack,
        };
    }
}
