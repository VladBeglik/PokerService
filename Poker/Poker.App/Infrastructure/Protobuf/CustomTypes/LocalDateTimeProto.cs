namespace Poker.App.Infrastructure.Protobuf.CustomTypes;

public partial class LocalDateTimeC
{
    public static implicit operator LocalDateTime(LocalDateTimeC localDateTimeProto)
    {
        if (localDateTimeProto?.Timestamp == null)
            return default;
        return LocalDateTime.FromDateTime(localDateTimeProto.Timestamp.ToDateTime());
    }

    public static implicit operator LocalDateTime?(LocalDateTimeC localDateTimeProto)
    {
        if (localDateTimeProto?.Timestamp == null)
            return null;
        return LocalDateTime.FromDateTime(localDateTimeProto.Timestamp.ToDateTime());
    }

    public static implicit operator LocalDateTimeC(LocalDateTime value)
    {
        return new LocalDateTimeC
        {
            Timestamp = Google.Protobuf.WellKnownTypes.Timestamp
                .FromDateTime(value.InUtc().ToDateTimeUtc())
        };
    }
    public static implicit operator LocalDateTimeC(LocalDateTime? value)
    {
        if (value == null)
            return new LocalDateTimeC();

        return new LocalDateTimeC
        {
            Timestamp = Google.Protobuf.WellKnownTypes.Timestamp
                .FromDateTime(value.Value.InUtc().ToDateTimeUtc())
        };
    }
}
