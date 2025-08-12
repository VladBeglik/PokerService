using NodaTime;

namespace Poker.Domain;
public class WaitingUser
{
    public int Id { get; set; }

    public int LobbyId { get; set; }

    public string UserId { get; set; } = null!;

    public LocalDateTime StartDateTime { get; set; }
}
