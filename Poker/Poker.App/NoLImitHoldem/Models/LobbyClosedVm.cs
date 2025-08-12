namespace Poker.App.NoLImitHoldem.Models;

public class LobbyClosedVm
{
    public int Id { get; init; }

    public int? AfterNRound { get; init; }

    public int? AfterMinutes { get; init; }

    public bool IsClosedNow { get; init; }
}
