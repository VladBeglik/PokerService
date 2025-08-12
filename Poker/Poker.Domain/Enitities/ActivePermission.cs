namespace Poker.Domain.Enitities;

/// <summary>
/// Разрешение
/// </summary>
public class ActivePermission
{
    public int Id { get; set; }
    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Идентификатор объединения
    /// </summary>
    public int? AssociationId { get; set; }

    /// <summary>
    /// Область действия роли
    /// </summary>
    public RoleScope RoleScope { get; set; }

    /// <summary>
    /// Список пермишенов
    /// </summary>
    public int PermissionId { get; set; }
}

/// <summary>
/// Область действия роли
/// </summary>
public enum RoleScope
{
    /// <summary>
    /// Не установлено
    /// </summary>
    None = 0,
    /// <summary>
    /// Глобальное действие
    /// </summary>
    Global = 1,
    /// <summary>
    /// Внутри объединения
    /// </summary>
    Association = 2,
    /// <summary>
    /// Внутри публичных игр
    /// </summary>
    PublicGames = 3,
    /// <summary>
    /// Внутри платформы
    /// </summary>
    Platform = 4
}
