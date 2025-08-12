using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Poker.Domain;
using System.Collections.Concurrent;

namespace Poker.App.Infrastructure;
public class LobbyState : ILobbyState
{
    readonly IServiceScopeFactory _scopeFactory;

    public LobbyState(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    readonly Dictionary<int, LobbyStore> lobbyIdLobbyStorePairs = new();

    public async Task<Lobby> GetLobby(int LobbyId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(LobbyId, out var lobbyStore))
        {
            using var scope = _scopeFactory.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<IPokerDbContext>();

            var lobby = await ctx.Lobbies
                .FirstOrDefaultAsync(_ => _.Id == LobbyId && !_.IsDeleted);

            if (lobby != default)
            {
                lobbyStore = new LobbyStore(lobby);
                lobbyIdLobbyStorePairs.TryAdd(LobbyId, lobbyStore);
            }
        }
        return lobbyStore?.Lobby!;
    }

    public bool AddToWaitList(WaitingUser waitingUser)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(waitingUser.LobbyId, out var lobbyStore))
            return false;

        if (lobbyStore.WaitingUsers == null)
        {
            lobbyStore.WaitingUsers = new List<WaitingUser>();
        }
        else if(lobbyStore.WaitingUsers.Any(_ => _.UserId == waitingUser.UserId))
        {
            return false;
        }

        lobbyStore.WaitingUsers.Add(waitingUser);
        return true;
    }

    public bool AddViewer(int lobbyId, string userId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
            return false;
        if (lobbyStore.Viewers.Contains(userId))
        {
            return false;
        }
        lobbyStore.Viewers.Add(userId);
        return true;
    }

    public bool ContainsViewer(int lobbyId, string userId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
            return false;
        return lobbyStore.Viewers.Contains(userId);
    }

    public void CreateNewRound(Round round)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(round.LobbyId, out var lobbyStore))
            return;

        lobbyStore.CurrentRound = round;
    }

    public Round? GetCurrentRound(int LobbyId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(LobbyId, out var lobbyStore))
        {
            return default;
        }
        return lobbyStore.CurrentRound;
    }


    public List<Player> GetPlayers(int LobbyId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(LobbyId, out var lobbyStore))
        {
            return new List<Player>();
        }
        else
        {
            return lobbyStore.Players;
        }
    }

    public WaitingUser? GetWaitingUser(int lobbyId, string userId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
        {
            return default;
        }
        else
        {
            return lobbyStore.WaitingUsers?.FirstOrDefault(_ => _.UserId == userId);
        }
    }

    public List<WaitingUser>? GetWaitingUsers(int lobbyId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
        {
            return default;
        }
        else
        {
            return lobbyStore.WaitingUsers;
        }
    }

    public void RemoveFromWaitList(WaitingUser waitingUser)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(waitingUser.LobbyId, out var lobbyStore))
        {
            return;
        }

        lobbyStore.WaitingUsers?.Remove(waitingUser);
    }


    public WaitingUser? GetFirstOrDefaultWaitingUser(int lobbyId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
        {
            return default;
        }
        else
        {
            return lobbyStore.WaitingUsers
                ?.OrderBy(_ => _.StartDateTime)
                .FirstOrDefault();
        }
    }

    public void RemoveRound(int lobbyId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
        {
            return;
        }
        lobbyStore.CurrentRound = default;
        lobbyStore.PreBetPairs.Clear();
    }

    public bool RemoveViewer(int lobbyId, string userId)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
        {
            return false;
        }

        return lobbyStore.Viewers.Remove(userId);
    }

    public void AddPreBet(PreBet preBet)
    {
        if (!lobbyIdLobbyStorePairs.TryGetValue(preBet.LobbyId, out var lobbyStore))
            return;

        lobbyStore.PreBetPairs.AddOrUpdate(preBet.UserId, key => preBet, (key, oldValue) => preBet);
    }


    public PreBet? GetPreBet(int lobbyId, string userId)
    {
        if (lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
        {
            if (lobbyStore.PreBetPairs.TryGetValue(userId, out var prebet))
            {
                return prebet;
            }
        }

        return default;
    }

    public ICollection<PreBet>? GetAllPrebets(int lobbyId)
    {
        if (lobbyIdLobbyStorePairs.TryGetValue(lobbyId, out var lobbyStore))
        {
            return lobbyStore.PreBetPairs.Values;
        }

        return default;
    }


    public class LobbyStore
    {
        public LobbyStore(Lobby lobby)
        {
            Lobby = lobby;
            Players = new List<Player>(lobby.MaxPlayersCount);
            Viewers = new HashSet<string>();
            PreBetPairs = new ConcurrentDictionary<string, PreBet>(lobby.MaxPlayersCount, lobby.MaxPlayersCount + 3);
        }
        public Lobby Lobby { get; }

        public Round? CurrentRound { get; set; }

        public List<Player> Players { get; }

        public List<WaitingUser>? WaitingUsers { get; set; }

        public HashSet<string> Viewers { get; }

        public ConcurrentDictionary<string, PreBet> PreBetPairs { get; set; }
    }
}
