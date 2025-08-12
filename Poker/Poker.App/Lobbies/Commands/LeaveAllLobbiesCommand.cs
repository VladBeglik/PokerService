using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;

namespace Poker.App.Lobbies.Commands;

/// <summary>
/// Покинуть все столы
/// </summary>
/// <remarks>Покинуть все столы где игрок является зрителем (данный функционал не расчитан на игроков, т.е. тех, кто играет за столом)</remarks>
public class LeaveAllLobbiesCommand : IRequest
{
    public HashSet<int> LobbiesIds { get; init; } = null!;
}

public class LeaveAllLobbiesCommandHandler : IRequestHandler<LeaveAllLobbiesCommand>
{
    #region Fields
    readonly ILobbyState _lobbyState;
    readonly IKafkaProducer _kafkaProducer;
    readonly ICurrentUserService _currUser;
    readonly IClock _clock;
    #endregion

    #region Ctor
    public LeaveAllLobbiesCommandHandler(ILobbyState lobbyState, IKafkaProducer kafkaNotificationHandler, IClock clock, ICurrentUserService currUser)
    {
        _lobbyState = lobbyState;
        _kafkaProducer = kafkaNotificationHandler;
        _clock = clock;
        _currUser = currUser;
    }
    #endregion

    public async Task<Unit> Handle(LeaveAllLobbiesCommand r, CancellationToken cancellationToken)
    {
        foreach(var lobbyId in r.LobbiesIds)
        {
            //является ли зрителем уже
            if (!_lobbyState.ContainsViewer(lobbyId, _currUser.UserId!))
            {
                _lobbyState.RemoveViewer(lobbyId, _currUser.UserId!);
                await _kafkaProducer.PlayerHasMovedToLobby(new PlayerHasMovedToLobbyDto
                {
                    UserId = _currUser.UserId,
                    LobbyId = lobbyId,
                    MoveType = PlayerHasMovedToLobbyDto.Types.MoveType.DisconnectedFromTheLobby,
                    DateTime = _clock.GetNow(),
                });
            }
        }

        return Unit.Value;
    }
}
