using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Ocsp;
using Poker.App.Infrastructure;
using System.Collections.Concurrent;

namespace Poker.App.Lobbies.Infrastructure;

public class LobbyNotificationsWorker : IDisposable
{
    readonly BlockingCollection<IRequest> _queue;
    readonly IServiceScopeFactory _scope;
    readonly ILogger<LobbyNotificationsWorker> _logger;
    CancellationTokenSource? _cts;

    public LobbyNotificationsWorker(IServiceScopeFactory scopeFactory, BlockingCollection<IRequest> queue)
    {
        _queue = queue;
        _scope = scopeFactory;

        using var services = _scope.CreateScope();
        _logger = services.ServiceProvider.GetRequiredService<ILogger<LobbyNotificationsWorker>>();
    }

    public void Start(CancellationToken stoppingToken)
    {
        if (_cts != null)
            return;

        _cts ??= CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);

        Task.Run(async () =>
        {
            await ExecuteAsync(_cts.Token);
        }, _cts.Token);
    }

    public void AddToQueue(IRequest request)
    {
        _queue.Add(request);
    }

    private async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();
        while (!stoppingToken.IsCancellationRequested)
        {
            var request = _queue.Take(stoppingToken);
            await MediatorSend(request, stoppingToken);
        }
    }

    private async Task MediatorSend(IRequest request, CancellationToken cancellationToken)
    {
        using var services = _scope.CreateScope();
        var mediator = services.ServiceProvider.GetRequiredService<IMediator>();

        try
        {
            await mediator.Send(request, cancellationToken);
        }
        catch(LobbyException lobbyEx)
        {
            var clientHub = services.ServiceProvider.GetRequiredService<IClientHub>();

            await clientHub.Exception(lobbyEx.LobbyId, lobbyEx.UserId, lobbyEx.Message);

            _logger.LogError(lobbyEx, "err when handle request {request} {lobbyId} {userId}", request, lobbyEx.LobbyId, lobbyEx.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "err when handle request {request}", request);
        }

    }

    public void Dispose()
    {
        _cts?.Dispose();
        _queue?.Dispose();
    }
}

