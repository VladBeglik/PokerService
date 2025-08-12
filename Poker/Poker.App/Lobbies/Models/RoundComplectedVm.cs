using Poker.Domain;

namespace Poker.App.Lobbies.Models;
public class RoundComplectedVm
{
    public int LobbyId { get; set; }

    public RoundPhase Phase { get; set; }

    public List<byte> TableCards { get; set; } = null!;

    public IEnumerable<RoundPlayerVm>? RoundPlayers { get; set; }

    public static RoundComplectedVm Map(Round round)
    {
        var vm =  new RoundComplectedVm
        {
            LobbyId = round.LobbyId,
            Phase = round.Phase,
            TableCards = round.TableCards,
            RoundPlayers = round.RoundPlayers!
                .Select(_ => new RoundPlayerVm
                {
                    SeatNumber = _.SeatNumber,
                    UserId = _.UserId,
                    Stack = _.Player!.Stack,
                    BestHand = _.BestHand,
                    Payout = _.Payout,
                    ReturnedAmount = _.ReturnedAmount,
                    Cards = _.Cards != null && _.FixedActionType != PlayerActionType.Fold
                    ? round.Phase == RoundPhase.Showdown
                    ? _.Cards
                    : new byte[_.Cards!.Length]
                    : null,
                })
        };

        return vm;
    }

    public class RoundPlayerVm
    {
        public int SeatNumber { get; set; }
        public string UserId { get; set; } = null!;
        public decimal Stack { get; set; }
        public decimal Payout { get; set; }
        public decimal ReturnedAmount { get; set; }
        public byte[]? Cards { get; set; }
        public BestHand? BestHand { get; set; }
    }
}
