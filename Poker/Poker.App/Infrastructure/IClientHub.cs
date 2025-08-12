using DocumentFormat.OpenXml.Drawing;
using Poker.App.Lobbies.Models;
using Poker.App.Sessions.Models;
using Poker.App.WaitList.Models;

namespace Poker.App.Infrastructure;

public interface IClientHub
{
    /// <summary>
    /// Игрок сел за стол
    /// </summary>
    Task PlayerSatDownAtTable(PlayerVm player);

    /// <summary>
    /// Игрок получил карты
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
    /// Раунд окончился
    /// </summary>
    Task RoundComplected(RoundComplectedVm completedRound);

    /// <summary>
    /// Игрок отсоеденился от лобби
    /// </summary>
    Task PlayerLeftTable(int lobbyId, string playerId);

    /// <summary>
    /// Востановить состояние
    /// </summary>
    Task RestoreState(string userId, RestoreLobbyStateVm state);

    /// <summary>
    /// Ход игрока
    /// </summary>
    Task PlayerTurn(PlayerTurnVm vm);

    /// <summary>
    /// Ход игрока
    /// </summary>
    //Task ReBuy(ReBuyStackVm reBuyStack);

    /// <summary>
    /// Раунд начат
    /// </summary>
    Task RoundInitialized(RoundInitializedVm r);

    /// <summary>
    /// Лобби скоро закроется
    /// </summary>
    Task LobbyWillBeClosed(int lobbyId, int afterNRound);

    /// <summary>
    /// Лобби закрыто
    /// </summary>
    Task LobbyClosed(int lobbyId);

    Task Exception(int lobbyId, string userId, string errMsg);
    Task Exception(int lobbyId, string errMsg);

    /// <summary>
    /// Подошла резервация игрока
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
    /// Предварительные страдлы сменились
    /// </summary>
    Task ChangeNextRoundStraddles(ChangePrevStraddlesVm vm);
}
