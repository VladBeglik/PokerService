using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using Microsoft.Extensions.Logging;
using Poker.Domain;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Net.Http;
using System.Text;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.Sessions.Models;
using Poker.App.Lobbies.Commands;

namespace Poker.App.Sessions.Commands;

#region Request model
/// <summary>
/// Создать сессию
/// </summary>
/// <remarks>Данная команда обрабатывается только в очереди запросов!</remarks>
public class CreateSessionCommand : IRequest
{
    public int LobbyId { get; init; }
    public int SeatNumber { get; init; }
    public decimal BuyIn { get; init; }

    public JsonElement RequestBalance { get; init; }

    public string? UserId { get; set; }

    public string? UserLocale { get; set; }

    public string? Auth { get; set; }
}
#endregion

public class CreateSessionCommandHandler : IRequestHandler<CreateSessionCommand>
{
    #region Fields
    readonly IClientHub _clientHub;
    readonly IKafkaProducer _kafkaProducer;
    readonly IClock _clock;
    readonly ILogger<CreateSessionCommandHandler> _logger;
    readonly ILobbyState _lobbyState;
    readonly IMediator _mediator;
    readonly IHttpClientFactory _clientFactory;
    readonly IPokerDbContext _ctx;
    #endregion

    #region Ctor
    public CreateSessionCommandHandler(ILogger<CreateSessionCommandHandler> logger, ILobbyState state, IClientHub clientHub, IClock clock,
        IKafkaProducer kafkaNotificationHandler, IHttpClientFactory clientFactory, ILobbyState lobbyState, IPokerDbContext ctx, IMediator mediator)
    {
        _logger = logger;
        _lobbyState = state;
        _clientHub = clientHub;
        _clock = clock;
        _kafkaProducer = kafkaNotificationHandler;
        _clientFactory = clientFactory;
        _lobbyState = lobbyState;
        _ctx = ctx;
        _mediator = mediator;
    }
    #endregion

