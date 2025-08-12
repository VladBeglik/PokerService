using NodaTime;

namespace Poker.API.Infrastructure;

public static class NodatimeExtensions
{
    public static IServiceCollection AddCustomClock(this IServiceCollection services)
    {
        services.AddSingleton<IClock>(sp => SystemClock.Instance);

        return services;
    }
}
