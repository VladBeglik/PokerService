using Microsoft.EntityFrameworkCore;
using Poker.App.Infrastructure;
using Poker.App.Users.Models;
using Poker.Domain.Enitities;
using System.Collections;

namespace Poker.App.Users.Notifications;

public class UserPermissionsUpdatedNotificationHandler : INotificationHandler<UserPermissionsUpdatedDto>
{
    #region Fields
    readonly IPokerDbContext _ctx;
    #endregion

    #region Ctor
    public UserPermissionsUpdatedNotificationHandler(IPokerDbContext ctx)
    {
        _ctx = ctx;
    }
    #endregion

    public async Task Handle(UserPermissionsUpdatedDto n, CancellationToken ct)
    {
        var oldEnabledPerms = await _ctx.ActivePermissions
            .Where(_ => _.UserId == n.UserId)
            .ToListAsync();

        var fullJoinQuery = ToPerms(n.PermissionsZipStr, n.UserId)
            .FullOuterJoin(oldEnabledPerms, _ => (_.AssociationId, _.RoleScope, _.PermissionId), _ => (_.AssociationId, _.RoleScope, _.PermissionId), (updatedPerm, oldPerm) => (updatedPerm, oldPerm));

        foreach (var (newPerm, oldPerm) in fullJoinQuery)
            if (newPerm == null)
                _ctx.ActivePermissions.Remove(oldPerm);
            else if (oldPerm == null)
                _ctx.ActivePermissions.Add(newPerm);
        await _ctx.SaveChangesAsync();
    }

    public static IEnumerable<ActivePermission> ToPerms(string permissionsZipStr, string userId)
    {
        if (permissionsZipStr == string.Empty)
            yield break;

        foreach (var el in permissionsZipStr.Split('|').Select(_ => _.Split('_')))
        {
            var associationId = el[0] != string.Empty ? int.Parse(el[0]) : default(int?);
            var roleScope = (RoleScope)int.Parse(el[1]);
            var zipPerms = el[2];

            if (zipPerms == string.Empty)
                continue;

            var perms = new BitArray(Convert.FromBase64String(zipPerms));

            for (var i = 1; i < perms.Length; i++)
            {
                var isActive = perms[i];
                if (isActive)
                    yield return new ActivePermission
                    {
                        AssociationId = associationId,
                        RoleScope = roleScope,
                        PermissionId = i,
                        UserId = userId
                    };
            }
        }
    }
}
