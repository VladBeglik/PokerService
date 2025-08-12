namespace Poker.App.Infrastructure;
public class LobbyException : Exception
{
    public int LobbyId { get; }

    public string UserId { get; }

    public LobbyException(int lobbyId, string userId, string message)
        : base(message)
    {
        LobbyId = lobbyId;
        UserId = userId;
    }
}
