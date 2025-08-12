using Poker.Domain;

namespace Poker.App.Lobbies.Models;

public class ChangePrevStraddlesVm
{
    public int LobbyId { get; set; }

    public List<PrevStraddles> PrevStraddles { get; set; }

    public static ChangePrevStraddlesVm Map(List<Blind> blinds)
    {
        var changePrevStraddles = new ChangePrevStraddlesVm();
        changePrevStraddles.PrevStraddles = new List<PrevStraddles>();

        foreach (var blind in blinds)
        {
            changePrevStraddles.LobbyId = blind.LobbyId;
            changePrevStraddles.PrevStraddles.Add(new PrevStraddles
            {
                SeatNumber = blind.SeatNumber,
                Straddle = blind.Straddle
            });
        }
        return changePrevStraddles;
    }
}

public class PrevStraddles
{
    public int SeatNumber { get; set; }

    public Straddle Straddle { get; set; }
}
