using Poker.Domain;

namespace Poker.App.Infrastructure;

public interface ILobbyState
{
    void AddPreBet(PreBet preBet);
    PreBet? GetPreBet(int lobbyId, string userId);
    Task<Lobby> GetLobby(int LobbyId);
    Round? GetCurrentRound(int LobbyId);

    void CreateNewRound(Round round);

    void RemoveRound(int LobbyId);

    List<Player> GetPlayers(int LobbyId);

    bool ContainsViewer(int LobbyId, string userId);

    bool RemoveViewer(int LobbyId, string userId);

    bool AddViewer(int LobbyId, string userId);

    bool AddToWaitList(WaitingUser waitingUser);

    void RemoveFromWaitList(WaitingUser waitingUser);

    WaitingUser GetWaitingUser(int lobbyId, string userId);

    List<WaitingUser>? GetWaitingUsers(int lobbyId);

    WaitingUser? GetFirstOrDefaultWaitingUser(int lobbyId);

    ICollection<PreBet>? GetAllPrebets(int lobbyId);
}
