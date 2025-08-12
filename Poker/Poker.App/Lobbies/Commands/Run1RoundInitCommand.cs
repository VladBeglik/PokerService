using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Lobbies.Models;
using Poker.App.Sessions.Commands;
using Poker.Domain;
using VolgaNamingConvention;

namespace Poker.App.Lobbies.Commands;

#region Request
/// <summary>
/// Инициализировать новый раунд
/// </summary>
/// <remarks>
/// 1. Определить игроков которые будут участвовать в данном раунде
/// 2. Сдвинуть блайды
/// 3. Обновить стек игрока с учетом обязательных ставок
/// </remarks>
public class Run1RoundInitCommand : IRequest
{
    public int LobbyId { get; init; }
}
#endregion


public class Run1IRoundInitCommandHandler : IRequestHandler<Run1RoundInitCommand>
{
    #region Fields
    readonly ILogger<Run1RoundInitCommand> _logger;
    readonly IClock _clock;
    readonly IClientHub _clientHub;
    readonly ILobbyQueue _lobbyQueue;
    readonly ILobbyState _lobbyState;
    readonly IMediator _mediator;
    #endregion

    #region Ctor
    public Run1IRoundInitCommandHandler(IClientHub clientHub, IClock clock, ILogger<Run1RoundInitCommand> logger, IMediator mediator, ILobbyQueue lobbyQueue, ILobbyState obbyState)
    {
        _clientHub = clientHub;
        _clock = clock;
        _logger = logger;
        _mediator = mediator;
        _lobbyQueue = lobbyQueue;
        _lobbyState = obbyState;
    }
    #endregion

    public async Task<Unit> Handle(Run1RoundInitCommand r, CancellationToken ct)
    {
        var lobby = await _lobbyState.GetLobby(r.LobbyId);

        var oldRound = _lobbyState.GetCurrentRound(r.LobbyId);

        var players = _lobbyState.GetPlayers(r.LobbyId);

        if (oldRound != default)
        {
            _lobbyState.RemoveRound(r.LobbyId);
        }

        var newRound = new Round
        {
            RoundId = Guid.NewGuid(),
            Lobby = lobby,
            LobbyId = r.LobbyId,
            Phase = RoundPhase.Init,
            CurrMoveId = oldRound != default ? oldRound.CurrMoveId++ : 0,
            StartDatetime = _clock.GetNow(),
        };

        //Определить игроков которые будут участвовать в данном раунде
        await SetRoundPlayers(lobby, newRound, oldRound, players);

        //Если раунд не прошел валидацию, то он не начинается
        if (!await ValidateInitRound(lobby, newRound.RoundPlayers))
        {
            await _mediator.Send(new StopGameCommand { LobbyId = lobby.Id });
            return Unit.Value;
        }

        //Сдвинуть блайды
        if (oldRound != null)
            MoveBlinds(lobby, oldRound, newRound);
        else
            SetDefaultBlinds(newRound);

        //Обновить стек игрока с учетом обезательный ставок
        MakePayBB(lobby, newRound.RoundPlayers);
        MakeBlinds(lobby, newRound);

        //Добавить страдлы
        if (lobby.IsStraddleAllowed || lobby.IsMississippiStraddleAllowed)
        {
            SetStraddle(lobby, newRound);
        }

        _lobbyState.CreateNewRound(newRound);

        _logger.LogInformation("Round started. lobbyId: {lobbyId}", r.LobbyId);

        await _clientHub.RoundInitialized(RoundInitializedVm.Map(newRound));

        var nextRequest = new Run2RoundInProcCommand { LobbyId = lobby.Id };

        if (newRound.RoundPlayers.Count > 2 && (lobby.IsStraddleAllowed || lobby.IsMississippiStraddleAllowed))
        {
            var straddle = newRound.Blinds.FirstOrDefault(_ => _.Straddle.HasFlag(Straddle.General));
            var mississippiStraddle = newRound.Blinds.FirstOrDefault(_ => _.Straddle.HasFlag(Straddle.Mississippi));
            if (straddle != default)
            {
                if (newRound.RoundPlayers.First(_ => _.SeatNumber == straddle.SeatNumber).StraddleMove ==
                    StraddleMove.Accepted)
                {
                    return await _mediator.Send(nextRequest);
                }
            }
            else if (mississippiStraddle != default)
            {
                if (newRound.RoundPlayers.First(_ => _.SeatNumber == mississippiStraddle.SeatNumber).StraddleMove == StraddleMove.Accepted
                    && (straddle == default || newRound.RoundPlayers.First(_ => _.SeatNumber == straddle.SeatNumber).StraddleMove == StraddleMove.Declared))
                {
                    return await _mediator.Send(nextRequest);
                }
            }

            _lobbyQueue.Add(r.LobbyId, nextRequest, delayPerMs: 3_000);
            return Unit.Value;
        }
        else
        {
            return await _mediator.Send(nextRequest);
        }
    }

