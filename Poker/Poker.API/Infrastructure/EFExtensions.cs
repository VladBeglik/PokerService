using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using NodaTime;
using Poker.App.Infrastructure;
using Poker.App.Sessions.Commands;
using Poker.Persistence;

namespace Poker.API.Infrastructure;

public static class EFExtensions
{
    public static IServiceCollection AddProjectDbContexts(this IServiceCollection services, IConfiguration configuration)
    {
        var migrationsAssembly = typeof(PokerDbContext).Assembly;

        var connectionString = configuration.GetConnectionString("Npgsql");

        services.AddDbContext<PokerDbContext>(options =>
        {
            options.UseNpgsql(connectionString, o =>
            {
                o.MigrationsAssembly(migrationsAssembly.GetName().Name);
                //o.EnableRetryOnFailure(15);
                o.UseNodaTime();
            }).UseSnakeCaseNamingConvention();

            if (!LogSqlToConsole) return;

            //options.EnableSensitiveDataLogging();
            //options.UseLoggerFactory(GetConsoleLoggerFactory());
        });

        services.AddScoped<IPokerDbContext>(sp => sp.GetRequiredService<PokerDbContext>());



        return services;
    }

    public static void DatabaseMigrate(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PokerDbContext>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();

        context.Database.Migrate();
    }

    #region private methods
    private static ILoggerFactory GetConsoleLoggerFactory()
    {
        return LoggerFactory.Create(builder =>
        {
            builder.AddConsole()
                .AddFilter(level => level >= LogLevel.Warning);
        });
    }
    private static bool LogSqlToConsole = false;

    #endregion
}
