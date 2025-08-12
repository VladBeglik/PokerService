using Poker.Domain;

namespace Poker.App.Lobbies.Models;
public class PlayerTurnVm
{
    public int LobbyId { get; init; }
    public string UserId { get; set; } = null!;
    public int SeatNumber { get; init; }
    public decimal FixedBet { get; set; }
    public decimal MaxFixedBet { get; set; }
    public decimal PreMaxFixedBet { get; set; }
    public decimal Stack { get; set; }
    public LocalDateTime StartDateTime { get; set; }
    public int MoveTimePerMs { get; set; }
    public int MoveId { get; set; }

    public static PlayerTurnVm Map(int lobbyId, RoundPlayer roundPlayer, Round round, int moveId, LocalDateTime startDateTime)
    {
        return new PlayerTurnVm
        {
            LobbyId = lobbyId,
            UserId = roundPlayer.UserId,
            SeatNumber = roundPlayer.SeatNumber,
            MoveTimePerMs = roundPlayer.MoveTimePerMs,
            StartDateTime = startDateTime,
            FixedBet = roundPlayer.FixedBet,
            MaxFixedBet = round.MaxFixedBet,
            PreMaxFixedBet = round.PreMaxFixedBet,
            MoveId = moveId,
            Stack = roundPlayer.Player!.Stack
        };
    }
}