    private async Task SetRoundPlayers(Lobby lobby, Round newRound, Round? oldRound, List<Player> players)
    {
        var oldBb = oldRound?.Blinds.FirstOrDefault(_ => _.BlindType.HasFlag(BlindType.BigBlind));
        int idx = -1;
        int bbIdx = -1;
        if (oldRound != null && oldBb != null)
        {
            idx = oldBb.SeatNumber >= players.Max(_ => _.SeatNumber) ? -1 : oldBb.SeatNumber;
            bbIdx = players.Where(_ => _.SeatNumber > idx).OrderBy(_ => _.SeatNumber)
                .Select(_ => _.SeatNumber).First();
        }

        foreach (var player in players.OrderBy(_ => _.SeatNumber))
        {
            if (player.Stack == 0)
            {
                if (!player.IsReservation)
                {
                    await _mediator.Send(new CloseSessionCommand
                    {
                        LobbyId = lobby.Id,
                        UserId = player.UserId
                    });
                }
            }
            else if ((oldRound == null && lobby.PlayersCountForAutoStart >= players.Count)
                     || (oldRound != null && lobby.PlayersCountForAutoStart >= players.Count && lobby.PlayersCountForAutoStart == 2)
                     || (oldRound != null && (oldRound.RoundPlayers.Any(_ => _.UserId == player.UserId) || player.SeatNumber == bbIdx || (player.HasPayBB && player.SeatNumber != oldBb!.SeatNumber))))
            {
                var roundPlayer = new RoundPlayer
                {
                    UserId = player.UserId,
                    SeatNumber = player.SeatNumber,
                    Player = player,
                    MoveTimePerMs = lobby.ActionTime * 1000,
                    HasPayBB = player.HasPayBB
                };
                //добавляем страдлы с прошлого раунда
                var oldRoundPlayer = oldRound?.RoundPlayers.FirstOrDefault(_ => _.UserId == roundPlayer.UserId);
                if (oldRoundPlayer != default)
                {
                    if (oldRoundPlayer.StraddleMove == StraddleMove.AcceptedInTheNextRound)
                    {
                        roundPlayer.StraddleMove = StraddleMove.Accepted;
                    }
                    else if (oldRoundPlayer.StraddleMove == StraddleMove.DeclaredInTheNextRound)
                    {
                        roundPlayer.StraddleMove = StraddleMove.Declared;
                    }
                }
                player.HasPayBB = false;

                newRound.RoundPlayers.Add(roundPlayer);
            }


        }
    }

