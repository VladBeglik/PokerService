using Kafka.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using Poker.App.Omaha.Models;
using VolgaNamingConvention;

namespace Poker.App.Omaha.Consumers;

public class OmahaLobbyCreatedKafkaConsumer : BaseKafkaConsumerService<OmahaLobbyDto>
{
    #region Ctor
    public OmahaLobbyCreatedKafkaConsumer(ILogger<OmahaLobbyCreatedKafkaConsumer> logger, IKafkaConsumerWrapper consumerWrapper, IServiceScopeFactory scope) : base(logger, consumerWrapper, scope)
    {

    }
    #endregion

    public override string ConsumerId => Services.POKER_SERVICE;

    public override string TopicName => KafkaTopics.OmahaLobby.Created;
}
