using System;
using NodaTime;
using System.Collections.Generic;

namespace Poker.Domain;

public class Lobby
{
    public int Id { get; set; }
    /// <summary>
    /// Id клуба/союза
    /// </summary>
    public int? AssociationId { get; set; }

    /// <summary>
    /// Максимальное количество игроков
    /// </summary>
    public int MaxPlayersCount { get; set; }

    /// <summary>
    /// Время жизни лобби, часов
    /// </summary>
    public int LifeTime { get; set; }

    /// <summary>
    /// Минимальный фиксированный взнос в больших блайдах
    /// </summary>
    public decimal BuyInMin { get; set; }

    /// <summary>
    /// Максимальный  фиксированный взнос в больших блайдах
    /// </summary>
    public decimal BuyInMax { get; set; }

    /// <summary>
    /// Id игрока, который создал стол
    /// </summary>
    public string CreatorId { get; set; } = null!;

    /// <summary>
    /// Время создания лобби
    /// </summary>
    public LocalDateTime StartDateTime { get; set; }

    /// <summary>
    /// Время окончания лобби
    /// </summary>
    public LocalDateTime? EndDateTime { get; set; }

    /// <summary>
    /// Пирзнак удаленной  лобби
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Автоматически воссоздавать после закрытия лобби (автооткрытие)
    /// </summary>
    public bool IsAutoRecreated { get; set; }

    /// <summary>
    /// Признак Разрешен ли страдл
    /// </summary>
    public bool IsStraddleAllowed { get; set; }

    /// <summary>
    /// Признак Разрешен ли миссисипи страдл
    /// </summary>
    public bool IsMississippiStraddleAllowed { get; set; }

    /// <summary>
    /// Пароль
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Время на ход, сек
    /// </summary>
    public int ActionTime { get; set; }

    /// <summary>
    /// Размер большого блайнда
    /// </summary>
    public decimal BigBlind { get; set; }

    /// <summary>
    /// Процент рейка
    /// </summary>
    public int RakeValue { get; set; }

    /// <summary>
    /// Тип рейка
    /// </summary>
    public RakeType RakeType { get; set; }

    /// <summary>
    /// Размер малого блайнда
    /// </summary>
    public decimal SmallBlind { get; set; }

    /// <summary>
    /// Минимальный коэф неучастия
    /// </summary>
    public int MinVPip { get; set; }

    /// <summary>
    /// Уровень неучастия
    /// </summary>
    public int VPipLevel { get; set; }

    /// <summary>
    /// Порог раздач (опцонально, если VPIPLevel !=0)
    /// </summary>
    public int? HandsThrershold { get; set; }

    /// <summary>
    /// Количество игроков для старта (0 - автостарт выключен, 1-4 - количество игроков)
    /// </summary>
    public int PlayersCountForAutoStart { get; set; }

    /// <summary>
    /// Количество продлений на час (0 - откл)
    /// </summary>
    public int ExtensionsPerHourCount { get; set; }

    /// <summary>
    /// Время, после которого можно покинуть стол, мин
    /// </summary>
    public int Calltime { get; set; }

    /// <summary>
    /// Ограничение по GPS
    /// </summary>
    public bool IsGPSRestriction { get; set; }

    /// <summary>
    /// Ограничение по IP
    /// </summary>
    public bool IsIpRestriction { get; set; }

    /// <summary>
    /// Ограничение по эл. адресу
    /// </summary>
    public bool IsEmailRestriction { get; set; }

    /// <summary>
    /// Ребай по запросу
    /// </summary>
    public bool RebuyOnRequest { get; set; }

    /// <summary>
    /// Количество раздач до закрытия стола
    /// </summary>
    public int RoundsCountBeforeClosing { get; set; }

    /// <summary>
    /// Признак разрешен ли ребай
    /// </summary>
    public bool IsRebuyInAllowed { get; set; }

    public GameTypeSys GameType { get; set; }
}
[Flags]
public enum Straddle
{
    None = 0,
    General = 1 << 0,
    Mississippi = 1 << 1,
    GeneralInTheNextRound = 1 << 2,
    MississippiInTheNextRound = 1 << 3,
}

public enum GameTypeSys
{
    /// <summary>
    /// Не установлено
    /// </summary>
    None = 0,
    /// <summary>
    /// Безлимитный холдем покер
    /// </summary>
    NoLimitHoldem = 1,
    /// <summary>
    /// Омаха
    /// </summary>
    Omaha = 2,
    /// <summary>
    /// Слоты
    /// </summary>
    Slot = 3,
    /// <summary>
    /// Рулетка
    /// </summary>
    Roulette = 4,
    /// <summary>
    /// Русский покер
    /// </summary>
    RussianPoker = 5,

    /// <summary>
    /// Игра касино25
    /// </summary>
    Casino25 = 6,
    /// <summary>
    /// Игра CasinoHoldem
    /// </summary>
    CasinoHoldem = 7,
    /// <summary>
    /// Игра RouletteStudio
    /// </summary>
    RouletteStudio = 8,
    /// <summary>
    /// БК
    /// </summary>
    BetPhoenix = 10
}

/// <summary>
/// Тип рейка
/// </summary>
public enum RakeType
{
    None = 0,
    DealtRake = 1,
    WeightedContributed = 2
}
