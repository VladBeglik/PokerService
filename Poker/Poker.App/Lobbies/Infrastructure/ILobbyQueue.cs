namespace Poker.App.Lobbies.Infrastructure;

public interface ILobbyQueue
{
    void Add<T>(int lobbyId, T request) where T : IRequest;
    void Add<T>(int lobbyId, T request, int delayPerMs) where T : IRequest;
}



