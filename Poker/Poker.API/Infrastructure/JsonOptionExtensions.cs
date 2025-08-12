using NodaTime;
using NodaTime.Serialization.SystemTextJson;

namespace Poker.API.Infrastructure;

public static class JsonOptionExtensions
{
    /// <summary>
    /// Adds customized JSON serializer settings.
    /// </summary>
    public static IMvcBuilder AddCustomJsonOptions(
        this IMvcBuilder builder,
        IWebHostEnvironment hostingEnvironment) =>
        builder.AddJsonOptions(
            options =>
            {
                if (hostingEnvironment.IsDevelopment())
                {
                    options.JsonSerializerOptions.WriteIndented = hostingEnvironment.IsDevelopment();
                }

                options.JsonSerializerOptions.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
            });
}
