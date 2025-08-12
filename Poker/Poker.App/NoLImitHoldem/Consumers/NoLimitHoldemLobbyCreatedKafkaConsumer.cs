using Kafka.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using VolgaNamingConvention;

namespace Poker.App.NoLImitHoldem.Consumers;

public class NoLimitHoldemLobbyCreatedKafkaConsumer : BaseKafkaConsumerService<NoLimitHoldemLobbyDto>
{
    #region Ctor
    public NoLimitHoldemLobbyCreatedKafkaConsumer(ILogger<NoLimitHoldemLobbyCreatedKafkaConsumer> logger, IKafkaConsumerWrapper consumerWrapper, IServiceScopeFactory scope) : base(logger, consumerWrapper, scope)
    {

    }
    #endregion

    public override string ConsumerId => Services.POKER_SERVICE;

    public override string TopicName => KafkaTopics.NoLimitHoldemLobby.Created;
}
