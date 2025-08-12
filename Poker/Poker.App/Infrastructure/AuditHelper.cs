using Audit.Const;
using Audit.Core;

namespace Poker.App.Infrastructure;

internal static class AuditHelper
{
    public static void CreateAuditWithCommand(object? targetObject, string? login, string? remoteIpAddress, string? url, string? description, string? deviceInfo, string? exception = default)
    {
        var e = AuditScope.Create(new AuditScopeOptions()
        {
            EventType = "R",
            TargetGetter = () => targetObject,
            ExtraFields = new { MyProperty = "value" }
        });

        e.SetCustomField(PostgreSqlConsts.IdentityUser, login);
        e.SetCustomField(PostgreSqlConsts.IpAddress, remoteIpAddress);
        e.SetCustomField(PostgreSqlConsts.EventType, url);
        e.SetCustomField(PostgreSqlConsts.DeviceInfo, deviceInfo);

        e.Comment("Сигнал R: " + description);
        e.SetCustomField(PostgreSqlConsts.ActionNameRus, "Сигнал R: " + description);
        e.SetCustomField(PostgreSqlConsts.HttpMethod, "WebSocket");
        if (exception != default)
            e.SetCustomField(PostgreSqlConsts.Exception, exception);
        e.Save();
    }
}
