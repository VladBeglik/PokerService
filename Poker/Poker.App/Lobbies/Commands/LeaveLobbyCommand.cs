using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;

namespace Poker.App.Lobbies.Commands;

/// <summary>
/// Покинуть стол
/// </summary>
/// <remarks>Покинуть стол где игрок является зрителем (данный функционал не расчитан на игроков, т.е. тех, кто играет за столом)</remarks>
public class LeaveLobbyCommand : IRequest
{
    public int LobbyId { get; init; }
}

public class LeaveLobbyCommandHandler : IRequestHandler<LeaveLobbyCommand>
{
    #region Fields
    readonly ILobbyState _lobbyState;
    readonly IKafkaProducer _kafkaProducer;
    readonly ICurrentUserService _currUser;
    readonly IClock _clock;
    #endregion

    #region Ctor
    public LeaveLobbyCommandHandler(ILobbyState lobbyState, IKafkaProducer kafkaNotificationHandler, IClock clock, ICurrentUserService currUser)
    {
        _lobbyState = lobbyState;
        _kafkaProducer = kafkaNotificationHandler;
        _clock = clock;
        _currUser = currUser;
    }
    #endregion

    public async Task<Unit> Handle(LeaveLobbyCommand r, CancellationToken cancellationToken)
    {
        //является ли зрителем уже
        if (!_lobbyState.ContainsViewer(r.LobbyId, _currUser.UserId!))
        {
            _lobbyState.RemoveViewer(r.LobbyId, _currUser.UserId!);
            await _kafkaProducer.PlayerHasMovedToLobby(new PlayerHasMovedToLobbyDto
            {
                UserId = _currUser.UserId,
                LobbyId = r.LobbyId,
                MoveType = PlayerHasMovedToLobbyDto.Types.MoveType.DisconnectedFromTheLobby,
                DateTime = _clock.GetNow(),
            });
        }

        return Unit.Value;
    }
}
