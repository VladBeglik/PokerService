using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Bh.GridQueries.GridOps;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Poker.App.Infrastructure;
using Poker.App.WaitList.Models;
using Poker.Domain;

namespace Poker.App.WaitList.Commands;
public class AddToWaitListCommand : IRequest
{
    public int LobbyId { get; set; }
    public string? UserId { get; set; }
    public string? UserLocale { get; set; }
    public string? Auth { get; set; }
}


public class AddToWaitListCommandHandler : IRequestHandler<AddToWaitListCommand>
{
    readonly IClientHub _clientHub;
    readonly ILobbyState _lobbyState;
    readonly IHttpClientFactory _clientFactory;
    readonly IClock _clock;
    readonly ILogger<AddToWaitListCommandHandler> _logger;
    public AddToWaitListCommandHandler(ILobbyState lobbyState, IClock clock, IClientHub clientHub, IHttpClientFactory clientFactory, ILogger<AddToWaitListCommandHandler> logger)
    {
        _lobbyState = lobbyState;
        _clock = clock;
        _clientHub = clientHub;
        _clientFactory = clientFactory;
        _logger = logger;
    }

    public async Task<Unit> Handle(AddToWaitListCommand r, CancellationToken ct)
    {
        var lobby = await _lobbyState.GetLobby(r.LobbyId);

        var players = _lobbyState.GetPlayers(r.LobbyId);

        //сесть в очередь можно только если нет свободных мест
        if (lobby.MaxPlayersCount != players.Count || players.Any(_ => _.UserId == r.UserId))
            return Unit.Value;

        await CheckPlayerBalance(lobby, r);

        var waitingUser = new WaitingUser
        {
            UserId = r.UserId!,
            LobbyId = r.LobbyId,
            StartDateTime = _clock.GetNow(),
        };

        _lobbyState.AddToWaitList(waitingUser);

        await _clientHub.JoinedToWaitList(JoinedToWaitListVm.Map(r.LobbyId, r.UserId!));

        return Unit.Value;
    }

    private async Task CheckPlayerBalance(Lobby lobby, AddToWaitListCommand r)
    {
        var rows = new GetRowsRequestAccount()
        {
            FilterModel = new Dictionary<string, FilterModel>(),
            IgnoreSysBalanceAccountTypes = true,
            QueryType = 0
        };
        rows.FilterModel.Add("clubId", new FilterModel{Filter = lobby.AssociationId.ToString(), Type = "equals", FilterType = "number"});
        rows.FilterModel.Add("userId", new FilterModel{Filter = r.UserId, Type = "equals", FilterType = "text"});

        var httpClient = _clientFactory.CreateClient("balance_user_client");
        httpClient.DefaultRequestHeaders.Add("Authorization", r.Auth);

        var content = new StringContent(JsonConvert.SerializeObject(rows), Encoding.UTF8, "application/json");
        var httpResponse = await httpClient.PostAsync("balance/api/balanceaccounts/personal/getrows", content);
        var json = await httpResponse.Content.ReadAsStringAsync();
        var balanceAccounts = JsonConvert.DeserializeObject<GetRowsResponse<List<BalanceAccountVm>>>(json);
        var balanceAccount = balanceAccounts?.Rows.Where(_ => _.LiteBalance != 0).Sum(_ => _.LiteBalance);
        if (balanceAccount == default || balanceAccount < lobby.BuyInMin)
        {
            throw new LobbyException(r.LobbyId, r.UserId,ExMsg.Lobby.BalanceLessBuyIn(r.UserLocale));
        }
    }
}

public class GetRowsRequestAccount : GetRowsRequest
{
    public bool IgnoreSysBalanceAccountTypes{ get; set; }
    public int QueryType { get; set; }
}
public class BalanceAccountVm
{
    public int Id { get; set; }
    public string CurrencyCode { get; set; }
    public string BalanceAccountTypeName { get; set; }
    public string BalanceAccountTypeName_En { get; set; }
    public decimal Balance { get; set; }
    public decimal LiteBalance { get; set; }
    public int PersonalAccountId { get; set; }
}