    private async Task<bool> ValidateInitRound(Lobby lobby, List<RoundPlayer> players)
    {
        if (lobby.IsDeleted)
            return true;

        var now = _clock.GetNow();

        var areThereEnoughPlayers = players
            .Skip(1)
            .Any();

        if (lobby.RoundsCountBeforeClosing != 0)
        {
            if (lobby.RoundsCountBeforeClosing <= 1 || !areThereEnoughPlayers)
            {
                lobby.EndDateTime = now;
                lobby.RoundsCountBeforeClosing = 0;
                //await _notificationHandler.LobbyClosed(lobby.Id);
                //await DeleteLobby(lobby);
                return false;
            }
            else
            {
                await _clientHub.LobbyWillBeClosed(lobby.Id, --lobby.RoundsCountBeforeClosing);
            }
        }
        else if (lobby.EndDateTime < now)
        {
            if (areThereEnoughPlayers)
            {
                //по возможно продлить время на час
                if (lobby.ExtensionsPerHourCount != 0)
                {
                    var endDateTime = (LocalDateTime)lobby.EndDateTime;
                    for (; lobby.ExtensionsPerHourCount != 0 && endDateTime < now; lobby.ExtensionsPerHourCount--)
                    {
                        endDateTime = endDateTime.PlusHours(1);
                    }

                    lobby.EndDateTime = endDateTime;

                    if (lobby.EndDateTime > now)
                    {
                        return true;
                    }
                    else
                    {
                        await _clientHub.Exception(lobby.Id, ExMsg.Lobby.IsClosed());
                        await _clientHub.LobbyClosed(lobby.Id);
                        return false;
                    }
                }
            }
            else
            {
                return false;
            }
        }
        else
        {
            return areThereEnoughPlayers;
        }

        return true;
    }

    private void SetStraddle(Lobby lobby, Round newRound)
    {
        if (newRound.RoundPlayers.Count + newRound.Blinds.Count(_ => _.RoundPlayer == null) < 3)
            return;

        //Задали страдл
        if (newRound.RoundPlayers.Count + newRound.Blinds.Count(_ => _.RoundPlayer == null)  > 3  && lobby.IsStraddleAllowed)
        {
            var bbSeatNumber = newRound.Blinds.FirstOrDefault(_ => _.BlindType.HasFlag(BlindType.BigBlind))!.SeatNumber;
            var stradlePlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber > bbSeatNumber);
            stradlePlayer ??= newRound.RoundPlayers.First();
            if (stradlePlayer.Player!.Stack >= newRound.Lobby!.BigBlind * 2)
            {
                var straddle = newRound.Blinds.FirstOrDefault(_ => _.SeatNumber == stradlePlayer.SeatNumber);
                if (straddle != default)
                {
                    straddle.Straddle = Straddle.General;
                }
                else
                {
                    newRound.Blinds.Add(new Blind
                    {
                        Straddle = Straddle.General,
                        SeatNumber = stradlePlayer.SeatNumber,
                        LobbyId = lobby.Id,
                        RoundPlayer = stradlePlayer,
                        BlindType = BlindType.None
                    });
                }
            }
        }

