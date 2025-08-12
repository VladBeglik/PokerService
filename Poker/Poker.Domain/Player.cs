using NodaTime;

namespace Poker.Domain;
public class Player
{
    public int LobbyId { get; set; }

    public int SeatNumber { get; set; }

    public string UserId { get; set; } = null!;

    public decimal Stack { get; set; }

    public string SessionId { get; set; } = null!;

    public LocalDateTime SeatingTime { get; set; }

    /// <summary>
    /// за игроком выделено место, но он еще не ввел средства для игры за столом
    /// </summary>
    public bool IsReservation { get; set; }

    public bool HasPayBB { get; set; }
}
