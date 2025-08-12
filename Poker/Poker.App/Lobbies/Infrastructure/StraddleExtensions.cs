using Poker.Domain;

namespace Poker.App.Lobbies.Infrastructure;

public static class StraddleExtensions
{
    public static void SetStradlesInTheNextRound(Lobby lobby, Round round)
    {
        foreach (var blind in round.Blinds.Where(blind => blind.Straddle is Straddle.GeneralInTheNextRound or Straddle.MississippiInTheNextRound))
        {
            blind.Straddle = Straddle.None;
        }

        if (round.RoundPlayers.Count + round.Blinds.Count(_ => _.RoundPlayer == null) > 3 && lobby.IsStraddleAllowed)
        {
            //Задали генерал страдл для след раунда
            var bbSeatNumber = round.Blinds.FirstOrDefault(_ => _.Straddle.HasFlag(Straddle.General))!.SeatNumber;
            var stradlePlayer = round.RoundPlayers.FirstOrDefault(_ => _.SeatNumber > bbSeatNumber);
            stradlePlayer ??= round.RoundPlayers.First();
            if (round.Blinds.Any(_ => _.SeatNumber == stradlePlayer.SeatNumber && (_.Straddle.HasFlag(Straddle.General)
                                      || _.Straddle.HasFlag(Straddle.Mississippi)
                                      || _.Straddle.HasFlag(Straddle.MississippiInTheNextRound))))
            {
                round.Blinds.First(_ => _.SeatNumber == stradlePlayer.SeatNumber).Straddle ^= Straddle.GeneralInTheNextRound;
            }
            else
            {
                var straddle =  round.Blinds.FirstOrDefault(_ => _.SeatNumber == stradlePlayer.SeatNumber);
                if (straddle != default)
                {
                    straddle.Straddle = Straddle.GeneralInTheNextRound;
                }
                else
                {
                    round.Blinds.Add(new Blind
                    {
                        Straddle  = Straddle.GeneralInTheNextRound,
                        SeatNumber = stradlePlayer.SeatNumber,
                        LobbyId = lobby.Id,
                        RoundPlayer = stradlePlayer,
                        BlindType = BlindType.None
                    });
                }
            }
        }

        if (round.RoundPlayers.Count > 2 && lobby.IsMississippiStraddleAllowed)
        {
            //Задали миссиссипи страдл для след раунда
            var bBlind = round.Blinds.FirstOrDefault(_ => _.Straddle.HasFlag(Straddle.Mississippi));
            if (bBlind != default)
            {
                var stradlePlayer = round.RoundPlayers.FirstOrDefault(_ => _.SeatNumber > bBlind.SeatNumber);
                stradlePlayer ??= round.RoundPlayers.First();
                if (round.Blinds.Any(_ => _.SeatNumber == stradlePlayer.SeatNumber
                                          && (_.Straddle.HasFlag(Straddle.General)
                                              || _.Straddle.HasFlag(Straddle.Mississippi)
                                              || _.Straddle.HasFlag(Straddle.GeneralInTheNextRound))))
                {
                    round.Blinds.First(_ => _.SeatNumber == stradlePlayer.SeatNumber).Straddle ^=
                        Straddle.MississippiInTheNextRound;
                }
                else
                {
                    var straddle = round.Blinds.FirstOrDefault(_ => _.SeatNumber == stradlePlayer.SeatNumber);
                    if (straddle != default)
                    {
                        straddle.Straddle = Straddle.MississippiInTheNextRound;
                    }
                    else
                    {
                        round.Blinds.Add(new Blind
                        {
                            Straddle = Straddle.MississippiInTheNextRound,
                            SeatNumber = stradlePlayer.SeatNumber,
                            LobbyId = lobby.Id,
                            RoundPlayer = stradlePlayer,
                            BlindType = BlindType.None
                        });
                    }
                }
            }
        }
    }
}
