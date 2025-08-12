using IdentityModel;
using Microsoft.AspNetCore.SignalR;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;
using Poker.API.Hubs;
using Poker.API.Infrastructure.Filters;
using System.Security.Claims;
using System.Text.Json;

namespace Poker.API.Infrastructure;

public static class SignalrRExtensions
{
    public static IServiceCollection AddCustomSignalR(this IServiceCollection services)
    {
        services
            .AddSignalR()
            .AddJsonProtocol(o =>
            {
                o.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                o.PayloadSerializerOptions.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
            })
            .AddHubOptions<Hubs.PokerHub>(o =>
            {
                o.AddFilter<HubExceptionFilter>();
                o.EnableDetailedErrors = true;
            });

        services.AddSingleton<IUserIdProvider, NameUserIdProvider>();
        return services;
    }

    #region NameUserIdProvider
    public class NameUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            return connection.User?.FindFirstValue(JwtClaimTypes.Subject);
        }
    }
    #endregion
}
