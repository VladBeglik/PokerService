namespace Poker.API.Infrastructure;

public static class SeqExtensions
{
    public static ILoggingBuilder AddCustomSeq(this ILoggingBuilder logging, IConfiguration conf)
    {
        var (serverUrl, key) = GetKafkaConf(conf);
        logging.AddSeq(serverUrl, key);
        return logging;
    }

    public static (string? serverUrl, string? key) GetKafkaConf(IConfiguration conf)
    {
        var connStr = conf
            .GetConnectionString("Seq");

        if (connStr == null)
            return (default, default);
        var connParams = connStr
            .Split(';')
            .Select(x => x.Split('='))
            .GroupBy(x => x[0])
            .ToDictionary(k => k.Key, v => v.Select(x => x[1]));

        var serverUrl = connParams["Server"].FirstOrDefault();
        var key = connParams.TryGetValue("key", out var keyValues) ? keyValues.First() : default;

        return (serverUrl, key);
    }
}
