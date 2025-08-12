namespace Poker.App.NoLImitHoldem.Notifications;

//public class RebuyOnRequestNotificationHandler : INotificationHandler<RebuyOnRequestDto>
//{
//    #region Fields
//    readonly INLHLobbyStorage _store;
//    readonly IClientHub _notificationHandler;
//    readonly IMapper _mapper;
//    readonly IGameDbContext _ctx;
//    readonly IKafkaProducer _kafkaProducer;
//    readonly IClock _clock;
//    #endregion

//    #region Ctor
//    public RebuyOnRequestNotificationHandler(INLHLobbyStorage store, IClientHub notificationHandler, IMapper mapper, IGameDbContext ctx, IKafkaProducer kafkaProducer, IClock clock)
//    {
//        _store = store;
//        _notificationHandler = notificationHandler;
//        _mapper = mapper;
//        _ctx = ctx;
//        _kafkaProducer = kafkaProducer;
//        _clock = clock;
//    }
//    #endregion

//    public async Task Handle(RebuyOnRequestDto n, CancellationToken cancellationToken)
//    {
//        if (n.RebuyStatus != RebuyOnRequestDto.Types.RebuyStatus.Accepted
//            && n.RebuyStatus != RebuyOnRequestDto.Types.RebuyStatus.Rejected)
//            return;

//        var booking = await _ctx.Sessions
//            .Where(x => x.Id == Guid.Parse(n.BookingId) && !x.IsDeleted && !x.IsAllowed)
//            .FirstOrDefaultAsync();

//        if (booking == null)
//            return;

//        if (!_store.TryGet(n.LobbyId, out var lobbyState))
//        {
//            await RevertBooking(booking);
//            return;
//        }

//        var player = lobbyState.LobbySeats[booking.SeatNumber].PlayerState;

//        if(player == null || player.UserId != booking.UserId || n.RebuyValue != booking.Amount || n.RebuyStatus == RebuyOnRequestDto.Types.RebuyStatus.Requested)
//        {
//            await RevertBooking(booking);
//            return;
//        }

//        booking.IsAllowed = true;
//        if(booking.BalanceReservedId != null)
//        {
//            player.RebuyStack += booking.Amount!.Value;
//            booking.IsAccepted = true;
//            await _notificationHandler.ReBuy(_mapper.Map<ReBuyStackVm>(player));
//        }
//        await _ctx.SaveChangesAsync();
//    }

//    public async Task RevertBooking(Session booking)
//    {
//        booking.IsDeleted = true;

//        if (booking.BalanceReservedId != null)
//        {
//            await _kafkaProducer.BalanceReverted(new BalanceRevertedDto { UserId = booking.UserId, TransactionId = booking.BalanceReservedId, DateTime = _clock.GetNow() });
//        }
//        await _ctx.SaveChangesAsync();
//    }
//}
