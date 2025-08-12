using NodaTime;
using System;
using System.Collections.Generic;

namespace Poker.Domain;
public class Round
{
    public Guid RoundId { get; set; }
    public int LobbyId { get; set; }
    public Lobby? Lobby { get; set; }
    public RoundPhase Phase { get; set; }
    public HashSet<byte> UsedCards { get; set; } = new();

    public List<byte> TableCards { get; set; } = new List<byte>();
    public List<RoundPlayer> RoundPlayers { get; set; } = new();
    public bool WasStradle { get; set; }
    public List<Blind> Blinds { get; set; } = new(3);

    /// <summary>
    /// Идентификатор текущего хода игроков
    /// </summary>
    /// <remarks>Текущий ход меняется после каждого раунда торгов, а также после каждого рейза игрока</remarks>
    public int CurrMoveId { get; set; }

    public string? CurrMoverUserId { get; set; }

    /// <summary>
    /// Максимальная ставка одного из игроков
    /// </summary>
    /// <remarks>включая обязательные ставки (страдл, ББ)</remarks>
    public decimal MaxFixedBet { get; set; }
    public decimal PreMaxFixedBet { get; set; }
    public LocalDateTime StartDatetime { get; set; }
    public LocalDateTime? EndDatetime { get; set; }

    public decimal Bank { get; set; }

    public List<decimal> Banks { get; set; } = new();
}


public enum RoundPhase
{
    /// <summary>
    /// Инициализация нового раунда
    /// </summary>
    /// <remarks>
    /// 1. Определить игроков которые будут участвовать в данном раунде
    /// 2. Сдвинуть блайды
    /// 3. Обновить стек игрока с учетом обязательных ставок
    /// </remarks>
    Init,
    /// <summary>
    /// Фаза подготовки к игре до начала раунда торгов
    /// </summary>
    /// <remarks>
    /// 1. Выдать карты игрокам
    /// 2. Зафиксировать страдл
    /// </remarks>
    InProc,
    /// <summary>
    /// Фаза раунда торгов
    /// </summary>
    PreFlop,
    /// <summary>
    /// Фаза раунда торгов
    /// </summary>
    Flop,
    /// <summary>
    /// Фаза раунда торгов
    /// </summary>
    Turn,
    /// <summary>
    /// Фаза раунда торгов
    /// </summary>
    River,
    /// <summary>
    /// Фаза завершения раунда (вскрытие карт)
    /// </summary>
    Showdown,

    /// <summary>
    /// Фаза завершения раунда без вскрытия
    /// </summary>
    RoundCompletionWithoutShowdown,
}
