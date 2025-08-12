using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Poker.App.Infrastructure;
using System.Collections.Concurrent;

namespace Poker.App.Lobbies.Infrastructure;
public class LobbyQueue : ILobbyQueue, IDisposable
{
    readonly ConcurrentDictionary<int, LobbyNotificationsWorker> _lobbyIdRequestsPairs = new();
    readonly IServiceScopeFactory _scope;
    readonly CancellationTokenSource _cts = new();

    public LobbyQueue(IServiceScopeFactory scopeFactory)
    {
        _scope = scopeFactory;
    }

    public async void Add<T>(int lobbyId, T request) where T : IRequest
    {
        if (_lobbyIdRequestsPairs.TryGetValue(lobbyId, out var worker))
        {
            worker.AddToQueue(request);
        }
        else
        {
            worker = await AddWorker(lobbyId);

            if(worker != null)
            {
                worker.AddToQueue(request);
            }
        }
    }

    public void Add<T>(int lobbyId, T request, int delay) where T : IRequest
    {
        Task.Run(async () =>
        {
            await Task.Delay(delay);

            if (_lobbyIdRequestsPairs.TryGetValue(lobbyId, out var worker))
            {
                worker.AddToQueue(request);
            }
            else
            {
                worker = await AddWorker(lobbyId);

                if (worker != null)
                {
                    worker.AddToQueue(request);
                }
            }
        });
    }



    public async Task<LobbyNotificationsWorker?> AddWorker(int lobbyId)
    {
        using var scope = _scope.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<IPokerDbContext>();

        if (!await ctx.Lobbies.AnyAsync(_ => _.Id == lobbyId && !_.IsDeleted))
            return default;

        var newRequests = new BlockingCollection<IRequest>();
        var worker = new LobbyNotificationsWorker(_scope, newRequests);

        if (_lobbyIdRequestsPairs.TryAdd(lobbyId, worker))
        {
            worker.Start(_cts.Token);
            return worker;
        }
        return default;
    }

    public void RemoveWorker(int lobbyId)
    {
        if (_lobbyIdRequestsPairs.TryRemove(lobbyId, out var worker))
        {
            worker.Dispose();
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _lobbyIdRequestsPairs.Clear();
    }
}
