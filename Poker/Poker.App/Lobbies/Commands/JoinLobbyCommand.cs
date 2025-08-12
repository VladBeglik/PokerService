using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using Poker.Domain.Enitities;
using VolgaNamingConvention;

namespace Poker.App.Lobbies.Commands;

/// <summary>
/// Присоеденится к лобби
/// </summary>
/// <remarks>Пользователь ставится зрителем (тес, кто может наблюдать за игрой)</remarks>
public class JoinLobbyCommand : IRequest
{
    public int LobbyId { get; init; }
    public string? Password { get; set; }
}

public class JoinLobbyCommandHandler : IRequestHandler<JoinLobbyCommand>
{
    #region Fields
    readonly ILobbyState _lobbyState;
    readonly IKafkaProducer _kafkaProducer;
    readonly ICurrentUserService _currUser;
    readonly IClock _clock;
    #endregion

    #region Ctor
    public JoinLobbyCommandHandler(ILobbyState lobbyState, IKafkaProducer kafkaNotificationHandler, IClock clock, ICurrentUserService currUser)
    {
        _lobbyState = lobbyState;
        _kafkaProducer = kafkaNotificationHandler;
        _clock = clock;
        _currUser = currUser;
    }
    #endregion

    public async Task<Unit> Handle(JoinLobbyCommand r, CancellationToken cancellationToken)
    {
        var lobby = await _lobbyState.GetLobby(r.LobbyId);

        if (lobby.AssociationId != null)
            await _currUser.Authorization(PERM.LOBBY.JOIN, lobby.AssociationId.Value);
        else
            await _currUser.Authorization(PERM.LOBBY.JOIN, RoleScope.PublicGames);

        if (lobby.Password != null && lobby.Password != r.Password)
            throw new CustomException(ExMsg.Lobby.InvalidPassword(_currUser.Locale));
        //сидит ли игрок

        //является ли зрителем уже
        if (!_lobbyState.ContainsViewer(r.LobbyId, _currUser.UserId!))
        {
            _lobbyState.AddViewer(r.LobbyId, _currUser.UserId!);

            await _kafkaProducer.PlayerHasMovedToLobby(new PlayerHasMovedToLobbyDto
            {
                UserId = _currUser.UserId,
                LobbyId = r.LobbyId,
                MoveType = PlayerHasMovedToLobbyDto.Types.MoveType.JoinedTheLobby,
                DateTime = _clock.GetNow(),
            });
        }

        return Unit.Value;
    }
}
