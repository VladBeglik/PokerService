using Poker.App.Lobbies.Commands;
using Poker.App.Sessions.Commands;
using Poker.App.WaitList.Commands;
using Poker.Domain;

namespace Poker.API.Hubs.Interfaces;

public interface IPokerHub
{
    /// <summary>
    /// Присоединиться к лобби
    /// </summary>
    /// <remarks>Стать зрителем</remarks>
    Task JoinLobby(JoinLobbyCommand r);

    /// <summary>
    /// Покинуть стол
    /// </summary>
    /// <remarks>
    /// Перестать быть зрителем, но в случае, если это игрок за столом,
    /// то игрок не покинет стол
    /// </remarks>
    Task LeaveLobby(LeaveLobbyCommand r);

    /// <summary>
    /// Создать сессию
    /// </summary>
    /// <remarks>
    /// Сесть за стол (перестать быть зрителем)
    /// </remarks>
    void CreateSession(CreateSessionCommand r);

    /// <summary>
    /// Закрыть сессию
    /// </summary>
    /// <remarks>
    /// Встать из-за стола
    /// </remarks>
    void CloseSession(CloseSessionCommand r);

    ///// <summary>
    ///// Ребай стека
    ///// </summary>
    //Task BookReBuy(BookReBuyInCommand r);

    /// <summary>
    /// Сделать ставку
    /// </summary>
    void MakeBet(MakeBetCommand r);

    /// <summary>
    /// Поставить страдл
    /// </summary>
    void MakeStraddle(MakeStraddleCommand r);

    ///// <summary>
    ///// Заплатить биг-блинд для входа в игру
    ///// </summary>
    void PayBigBlind(PayBigBlindCommand bet);

    /// <summary>
    /// Сделать предварительную ставку
    /// </summary>
    void MakePreBet(MakePreBetCommand r);

    ///// <summary>
    ///// Встать из-за стола
    ///// </summary>
    //Task ToLeaveTheTable(ToLeaveTheTableCommand r);

    ///// <summary>
    ///// Отсоеденится от лобби
    ///// </summary>
    //Task DisconnectFromLobby(ToLeaveTheTableCommand r);

    /// <summary>
    /// Восстановить состояние
    /// </summary>
    Task RestoreState(int lobbyId);

    /// <summary>
    /// Встать в очередь WaitList
    /// </summary>
    void AddToWaitList(AddToWaitListCommand r);

    /// <summary>
    /// Выйти из очереди WaitList
    /// </summary>
    void RemoveFromWaitList(RemoveFromWaitListCommand r);

    /// <summary>
    /// Получить игроков в очереди WaitList
    /// </summary>
    Task<List<WaitingUser>?> GetWaitListUsers(GetWaitListUsersCommand r);

    ///// <summary>
    ///// Получить массив id наблюдателей
    ///// </summary>
    //Task<IEnumerable<string>> GetViewerIdsInLobby(GetViewerIdsInLobbyQuery r);

    ///// <summary>
    ///// Запустить раунд
    ///// </summary>
    //Task RunRound(Run1IRoundInitCOmmand runRoundCommand);
}