    public async Task<Unit> Handle(CreateSessionCommand r, CancellationToken cancellationToken)
    {
        var now = _clock.GetNow();

        var lobby = await _lobbyState.GetLobby(r.LobbyId);

        if (lobby == default)
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Lobby.NotFound(r.UserLocale));
        if (lobby.IsDeleted)
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Lobby.IsClosed(r.UserLocale));

        await ValidateVpip(lobby, r.UserId!, r.UserLocale);

        if (r.BuyIn <= 0 || r.BuyIn < lobby.BuyInMin)
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Lobby.BuyInLessThanMinValue(r.UserLocale));
        if (r.BuyIn > lobby.BuyInMax)
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Lobby.BuyInGreatThanMinValue(r.UserLocale));

        var players = _lobbyState.GetPlayers(r.LobbyId);
        //корректное ли место для посадки
        if (r.SeatNumber > lobby.MaxPlayersCount - 1 || r.SeatNumber < 0)
            throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Lobby.IncorrectSeatNumber(r.UserLocale));

        var player = players.FirstOrDefault(_ => _.UserId == r.UserId);

        if (player != default)
        {
            //игрок не должен сидеть за иным местом
            if (player.SeatNumber != r.SeatNumber)
                throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Player.AttemptToSitOnSeveralSeats(r.UserLocale));
            //Игрок может сидеть только в режиме резервации средств
            if (!player.IsReservation)
                return Unit.Value;
        }
        else
        {
            //если занято другим игроком
            if (players.Any(_ => _.SeatNumber == r.SeatNumber))
                throw new LobbyException(r.LobbyId, r.UserId!, ExMsg.Player.AttemptToTakeATakenSeat(lobby.Id, r.SeatNumber, r.UserLocale));

            player = new Player
            {
                LobbyId = lobby.Id,
                SeatNumber = r.SeatNumber,
                UserId = r.UserId!,
                Stack = r.BuyIn,
                SeatingTime = now,
            };
            players.Add(player);
        }
        _lobbyState.RemoveViewer(r.LobbyId, r.UserId!);


        try
        {
            var session = await BookBalance(r, now);

            player.SessionId = session.Id!;
            player.Stack = session.BalanceReservedAmount;
        }
        catch
        {
            if (!player.IsReservation || player.SeatingTime.PlusMinutes(1) < now)
                players.Remove(player);

            throw;
        }

        player.IsReservation = false;

        await _clientHub.PlayerSatDownAtTable(PlayerVm.Map(player));
        _logger.LogInformation("Player sat down at the table. UserId: {userId}, lobbyId: {lobbyId}", r.UserLocale, r.LobbyId);

        await _kafkaProducer.PlayerHasMovedToLobby(new PlayerHasMovedToLobbyDto
        {
            UserId = r.UserId!,
            LobbyId = r.LobbyId,
            MoveType = PlayerHasMovedToLobbyDto.Types.MoveType.SatAtTheTable,
            DateTime = now
        });
        await _kafkaProducer.LobbyPlayersCountChange(new LobbyPlayersCountChangeDto
        {
            LobbyId = r.LobbyId,
            Count = players.Count
        });
        //await _kafkaProducer.SessionCreated(player.SessionId, r.LobbyId, r.UserId!, lobby.AssociationId, r.BuyIn, now);


        if (_lobbyState.GetCurrentRound(r.LobbyId) == null
            && lobby.PlayersCountForAutoStart != 0
            && lobby.PlayersCountForAutoStart <= players.Count(_ => !_.IsReservation && _.Stack > 0))
        {
            await _mediator.Send(new StartGameCommand { LobbyId = r.LobbyId });
        }

        return Unit.Value;
    }

    public async Task ValidateVpip(Lobby lobby, string userId, string? userLocale)
    {
        if (lobby.MinVPip != 0)
        {
            var userStats = await _ctx.UserAssociations
                .Where(x => x.UserId == userId && x.AssociationId == lobby.AssociationId)
                .FirstOrDefaultAsync();

            if (userStats != null && userStats.VpipPercent < lobby.MinVPip)
                throw new LobbyException(lobby.Id, userId, ExMsg.Lobby.VpipIsAlreadyLowNow(userLocale));
        }
    }

    public async Task<Session> BookBalance(CreateSessionCommand r, LocalDateTime seatingTime)
    {
        //if (r.RequestBalance.TryGetInt("currencyId") != slot.CurrencyId)
        //    throw new CustomException(ExMsg.Session.IncorrectCurrency(_currentUser.Locale));
        //if (r.RequestBalance.TryGetString("userId") != userId)
        //    throw new CustomException(ExMsg.User.AccessDenied);
        //if (r.RequestBalance.TryGetInt("clubId") != slot.CLubId)
        //    throw new CustomException(ExMsg.User.AccessDenied);

        var amount = r.RequestBalance
            .GetProperty("orders")
            .EnumerateArray()
            .Sum(x => decimal.Round(x.GetProperty("amount").GetDecimal(), 2));

        if (amount != r.BuyIn)
            throw new CustomException(ExMsg.Player.AccessDenied(r.UserLocale));

        var httpClient = _clientFactory.CreateClient("balance_user_client");
        httpClient.DefaultRequestHeaders.Add("Authorization", r.Auth);

        using var content = new StringContent(r.RequestBalance.ToString(), Encoding.UTF8, "application/json");

        //using var res = await httpClient.PostAsync("balance/api/TransferFunds/userToGame", content);

        //if (!res.IsSuccessStatusCode)
        //{
        //    try
        //    {
        //        using var err = JsonDocument.Parse(await res.Content.ReadAsStringAsync());

        //        var errMsg = err.RootElement.TryGetProperty("error", out var jsonElement)
        //            ? jsonElement.GetString() ?? "balance error"
        //            : "balance error";

        //        throw new LobbyException(r.LobbyId, r.UserId!, errMsg);
        //    }
        //    catch
        //    {
        //        throw new LobbyException(r.LobbyId, r.UserId!, await res.Content.ReadAsStringAsync());
        //    }
        //}

        var sessionId = Guid.NewGuid().ToString(); //await res.Content.ReadAsStringAsync();

        var session = new Session
        {
            Id = sessionId,
            UserId = r.UserId!,
            BalanceReservedAmount = r.BuyIn,
            SeatNumber = r.SeatNumber,
            LobbyId = r.LobbyId,
            BalanceSurplusAmount = r.BuyIn,
            StartDateTime = seatingTime
        };
        _ctx.Sessions.Add(session);
        await _ctx.SaveChangesAsync();

        return session;
    }
}
