using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using Poker.App.Sessions.Commands;
using Poker.Persistence;

namespace Poker.API.Infrastructure;

public static class AppLifeTimeExtensions
{
    public static async void OnApplicationStopped(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var kafkaProducer = scope.ServiceProvider.GetRequiredService<IKafkaProducer>();
        var ctx = scope.ServiceProvider.GetRequiredService<PokerDbContext>();
        var clock = host.Services.GetRequiredService<IClock>();

        var activeLobbyIds = await ctx.Sessions
            .Where(_ => !_.IsDeleted)
            .Select(_ => _.LobbyId)
            .Distinct()
            .ToListAsync();

        foreach (var activeLobbyId in activeLobbyIds)
        {
            await kafkaProducer.LobbyPlayersCountChange(new LobbyPlayersCountChangeDto { LobbyId = activeLobbyId, Count = 0 });
        }
    }

    public static async void CloseOldActiveSessions(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<PokerDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var oldSessions = await ctx.Sessions
            .Where(_ => !_.IsDeleted)
            .Select(_ => new { _.UserId, _.LobbyId })
            .ToListAsync();

        foreach (var oldSession in oldSessions)
        {
            await mediator.Send(new CloseSessionCommand { LobbyId = oldSession.LobbyId, UserId = oldSession.UserId });
        }

    }
}
