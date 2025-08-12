namespace Poker.App.Infrastructure;

public static class NodaTimeExtensions
{
    private readonly static DateTimeZone _defaultDateTimeZone = DateTimeZoneProviders.Tzdb.GetSystemDefault();

    public static LocalDateTime GetNow(this IClock clock)
    {
        return clock.GetCurrentInstant().InUtc().LocalDateTime;
    }

    public static LocalDate GetToday(this IClock clock)
    {
        return clock.GetCurrentInstant().InZone(_defaultDateTimeZone).Date;
    }
}
