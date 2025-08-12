using Poker.Domain.Enitities;

namespace Poker.App.Infrastructure;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserCode { get; }
    string? UserName { get; }
    bool IsGuest { get; }
    string? Locale { get; }
    bool IsAuthenticated { get; }
    string? RemoteIpAddress { get; }
    Task Authorization(int permissionId);
    Task Authorization(int permissionId, RoleScope roleScope);
    Task Authorization(int permissionId, int associationId);
}
