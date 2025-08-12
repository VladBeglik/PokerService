using Audit.ApiMetadataProvider;
using Audit.ConfigurationApi;
using Audit.Const;
using Audit.WebApi;
using IdentityModel;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Security.Claims;

namespace Poker.API.Infrastructure;

public static class AuditExtensions
{
    public static IServiceCollection AddCustomAudit(this IServiceCollection services, IConfiguration configuration, Assembly appAssembly)
    {
        Audit.Core.Configuration.Setup()
            .AuditDisabled(configuration.GetValue<bool>("AuditDisabled"))
            .UseCustomPostgreSql(config => config
                .Assembly(appAssembly)
                .ConnectionString(configuration.GetConnectionString("Audit"))
        );
        return services;
    }
    public static void AuditFilter(this MvcOptions o)
    {
        o.AddAuditFilter(config => config
           .LogRequestIf(e => e.Path.Value?.ToLower().Contains("getrows") == false &&
                e.Path.Value.ToLower().Contains("negotiate") == false &&
                e.Path.Value.ToLower().Contains("reports/from-template") == false &&
                e.Method.ToLower().Contains("get") == false)
           .WithEventType("{verb}.{controller}.{action}"));
    }

    public static IApplicationBuilder UseCustomAudit(this IApplicationBuilder app)
    {
        Audit.Core.Configuration.AddOnSavingAction(e =>
        {
            if (e.Event.EventType == "R")
                return;
            using var scope = app.ApplicationServices.CreateScope();
            var httpContextAccessor = scope.ServiceProvider.GetService<IHttpContextAccessor>();

            if (httpContextAccessor == null)
                return;

            var provider = scope.ServiceProvider.GetService<IApiMethodMetadataProvider>();
            if (provider == null)
                return;

            var url = httpContextAccessor?.HttpContext?.Request?.Path;
            var ipAddress = httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress;
            var deviceInfo = httpContextAccessor?.HttpContext?.Request?.Headers["User-Agent"];
            var login = httpContextAccessor?.HttpContext?.User;

            if (login != null)
            {
                var name = login.FindFirstValue(JwtClaimTypes.PreferredUserName);
                e.SetCustomField(PostgreSqlConsts.IdentityUser, name);
            }
            if (url != null)
                e.SetCustomField(PostgreSqlConsts.EventType, url);
            if (ipAddress != null)
                e.SetCustomField(PostgreSqlConsts.IpAddress, ipAddress);

            var apiAction = e.GetWebApiAuditAction();

            if (apiAction == null || apiAction.ControllerName == null || apiAction.HttpMethod == null || apiAction.ActionName == null) return;

            var apiMethodMetadata = provider.GetByRouteData(apiAction.ControllerName, apiAction.HttpMethod, apiAction.ActionName);

            if (apiMethodMetadata is null) return;

            e.Comment(apiMethodMetadata.ControllerXmlDocSummary + " " + apiMethodMetadata.ActionXmlDocSummary + " " + apiMethodMetadata.EntityMetadata?.LocalizedName);
            e.SetCustomField(PostgreSqlConsts.ControllerNameRus, apiMethodMetadata.ControllerXmlDocSummary);
            e.SetCustomField(PostgreSqlConsts.ActionNameRus, apiMethodMetadata.ActionXmlDocSummary);
            e.SetCustomField(PostgreSqlConsts.HttpMethod, apiAction.HttpMethod);
            e.SetCustomField(PostgreSqlConsts.DeviceInfo, deviceInfo);
            e.SetCustomField("EntityLocalizedName", apiMethodMetadata.EntityMetadata?.LocalizedName);
            e.SetCustomField("EntityMemberLocalizedName", apiMethodMetadata.EntityMetadata?.Members);
        });

        app.UseAuditMiddleware(config =>
             config.FilterByRequest(e => e.Path.Value?.ToLower().Contains("getrows") == false &&
                e.Path.Value.ToLower().Contains("negotiate") == false &&
                e.Path.Value.ToLower().Contains("reports/from-template") == false &&
                e.Method.ToLower().Contains("get") == false)
             .IncludeResponseBody(true)
             .IncludeRequestBody(true)
             .IncludeHeaders(true)
             .IncludeResponseHeaders(true)
         );

        return app;
    }
}
