namespace Poker.App.WaitList.Models;

public class JoinedToWaitListVm
{
    public int LobbyId { get; set; }

    public string? UserId { get; set; }

    public static JoinedToWaitListVm Map(int lobbyId, string userId)
    {
        return new JoinedToWaitListVm
        {
            UserId = userId,
            LobbyId = lobbyId,
        };
    }
}
