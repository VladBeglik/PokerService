using NodaTime;

namespace Poker.Domain;

public interface IUpdatedAtEntity
{
    /// <summary>
    /// Дата и время последнего обновления
    /// </summary>
    public LocalDateTime UpdatedAt { get; set; }
}
