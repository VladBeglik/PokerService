using Poker.Domain;

namespace Poker.App.Lobbies.Models;

public class PlayerGivenCardsVm
{
    public int LobbyId { get; init; }
    public string UserId { get; init; } = null!;
    public byte[] Cards { get; set; } = null!;

    public static PlayerGivenCardsVm Map(int lobbyId, RoundPlayer roundPlayer)
    {
        return new PlayerGivenCardsVm
        {
            UserId = roundPlayer.UserId,
            LobbyId = lobbyId,
            Cards = roundPlayer.Cards!,
        };
    }
}
