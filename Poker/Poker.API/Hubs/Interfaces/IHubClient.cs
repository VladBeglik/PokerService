using Poker.App.Lobbies.Models;
using Poker.App.NoLImitHoldem.Models;
using Poker.App.Sessions.Models;
using Poker.App.WaitList.Commands;
using Poker.App.WaitList.Models;

namespace Poker.API.Hubs.Interfaces;

public interface IHubClient
{
    /// <summary>
    /// Игрок присоеденился к лобби
    /// </summary>
    /// <remarks>
    /// Отправляется только конкретному игроку
    /// </remarks>
    Task PlayerJoined();

    /// <summary>
    /// Игрок сел за стол
    /// </summary>
    Task PlayerSatDownAtTable(PlayerVm player);

    /// <summary>
    /// Раун инициализирован
    /// </summary>
    Task RoundInitialized(RoundInitializedVm r);

    /// <summary>
    /// Даны карты
    /// </summary>
    Task PlayerGivenCards(PlayerGivenCardsVm cardGr);

    /// <summary>
    /// Выданы карты на стол
    /// </summary>
    Task CardsGivenOnTable(TableGivenCardsVm vm);

    /// <summary>
    /// Сделана ставка
    /// </summary>
    Task BetMade(BetMadeVm vm);

    /// <summary>
    /// Предварительные страдлы сменились
    /// </summary>
    Task ChangeNextRoundStraddles(ChangePrevStraddlesVm vm);

    /// <summary>
    /// Раунд окончился
    /// </summary>
    Task RoundComplected(RoundComplectedVm vm);

    /// <summary>
    /// Игрок отсоеденился от лобби
    /// </summary>
    Task PlayerLeftTable(string playerId);

    /// <summary>
    /// Востановить состояние
    /// </summary>
    Task RestoreState(RestoreLobbyStateVm state);

    /// <summary>
    /// Ход игрока
    /// </summary>
    Task PlayerTurn(PlayerTurnVm vm);

    /// <summary>
    /// Пополнен стек игрока
    /// </summary>
    //Task ReBuy(ReBuyStackVm reBuyStack);

    /// <summary>
    /// Событие завершения лобби
    /// </summary>
    Task LobbyWillBeClosed(LobbyClosedVm lobbyClosed);

    /// <summary>
    /// Прошла резервация места для игрока
    /// </summary>
    Task SeatReserved(int lobbyId, string userId, int seatNumber);

    /// <summary>
    /// Резервация игрока отозвана
    /// </summary>
    Task SeatReservationReverted(int lobbyId, string userId, int seatNumber);

    /// <summary>
    /// Игрок присоеденился к очереди WaitList
    /// </summary>
    Task JoinedToWaitList(JoinedToWaitListVm vm);

    /// <summary>
    /// Игрок вышел из очереди WaitList
    /// </summary>
    Task LeftFromWaitList(LeftFromWaitList vm);


    /// <summary>
    /// Исключение
    /// </summary>
    Task Exception(int lobbyId, string msg);
}
