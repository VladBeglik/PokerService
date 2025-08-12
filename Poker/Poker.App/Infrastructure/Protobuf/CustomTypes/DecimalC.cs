namespace Poker.App.Infrastructure.Protobuf.CustomTypes;

public partial class DecimalC
{
    private const decimal NanoFactor = 1_000_000_000;
    public DecimalC(long units, int nanos)
    {
        Units = units;
        Nanos = nanos;
    }

    public static implicit operator decimal(DecimalC grpcDecimal)
    {
        return grpcDecimal.Units + grpcDecimal.Nanos / NanoFactor;
    }

    public static implicit operator DecimalC(decimal value)
    {
        var units = decimal.ToInt64(value);
        var nanos = decimal.ToInt32((value - units) * NanoFactor);
        return new DecimalC(units, nanos);
    }
}
