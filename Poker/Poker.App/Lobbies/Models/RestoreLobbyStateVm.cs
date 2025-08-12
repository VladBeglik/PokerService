using Poker.Domain;

namespace Poker.App.Lobbies.Models;
public class RestoreLobbyStateVm
{
    public int LobbyId { get; set; }

    public IEnumerable<PlayerVm> Players { get; set; } = null!;

    public RoundVm? CurrRound { get; set; }

    public static RestoreLobbyStateVm Map(string receiverUserId, int lobbyId, List<Player> players, Round? currRound)
    {
        var vm = new RestoreLobbyStateVm
        {
            LobbyId = lobbyId,
            Players = players.Select(_ => new PlayerVm
            {
                SeatNumber = _.SeatNumber,
                UserId = _.UserId,
                IsReservation = _.IsReservation,
                SeatingTime = _.SeatingTime,
                Stack = _.Stack,
                HasPayBB = _.HasPayBB
            }),
        };
        if(currRound != null )
        {
            vm.CurrRound = new RoundVm
            {
                RoundId = currRound.RoundId,
                Phase = currRound.Phase,
                Bank = currRound.Bank,
                StartDatetime = currRound.StartDatetime,
                CurrMoveId = currRound.CurrMoveId,
                CurrMoverUserId = currRound.CurrMoverUserId,
                TableCards = currRound.TableCards,
                EndDatetime = currRound.EndDatetime,
                PreMaxFixedBet = currRound.PreMaxFixedBet,
                MaxFixedBet = currRound.MaxFixedBet,
                Blinds = currRound.Blinds.Select(_ => new BlindVm
                {
                    BlindType = _.BlindType,
                    SeatNumber = _.SeatNumber,
                    Straddle = _.Straddle
                }),
                RoundPlayers = currRound.RoundPlayers.Where(_ => !_.IsLeave).Select(_ => new RoundPlayerVm
                {
                    UserId = _.UserId,
                    BestHand = _.BestHand,
                    FixedActionType = _.FixedActionType,
                    FixedBet = _.FixedBet,
                    Cards = _.Cards != null
                        ? receiverUserId == _.UserId || (currRound.Phase == RoundPhase.Showdown && _.FixedActionType != PlayerActionType.Fold)
                            ? _.Cards
                            : new byte[_.Cards!.Length]
                        : null,
                    MoveTimePerMs = _.MoveTimePerMs,
                    Payout = _.Payout,
                    Pot = _.Pot,
                    Rake = _.Rake,
                    ReturnedAmount = _.ReturnedAmount,
                    SeatNumber = _.SeatNumber,
                    StraddleMove = _.StraddleMove
                })
            };
        }

        return vm;
    }

    public class PlayerVm
    {
        public int SeatNumber { get; set; }

        public string UserId { get; set; } = null!;

        public decimal Stack { get; set; }

        public LocalDateTime SeatingTime { get; set; }

        public bool IsReservation { get; set; }

        public bool HasPayBB { get; set; }
    }

    public class RoundVm
    {
        public Guid RoundId { get; set; }
        public RoundPhase Phase { get; set; }

        public List<byte> TableCards { get; set; } = null!;

        public IEnumerable<RoundPlayerVm> RoundPlayers { get; set; } = null!;
        public IEnumerable<BlindVm> Blinds { get; set; } = null!;

        public int CurrMoveId { get; set; }

        public string? CurrMoverUserId { get; set; }

        public decimal MaxFixedBet { get; set; }
        public decimal PreMaxFixedBet { get; set; }
        public LocalDateTime StartDatetime { get; set; }
        public LocalDateTime? EndDatetime { get; set; }

        public decimal Bank { get; set; }
    }

    public class RoundPlayerVm
    {
        public string UserId { get; set; } = null!;
        public int SeatNumber { get; set; }

        public byte[]? Cards { get; set; }

        public decimal FixedBet { get; set; }

        public PlayerActionType FixedActionType { get; set; }

        public StraddleMove StraddleMove { get; set; }

        public int MoveTimePerMs { get; set; }

        public int LastMoveId { get; set; }

        public BestHand? BestHand { get; set; }
        public decimal Payout { get; set; }
        public decimal Pot { get; set; }
        public decimal ReturnedAmount { get; set; }
        public decimal Rake { get; set; }
    }

    public class BlindVm
    {

        public int SeatNumber { get; set; }

        public BlindType BlindType { get; set; }


        public Straddle Straddle { get; set; }
    }
}
