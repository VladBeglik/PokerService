namespace Poker.API.Infrastructure;

public static class CorsExtensions
{
    public static IServiceCollection AddCustomCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicy.SIGNALR, policy =>
                 policy
                    .SetIsOriginAllowed(_ => true)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials())
                    ;

            options.AddPolicy(CorsPolicy.SWAGGER, policy =>
                 policy
                    .WithOrigins(
                        "http://localhost:5000",
                        "https://localhost:5001"
                     )
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());

            options.AddPolicy(CorsPolicy.DEFAULT, policy =>
                 policy
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
        });

        return services;
    }
}

public static class CorsPolicy
{
    public const string SIGNALR = "signalRCors";
    public const string SWAGGER = "swaggerCors";
    public const string DEFAULT = "defaultCors";
}
