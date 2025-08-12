using Kafka.Infrastructure;
using Poker.App.Infrastructure;

namespace Poker.API.Infrastructure;

public static class KafkaExtensions
{
    public static IServiceCollection AddKafka(this IServiceCollection services, IConfiguration configuration, bool isDev)
    {
        services
            .AddSingleton(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<KafkaWrapper>>();
                var kafkaConf = GetKafkaConf(configuration);

                return new KafkaWrapper(logger, kafkaConf, isDev);
            })
            .AddSingleton<IKafkaProducerWrapper>(sp => sp.GetRequiredService<KafkaWrapper>())
            .AddSingleton<IKafkaConsumerWrapper>(sp => sp.GetRequiredService<KafkaWrapper>())
            .AddSingleton<IKafkaAdminClientWrapper>(sp => sp.GetRequiredService<KafkaWrapper>())
            .AddTransient<IKafkaProducer, KafkaProducer>();

        return services;
    }

    public static KafkaConfig GetKafkaConf(IConfiguration configuration)
    {
        var connParams = configuration
            .GetConnectionString("Kafka")!
            .Split(';')
            .Select(x => x.Split('='))
            .GroupBy(x => x[0])
            .ToDictionary(k => k.Key, v => v.Select(x => x[1]));

        return new KafkaConfig
        {
            BootstrapServers = connParams["BootstrapServers"].First(),
            SchemaRegistryUrl = connParams["SchemaRegistryUrl"].First(),
            CrtLocation = connParams.TryGetValue("CrtLocation", out var ctrs) ? ctrs.First() : null,
            Cloud = connParams.TryGetValue("Cloud", out var clouds) ? clouds.First() : null,
            TopicNamePrefix = connParams.TryGetValue("TopicNamePrefix", out var tnp) ? tnp.First() : null,
            Username = connParams.TryGetValue("Username", out var usernames) ? usernames.First() : null,
            Password = connParams.TryGetValue("Password", out var passwords) ? passwords.First() : null,
        };
    }
}
