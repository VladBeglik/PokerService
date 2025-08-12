using Poker.Domain;

namespace Poker.App.Infrastructure;

public static class ExMsg
{
    public const string RU = "RU";

    public static string AccessDenied(string? locale = default) => locale switch
    {
        RU => "Стол не найден",
        _ => "Table is not found"
    };

    public static class Lobby
    {
        public static string InvalidPassword(string? locale = default) => locale switch
        {
            RU => "Неправильный пароль",
            _ => "Invalid password"
        };

        public static string BalanceErr(string? locale = default) => locale switch
        {
            RU => "Ошибка списания баланса",
            _ => "Balance err"
        };

        public static string GameOn(string? locale = default) => locale switch
        {
            RU => "Игра идет",
            _ => "Game on"
        };

        public static string AutoStartOn(string? locale = default) => locale switch
        {
            RU => "Автостарт включен",
            _ => "AutoStart on"
        };

        public static string AutoStartOff(string? locale = default) => locale switch
        {
            RU => "Автостарт выключен",
            _ => "AutoStart off"
        };

        public static string RebuyInOff(string? locale = default) => locale switch
        {
            RU => "Пополнение отключено",
            _ => "Rebuy-in is off"
        };

        public static string NotFound(string? locale = default) => locale switch
        {
            RU => "Стол не найден",
            _ => "Table is not found"
        };

        public static string IsClosed(string? locale = default) => locale switch
        {
            RU => "Стол закрыт",
            _ => "Table is closed"
        };

        public static string IncorrectSeatNumber(string? locale = default) => locale switch
        {
            RU => "В столе нет данного места",
            _ => "The table has not the seat number"
        };

        public static string BuyInLessThanMinValue(string? locale = default) => locale switch
        {
            RU => "Значение buy-in меньше допустимого",
            _ => "Buy-in less than min buy-in"
        };

        public static string BalanceLessBuyIn(string? locale = default) => locale switch
        {
            RU => "Баланс меньше минимального buy-in",
            _ => "Balance less than the minimum buy-in"
        };

        public static string BuyInGreatThanMinValue(string? locale = default) => locale switch
        {
            RU => "Значение buy-in больше допустимого",
            _ => "Buy-in great than max buy-in"
        };

        public static string VpipIsAlreadyLowNow(string? locale = default) => locale switch
        {
            RU => "VPIP ниже допустимого порога",
            _ => "VPIP is already low now"
        };

        public static string RebookingRebuy(string? locale = default) => locale switch
        {
            RU => "re-booking rebuy",
            _ => "попытка повторного бронирования rebuy"
        };
    }

    public static class Round
    {
        public static string NotFound(string? locale = default) => locale switch
        {
            RU => "За данным столом не происходило раздач",
            _ => "There were no hands at this table"
        };
    }

    public static class RoundOfBetting
    {
        public static string ArgumentException(string? locale = default) => locale switch
        {
            _ => "one of the arguments provided to a method is not valid"
        };

        public static string NotFound(string? locale = default) => locale switch
        {
            RU => "Сейчас не раунд торгов",
            _ => "It isn't a round of betting right now"
        };

        public static string YourMoveNowNotPreliminary(string? locale = default) => locale switch
        {
            RU => "Сейчас ваш ход не предварительный",
            _ => "Your move now not use preliminary"
        };

        public static string BetWasAccepted(string? locale = default) => locale switch
        {
            RU => "Ставка была уже принята",
            _ => "Bet already accepted"
        };

        public static string IncorrectActionType(PlayerActionType playerActionType, string? locale = default) =>
            locale switch
            {
                _ => $"Incorrect PlayerActionType ({playerActionType})"
            };

        public static string AnotherPlayerMove(string? locale = default) => locale switch
        {
            RU => $"Ход другого игрока",
            _ => "Another player's move"
        };

        public static string BetOverStack(string? locale = default) => locale switch
        {
            RU => $"Ставка больше стека",
            _ => "Bet over Stack"
        };
    }

    public static class Player
    {
        public const string Unauthorized = "Unauthorized";

        public static string SeatsAreTaken(string? locale = default) => locale switch
        {
            RU => "Все места заняты",
            _ => "Everybody seats are Taken"
        };

        public static string AccessDenied(string? locale = default) => locale switch
        {
            RU => "Доступ запрещен",
            _ => "Access denied"
        };

        public static string CalltimeIsNotLettingToLeave(int calltime, int calltimeSurplus,
            string? locale = default) => locale switch
            {
                RU =>
                        $"За столом включена функция call-time <{calltime} мин>. Игроки в выигрыше смогут покинуть стол после окончания времени call-time или в случае потери выигрыша. В случае перехода в лобби, ваша сессия за столом будет продолжена, с автоматическим списанием блайндов в позициях SB/BB/ До окончания call-time <{calltimeSurplus} мин>",
                _ =>
                        $"The table has a call-time <{calltime} min> option. Winning players can leave the table after call-time ends or in case of loss stack. In case of loss stack, your session will be continue with auto call SB/BB while call-time ends <{calltimeSurplus} min>",
            };

        public static string IpRestrictionCheckFailed(string? ip, string? locale = default) => locale switch
        {
            RU => $"не пройдена проверка ограничения IP ({ip})",
            _ => $"IP restriction check failed ({ip})"
        };

        public static string NotFound(string? locale = default) => locale switch
        {
            RU => "Игрок не найден",
            _ => "Player not found"
        };

        public static string IsLeaveToTable(string? locale = default) => locale switch
        {
            RU => "Вы покинули стол",
            _ => "You are leave to the table"
        };

        /// <summary>
        /// попытка сесть на несколько мест
        /// </summary>
        public static string AttemptToSitOnSeveralSeats(string? locale = default) => locale switch
        {
            RU => "попытка сесть на несколько мест",
            _ => "Trying to sit on several seats"
        };

        /// <summary>
        /// Попытка сесть на занятое место
        /// </summary>
        public static string AttemptToTakeATakenSeat(int lobbyId, int seatNumber, string? locale = default) =>
            locale switch
            {
                RU => $"Попытка сесть на занятое место. LobbyId {lobbyId}, seatNumber: {seatNumber}",
                _ => $"attempt to take a taken seat. LobbyId {lobbyId}, seatNumber: {seatNumber}"
            };
    }
}

