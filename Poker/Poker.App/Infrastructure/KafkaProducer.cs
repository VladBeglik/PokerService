using Kafka.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using Poker.App.Sessions.Models;
using Poker.Domain;
using VolgaNamingConvention;

namespace Poker.App.Infrastructure;

public interface IKafkaProducer
{
    /// <summary>
    /// Игрок переместился в лобби
    /// </summary>
    Task PlayerHasMovedToLobby(PlayerHasMovedToLobbyDto playerHasMovedToLobby);

    /// <summary>
    /// Окончился раунд
    /// </summary>
    //Task RoundIsOver(NoLimitHoldemRound round);

    /// <summary>
    /// Отменено полнение
    /// </summary>
    //Task BalanceReverted(BalanceRevertedDto balanceReverted);

    Task SessionCreated(string sessionId, int lobbyId, string userId, int? associationId, decimal amount, LocalDateTime dateTime);
    /// <summary>
    /// Возвращен баланс
    /// </summary>
    Task SessionClosed(Session session, int? associationId);
    Task RebuyOnRequest(RebuyOnRequestDto rebuyOnRequest);

    /// <summary>
    /// Обновлена лобби
    /// </summary>
    /// <returns></returns>
    Task NoLImitLobbyUpdated(UpdatedNoLimitHoldemLobbyDto updatedNoLimitHoldemLobbyDto);

    /// <summary>
    /// лобби удалена
    /// </summary>
    /// <returns></returns>
    Task LobbyDeleted(int id, LocalDateTime endDateTime);

    /// <summary>
    /// Лобби продлена
    /// </summary>
    Task LobbyExtended(int id, LocalDateTime endDateTime);
    Task LobbyPlayersCountChange(LobbyPlayersCountChangeDto playersCountChangeDto);
}
public class KafkaProducer : IKafkaProducer
{
    #region Fields
    readonly IKafkaProducerWrapper _wrapper;
    readonly IClock _clock;
    readonly IPokerDbContext _ctx;
    #endregion

    #region Ctor
    public KafkaProducer(IKafkaProducerWrapper wrapper, IClock clock, IPokerDbContext ctx)
    {
        _wrapper = wrapper;
        _clock = clock;
        _ctx = ctx;
    }
    #endregion

    public async Task PlayerHasMovedToLobby(PlayerHasMovedToLobbyDto playerHasMovedToLobby)
    {
        await _wrapper.Publish(KafkaTopics.NoLimitHoldemLobby.PlayerHasMoved, Guid.NewGuid().ToString(), playerHasMovedToLobby);
    }

    public async Task LobbyPlayersCountChange(LobbyPlayersCountChangeDto playersCountChangeDto)
    {

        await _wrapper.Publish(KafkaTopics.NoLimitHoldemLobby.PlayersCountChanged, Guid.NewGuid().ToString(), playersCountChangeDto);
    }

    public async Task NoLImitLobbyUpdated(UpdatedNoLimitHoldemLobbyDto updatedNoLimitHoldemLobbyDto)
    {
        await _wrapper.Publish(KafkaTopics.NoLimitHoldemLobby.Updated, updatedNoLimitHoldemLobbyDto.Id.ToString(), updatedNoLimitHoldemLobbyDto);
    }

    //public async Task RoundIsOver(NoLimitHoldemRound round)
    //{
    //    var dto = new NoLimitHoldemRoundDto
    //    {
    //        LobbyId = round.Lobby.Id,
    //        AssociationId = round.Lobby.ClubId ?? round.Lobby.AllianceId,
    //        Cards = Google.Protobuf.ByteString.CopyFrom(round.OpenCards.ToArray()),
    //        Stage = (NoLimitHoldemRoundDto.Types.RoundStageType)(int)round.RoundStageType,
    //        StartDateTime = round.Bets.First().StartDateTime,
    //        EndDateTime = round.EndDatetime
    //    };

    //    dto.Bets.AddRange(round.Bets);
    //    dto.Players.AddRange(round.Players
    //        .Select(x => new PlayerDto
    //        {
    //            SessionId = x.SessionId,
    //            UserId = x.UserId,
    //            Stack = x.Stack,
    //            SeatStatus = (PlayerDto.Types.SeatStatus)x.SeatStatus,
    //            SeatNumber = x.SeatNumber,
    //            Pot = x.Pot,
    //            Payout = x.Payout,
    //            HandRating = x.BestHand?.HandRating,
    //            Cards = Google.Protobuf.ByteString.CopyFrom(x.CardGr?.Cards),
    //            IsLeave = x.IsLeave,
    //            ReturnedBalance = x.ReturnedAmount,
    //            IsFolded = x.ActionType == Domain.PlayerActionType.Fold,
    //            Rake = x.Rake
    //        }));
    //    await _wrapper.Publish(KafkaTopics.NoLimitHoldemLobby.RoundEnded, Guid.NewGuid().ToString(), dto);
    //}

    public async Task RebuyOnRequest(RebuyOnRequestDto rebuyOnRequest)
    {
        await _wrapper.Publish(KafkaTopics.NoLimitHoldemLobby.ReBuyOnRequest, Guid.NewGuid().ToString(), rebuyOnRequest);
    }


    public async Task SessionCreated(string sessionId, int lobbyId, string userId, int? associationId, decimal amount, LocalDateTime dateTime)
    {
        var dto = new SessionCreatedDto
        {
            LobbyId = lobbyId,
            UserId = userId,
            StartDateTime = dateTime,
            AssociationId = associationId,
            ClubId = associationId,
            ReservedAmount = amount,
            SessionId = sessionId,
        };

        await _wrapper.Publish(KafkaTopics.Session.Created, Guid.NewGuid().ToString(), dto);
    }
    public async Task SessionClosed(Session session, int? associationId)
    {
        var dto = new SessionClosedDto
        {
            LobbyId = session.LobbyId,
            UserId = session.UserId,
            StartDateTime = session.StartDateTime,
            EndDateTime = session.EndDateTime,
            AssociationId = associationId,
            ClubId = associationId,
            SurplusAmount = session.BalanceSurplusAmount,
            ReservedAmount = session.BalanceReservedAmount,
            SessionId = session.Id,
        };

        //foreach (var transactionId in transactionIds)
        //{
        //    dto.BalanceReservedTransactionIds.Add(transactionId);
        //}

        await _wrapper.Publish(KafkaTopics.Session.Closed, Guid.NewGuid().ToString(), dto);
    }

    public async Task LobbyDeleted(int id, LocalDateTime endDateTime)
    {
        await _wrapper.Publish(KafkaTopics.Lobby.Deleted, id.ToString(), new LobbyDeletedDto { Id = id, EndDateTime = endDateTime });
    }

    public async Task LobbyExtended(int id, LocalDateTime endDateTime)
    {
        await _wrapper.Publish(KafkaTopics.NoLimitHoldemLobby.Extended, id.ToString(), new LobbyExtendedDto { Id = id, EndDateTime = endDateTime });
    }
}
