using NodaTime;

namespace Poker.Domain;

/// <summary>
/// Сессия
/// </summary>
public class Session : IUpdatedAtEntity
{
    /// <summary>
    /// Идентификатор брони
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// Идентификатор юзера
    /// </summary>
    public string UserId { get; set; } = null!;

    public decimal BalanceReservedAmount { get; set; }
    public decimal BalanceSurplusAmount { get; set; }
    public bool IsDeleted { get; set; }
    /// <summary>
    /// Идентификтор лобби
    /// </summary>
    public int LobbyId { get; set; }

    public Lobby? Lobby { get; set; }

    /// <summary>
    /// Место за столом
    /// </summary>
    public int? SeatNumber { get; set; }

    public LocalDateTime StartDateTime { get; set; }


    public LocalDateTime? EndDateTime { get; set; }
    public LocalDateTime UpdatedAt { get; set; }
    public decimal Difference { get; set; }
}
