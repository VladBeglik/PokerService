using Kafka.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Poker.App.Infrastructure;
using Poker.App.Users.Models;
using VolgaNamingConvention;

namespace Poker.App.Users.Consumers;
public class VpipUpdatedKafkaConsumer : BaseKafkaConsumerService<VpipUpdatedDto>
{
    #region Ctor
    public VpipUpdatedKafkaConsumer(ILogger<VpipUpdatedKafkaConsumer> logger, IKafkaConsumerWrapper consumerWrapper, IServiceScopeFactory scope) : base(logger, consumerWrapper, scope)
    {
    }
    #endregion

    public override string ConsumerId => Services.POKER_SERVICE;
    public override string TopicName => KafkaTopics.Statistic.VpipUpdated;
}
