namespace Poker.App.WaitList.Models;

public class LeftFromWaitList
{
    public int LobbyId { get; set; }

    public string? UserId { get; set; }

    public static LeftFromWaitList Map(int lobbyId, string userId)
    {
        return new LeftFromWaitList
        {
            UserId = userId,
            LobbyId = lobbyId,
        };
    }
}
