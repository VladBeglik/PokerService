using IdentityModel;
using Microsoft.EntityFrameworkCore;
using Poker.App.Infrastructure;
using Poker.Domain.Enitities;
using System.Security.Claims;

namespace Poker.API.Infrastructure;

public class CurrentUserService : ICurrentUserService
{
    #region Fields
    readonly IHttpContextAccessor _httpContextAccessor;
    readonly IPokerDbContext _ctx;
    #endregion

    #region Ctor
    public CurrentUserService(IHttpContextAccessor httpContextAccessor, IPokerDbContext ctx)
    {
        _httpContextAccessor = httpContextAccessor;
        _ctx = ctx;
        var user = httpContextAccessor?.HttpContext?.User;
        if (user != default && (user.Identity?.IsAuthenticated ?? false))
        {
            IsAuthenticated = true;
            UserName = user.FindFirstValue(JwtClaimTypes.PreferredUserName)!;
            UserId = user.FindFirstValue(JwtClaimTypes.Subject)!;
            Locale = user.FindFirst(JwtClaimTypes.Locale)?.Value;
            UserCode = user.FindFirstValue("code")!.PadLeft(8, '0');
            IsGuest = bool.Parse(user.FindFirstValue("is_guest")!);
        }

    }
    #endregion

    #region Props
    public string? UserId { get; }
    public string? UserName { get; }
    public bool IsAuthenticated { get; }
    public string? RemoteIpAddress => GetUserIP();

    private string? GetUserIP()
    {
        var ip = _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

        if (!string.IsNullOrWhiteSpace(ip)) ip = ip.Split(',')[0];

        if (string.IsNullOrWhiteSpace(ip)) ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

        if (string.IsNullOrWhiteSpace(ip)) ip = _httpContextAccessor.HttpContext.Request.Headers["REMOTE_ADDR"].FirstOrDefault();

        return ip;
    }

    public string? Locale { get; }
    public string? UserCode { get; }
    public bool IsGuest { get; }
    #endregion

    public async Task Authorization(int permissionId)
    {
        if (!await _ctx.ActivePermissions.AnyAsync(_ => _.PermissionId == permissionId
            && _.UserId == UserId && _.AssociationId == default))
            throw new CustomException(ExMsg.Player.AccessDenied(Locale));
    }

    public async Task Authorization(int permissionId, RoleScope roleScope)
    {
        if (!await _ctx.ActivePermissions.AnyAsync(_ => _.PermissionId == permissionId
                                                        && _.UserId == UserId
                                                        && (_.RoleScope == RoleScope.Global || _.RoleScope == roleScope)))
            throw new CustomException(ExMsg.Player.AccessDenied(Locale));
    }

    public async Task Authorization(int permissionId, int associationId)
    {
        if (!await _ctx.ActivePermissions.AnyAsync(_ => _.PermissionId == permissionId
            && _.UserId == UserId
            && ((_.AssociationId == associationId && _.RoleScope == RoleScope.Association)
                || _.RoleScope == RoleScope.Global)))
            throw new CustomException(ExMsg.Player.AccessDenied(Locale));
    }
}
