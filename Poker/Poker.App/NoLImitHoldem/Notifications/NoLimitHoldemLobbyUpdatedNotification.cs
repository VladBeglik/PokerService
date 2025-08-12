using Google.Protobuf;
using Microsoft.EntityFrameworkCore;
using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using Poker.Domain;

namespace Poker.App.NoLImitHoldem.Commands
{
    public class NoLimitHoldemLobbyUpdatedNotificationHandler : INotificationHandler<UpdatedNoLimitHoldemLobbyDto>
    {
        #region Fields
        readonly ILobbyState _lobbyState;
        readonly IClock _clock;
        readonly IKafkaProducer _kafkaProducer;
        readonly IPokerDbContext _ctx;
        readonly IClientHub _notificationHandler;
        #endregion

        #region Ctor
        public NoLimitHoldemLobbyUpdatedNotificationHandler(ILobbyState lobbyState, IClock clock, IKafkaProducer kafkaNotificationHandler, IPokerDbContext ctx, IClientHub notificationHandler)
        {
            _lobbyState = lobbyState;
            _clock = clock;
            _kafkaProducer = kafkaNotificationHandler;
            _ctx = ctx;
            _notificationHandler = notificationHandler;
        }
        #endregion

        public async Task Handle(UpdatedNoLimitHoldemLobbyDto n, CancellationToken ct)
        {
            throw new NotImplementedException();
            //if (!_lobbyState.TryGet(n.Id, out var lobbyState))
            //{
            //    //при горизонтальном масштабировании необходимы доп. проверки на удаление лобби
            //    if (n.RoundsCountBeforeClosing.HasValue)
            //    {
            //        await _kafkaProducer.LobbyDeleted(n.Id, _clock.GetNow());
            //    }
            //    return;
            //}

            //var lobby = lobbyState.Lobby;

            //if (n.IsAutoRecreated.HasValue)
            //{
            //    lobby.IsAutoRecreated = n.IsAutoRecreated.Value;
            //}
            //if (n.IsRebuyInAllowed.HasValue && lobby.IsRebuyInAllowed != n.IsRebuyInAllowed)
            //{
            //    //если раньше был включен ребай, все заявки автоматически запретить
            //    if (lobby.IsRebuyInAllowed)
            //    {
            //        var bookings = await _ctx.Sessions
            //            .Where(x => x.LobbyId == lobby.Id
            //                && !x.IsAllowed
            //                && !x.IsDeleted)
            //            .ToListAsync();

            //        foreach (var booking in bookings)
            //        {
            //            await RevertBooking(booking);
            //        }
            //        await _ctx.SaveChangesAsync();
            //    }

            //    lobby.IsRebuyInAllowed = n.IsRebuyInAllowed.Value;
            //}
            //if (n.RebuyOnRequest.HasValue && lobby.RebuyOnRequerst != n.RebuyOnRequest)
            //{
            //    //если раньше был включен ребай по запросу, все заявки автоматически принять
            //    if (lobby.RebuyOnRequerst)
            //    {
            //        var bookings = await _ctx.Sessions
            //            .Where(x => x.LobbyId == lobby.Id
            //                && !x.IsAllowed
            //                && !x.IsDeleted)
            //            .ToListAsync();

            //        foreach (var booking in bookings)
            //        {
            //            var player = lobbyState.LobbySeats[booking.SeatNumber].PlayerState;

            //            if (player == null || player.UserId != booking.UserId)
            //            {
            //                await RevertBooking(booking);
            //            }
            //            else
            //            {
            //                player.Stack += booking.Amount!.Value;

            //                await _notificationHandler.ReBuy(new ReBuyStackVm
            //                {
            //                    LobbyId = lobby.Id,
            //                    SeatNumber = booking.SeatNumber,
            //                    Stack = player.Stack,
            //                    UserId = player.UserId
            //                });
            //            }
            //        }
            //        await _ctx.SaveChangesAsync();
            //    }

            //    lobby.RebuyOnRequerst = n.RebuyOnRequest.Value;

            //}
            //if (n.ExtendInMinutes.HasValue && lobby.EndDateTime != null)
            //{
            //    lobby.EndDateTime = ((LocalDateTime)lobby.EndDateTime).PlusMinutes(n.ExtendInMinutes.Value);
            //}
            //if (n.RoundsCountBeforeClosing.HasValue)
            //{
            //    if (!lobbyState.IsStarted)
            //    {
            //        await LobbyRemovalHostedService.DeleteLobby(lobbyState, _lobbyState, _notificationHandler, _kafkaProducer, _clock, _ctx);
            //    }
            //    else
            //    {
            //        if (lobby.RoundsCountBeforeClosing == 0)
            //        {
            //            lobby.RoundsCountBeforeClosing += n.RoundsCountBeforeClosing.Value + 1;
            //        }
            //        else
            //        {
            //            lobby.RoundsCountBeforeClosing += n.RoundsCountBeforeClosing.Value;
            //        }

            //    }
            //}


            //var binaryLobby = await _ctx.Lobbies.FindAsync(lobby.Id);
            //if (binaryLobby != null)
            //{
            //    if (lobby.EndDateTime != null && binaryLobby.EndDateTime < lobby.EndDateTime)
            //        binaryLobby.EndDateTime = lobby.EndDateTime;
            //    binaryLobby.IsAutoRecreated = lobby.IsAutoRecreated;
            //    binaryLobby.Data = lobby.ToByteArray();
            //    await _ctx.SaveChangesAsync();
            //}
        }

        //public async Task RevertBooking(Session booking)
        //{
        //    booking.IsDeleted = true;

        //    if (booking.BalanceReservedId != null)
        //    {
        //        await _kafkaProducer.BalanceReverted(new BalanceRevertedDto { UserId = booking.UserId, TransactionId = booking.BalanceReservedId, DateTime = _clock.GetNow() });
        //    }
        //}
    }
}


