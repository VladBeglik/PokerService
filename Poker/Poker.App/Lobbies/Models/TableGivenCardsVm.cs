namespace Poker.App.Lobbies.Models;
public class TableGivenCardsVm
{
    public int LobbyId { get; set; }

    public byte[] Cards { get; set; } = null!;


    public static TableGivenCardsVm Map(int lobbyId, byte[] cards)
    {
        return new TableGivenCardsVm
        {
            LobbyId = lobbyId,
            Cards = cards
        };
    }
}
