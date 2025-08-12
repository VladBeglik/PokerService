using Poker.Domain;

namespace Poker.App.Lobbies.Models;

public class RoundInitializedVm
{
    public Guid RoundId { get; set; }
    public int LobbyId { get; set; }
    public decimal MaxFixedBet { get; set; }
    public decimal PreMaxFixedBet { get; set; }
    public IEnumerable<BlindVm>? Blinds { get; set; }

    public IEnumerable<RoundPlayerVm>? RoundPlayers { get; set; }

    public static RoundInitializedVm Map(Round round)
    {
        return new RoundInitializedVm
        {
            RoundId = round.RoundId,
            MaxFixedBet = round.MaxFixedBet,
            PreMaxFixedBet = round.PreMaxFixedBet,
            LobbyId = round.LobbyId,
            Blinds = round.Blinds!
                .Select(_ => new BlindVm
                {
                    SeatNumber = _.SeatNumber,
                    BlindType = _.BlindType,
                    Straddle = _.Straddle
                }),
            RoundPlayers = round.RoundPlayers!
                .Select(_ => new RoundPlayerVm
                {
                    SeatNumber = _.SeatNumber,
                    FixedBet = _.FixedBet,
                    UserId = _.UserId,
                    Stack = _.Player!.Stack,
                    MoveTimePerMs = _.MoveTimePerMs,
                    StraddleMove = _.StraddleMove,
                    HasPayBB = _.HasPayBB
                })
        };
    }

    public class RoundPlayerVm
    {
        public int SeatNumber { get; set; }

        public decimal FixedBet { get; set; }

        public string UserId { get; set; } = null!;

        public decimal Stack { get; set; }

        public int MoveTimePerMs { get; set; }

        public StraddleMove StraddleMove { get; set; }

        public bool HasPayBB { get; set; }
    }

    public class BlindVm
    {
        public int SeatNumber { get; set; }

        public BlindType BlindType { get; set; }

        public Straddle Straddle { get; set; }
    }
}