        if (lobby.IsMississippiStraddleAllowed)
        {
            //Задали миссисипи страдл
            var bBlind = newRound.Blinds.FirstOrDefault(_ => _.BlindType.HasFlag(BlindType.Button));
            var player = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == bBlind!.SeatNumber);
            if(player != default && player.Player!.Stack >= newRound.Lobby!.BigBlind * 2)
                bBlind!.Straddle = Straddle.Mississippi;
        }

        StraddleExtensions.SetStradlesInTheNextRound(lobby, newRound);
    }

    private void SetDefaultBlinds(Round newRound)
    {
        var sortedPlayers = newRound.RoundPlayers!
            .OrderBy(_ => _.Player!.SeatNumber)
            .ToList();

        var bigBlindPlayer = newRound.RoundPlayers!
            .OrderByDescending(_ => _.Player!.SeatingTime)
            .First();

        newRound.Blinds!.Add(new Blind
        {
            LobbyId = newRound.LobbyId,
            SeatNumber = bigBlindPlayer.Player!.SeatNumber,
            BlindType = BlindType.BigBlind,
            RoundPlayer = bigBlindPlayer
        });

        for (var i = 0; i < sortedPlayers.Count; i++)
        {
            var player = sortedPlayers[i];

            if (player == bigBlindPlayer)
            {
                i = i != 0
                    ? i - 1
                    : sortedPlayers.Count - 1;

                var smallBlindPlayer = sortedPlayers[i];
                var smallBlind = new Blind
                {
                    LobbyId = newRound.LobbyId,
                    SeatNumber = smallBlindPlayer.Player!.SeatNumber,
                    BlindType = BlindType.SmallBlind,
                    RoundPlayer = smallBlindPlayer
                };

                newRound.Blinds!.Add(smallBlind);

                i = i != 0
                    ? i - 1
                    : sortedPlayers.Count - 1;

                var bottomPlayer = sortedPlayers[i];

                if (bottomPlayer == bigBlindPlayer)
                {
                    smallBlind.BlindType ^= BlindType.Button;
                }
                else
                {
                    newRound.Blinds!.Add(new Blind
                    {
                        LobbyId = newRound.LobbyId,
                        SeatNumber = bottomPlayer.Player!.SeatNumber,
                        BlindType = BlindType.Button,
                        RoundPlayer = bottomPlayer
                    });
                }
                break;
            }
        }
    }

    public static void MoveBlinds(Lobby lobby, Round oldRound, Round newRound)
    {
        var bbBlind = oldRound.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.BigBlind));
        var sbBlind = oldRound.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.SmallBlind));
        var buttonBlind = oldRound.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.Button));
        // Cдвигаем BB
        var idx = bbBlind.SeatNumber >= newRound.RoundPlayers.Max(_ => _.SeatNumber) ? -1 : bbBlind.SeatNumber;
        var bbIdx = newRound.RoundPlayers.Where(_ => _.SeatNumber > idx).OrderBy(_ => _.SeatNumber)
            .Select(_ => _.SeatNumber).First();
        newRound.Blinds ??= new List<Blind>();
        newRound.Blinds!.Add(new Blind
        {
            BlindType = BlindType.BigBlind,
            SeatNumber = bbIdx,
            RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == bbIdx),
            LobbyId = newRound.LobbyId
        });

        // cдвигаем SB
        var sbIdx = bbBlind.SeatNumber;
        newRound.Blinds.Add(new Blind
        {
            BlindType = BlindType.SmallBlind,
            SeatNumber = sbIdx,
            RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == sbIdx),
            LobbyId = newRound.LobbyId
        });

        var bIdx = 0;
        // cдвигаем button
        if (bbIdx == sbBlind.SeatNumber || (newRound.RoundPlayers.Count == 2 && newRound.RoundPlayers.Any(_ => _.SeatNumber == sbIdx)))
        {
            bIdx = sbIdx;
        }
        else
        {
            bIdx = sbBlind.SeatNumber;
        }
        if ( newRound.Blinds.Any(b => b.BlindType.HasFlag(BlindType.SmallBlind) && b.SeatNumber == bIdx))
            newRound.Blinds.First(b => b.BlindType.HasFlag(BlindType.SmallBlind) && b.SeatNumber == bIdx).BlindType ^= BlindType.Button;
        else
            newRound.Blinds.Add(new Blind
            {
                BlindType = BlindType.Button,
                SeatNumber = bIdx,
                RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == bIdx),
                LobbyId = newRound.LobbyId
            });
    }

    public static void MoveBlinds(Round oldRound, Round newRound)
    {
        var bbBlind = oldRound.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.BigBlind));
        var sbBlind = oldRound.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.SmallBlind));
        var buttonBlind = oldRound.Blinds!.First(_ => _.BlindType.HasFlag(BlindType.Button));
        // Cдвигаем BB
        var idx = bbBlind.SeatNumber >= newRound.RoundPlayers.Max(_ => _.SeatNumber) ? -1 : bbBlind.SeatNumber;
        var bbIdx = newRound.RoundPlayers.Where(_ => _.SeatNumber > idx).OrderBy(_ => _.SeatNumber)
            .Select(_ => _.SeatNumber).First();
        newRound.Blinds ??= new List<Blind>();
        newRound.Blinds!.Add(new Blind
        {
            BlindType = BlindType.BigBlind,
            SeatNumber = bbIdx,
            RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == bbIdx),
            LobbyId = newRound.LobbyId
        });

        // cдвигаем SB
        if (newRound.RoundPlayers.Any(_ => _.SeatNumber == bbBlind.SeatNumber))
        {
            newRound.Blinds.Add(new Blind
            {
                BlindType = BlindType.SmallBlind,
                SeatNumber = bbBlind.SeatNumber,
                RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == bbBlind.SeatNumber),
                LobbyId = newRound.LobbyId
            });
        }
        else
        {
            var sbIdx = bbIdx - 1 == 0 ? newRound.RoundPlayers.Max(_ => _.SeatNumber) : bbIdx - 1;
            newRound.Blinds.Add(new Blind
            {
                BlindType = BlindType.SmallBlind,
                SeatNumber = sbIdx,
                RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == sbIdx),
                LobbyId = newRound.LobbyId
            });
        }

        // cдвигаем button
        if (newRound.RoundPlayers.Any(_ => _.SeatNumber == sbBlind.SeatNumber))
        {
            if (newRound.Blinds.Any(b => b.BlindType.HasFlag(BlindType.BigBlind) && b.SeatNumber == sbBlind.SeatNumber)
                || newRound.Blinds.Any(b => b.BlindType.HasFlag(BlindType.SmallBlind) && b.SeatNumber == bbBlind.SeatNumber))
                newRound.Blinds.First(b => b.BlindType.HasFlag(BlindType.SmallBlind) && b.SeatNumber == bbBlind.SeatNumber)
                    .BlindType ^= BlindType.Button;
            else
                newRound.Blinds.Add(new Blind
                {
                    BlindType = BlindType.Button,
                    SeatNumber = sbBlind.SeatNumber,
                    RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == sbBlind.SeatNumber),
                    LobbyId = newRound.LobbyId
                });
        }
        else
        {
            idx = buttonBlind.SeatNumber >= newRound.RoundPlayers.Max(_ => _.SeatNumber) ? -1 : buttonBlind.SeatNumber;
            var firstSeadIdx = newRound.RoundPlayers.Where(_ => _.SeatNumber > idx).OrderBy(_ => _.SeatNumber)
                .Select(_ => _.SeatNumber).First();
            var buttonIdx = firstSeadIdx - idx + 1 >= 2 ? firstSeadIdx - 1 : idx + 1;

            if (newRound.Blinds.Any(b => b.BlindType.HasFlag(BlindType.SmallBlind) && b.SeatNumber == buttonIdx))
                newRound.Blinds.First(b => b.BlindType.HasFlag(BlindType.SmallBlind) && b.SeatNumber == buttonIdx)
                    .BlindType ^= BlindType.Button;
            else
                newRound.Blinds.Add(new Blind
                {
                    BlindType = BlindType.Button,
                    SeatNumber = buttonIdx,
                    RoundPlayer = newRound.RoundPlayers.FirstOrDefault(_ => _.SeatNumber == buttonIdx),
                    LobbyId = newRound.LobbyId
                });
        }
    }

    private void MakePayBB(Lobby lobby, List<RoundPlayer> roundPlayers)
    {
        foreach (var player in roundPlayers.Where(_ => _.HasPayBB))
        {
            var betAmount =  lobby.BigBlind;

            if (player.Player!.Stack - betAmount <= 0)
            {
                betAmount = player.Player!.Stack;
                player.FixedActionType = PlayerActionType.AllIn;
            }

            player.FixedBet = betAmount;
            player.Player!.Stack -= betAmount;
        }
    }

    private void MakeBlinds(Lobby lobby, Round newRound)
    {
        foreach (var blind in newRound!.Blinds!.OrderBy(_ => _.BlindType))
        {
            if (blind.RoundPlayer == null || blind.BlindType == BlindType.Button)
                continue;

            var betAmount = blind.BlindType.HasFlag(BlindType.BigBlind)
                ? lobby.BigBlind : blind.BlindType.HasFlag(BlindType.SmallBlind) ? lobby.SmallBlind : 0;

            var roundPlayer = blind.RoundPlayer;

            if(roundPlayer.HasPayBB)
                continue;

            if (roundPlayer.Player!.Stack - betAmount <= 0)
            {
                betAmount = roundPlayer.Player!.Stack;
                roundPlayer.FixedActionType = PlayerActionType.AllIn;
            }

            roundPlayer.FixedBet = betAmount;
            roundPlayer.Player!.Stack -= betAmount;

            if (newRound.MaxFixedBet < betAmount)
            {
                newRound.MaxFixedBet = betAmount;
            }

            if (newRound.MaxFixedBet < lobby.BigBlind)
            {
                newRound.MaxFixedBet = lobby.BigBlind;
            }
        }
    }
}
