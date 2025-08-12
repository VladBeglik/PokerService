using Kafka.Infrastructure;
using Poker.App.System.Models;

namespace Poker.App.System.Notifications;

public class ServiceActivityKafkaProducerHandler : INotificationHandler<ServiceActivityDto>
{
    #region Fields
    readonly IKafkaProducerWrapper _wrapper;
    const string SERVICE_ACTIVITY_TOPIC = "volga-service-activity-general";
    #endregion

    #region Ctor
    public ServiceActivityKafkaProducerHandler(IKafkaProducerWrapper wrapper)
    {
        _wrapper = wrapper;
    }
    #endregion

    public async Task Handle(ServiceActivityDto n, CancellationToken ct)
    {
        await _wrapper.Publish(SERVICE_ACTIVITY_TOPIC, n.ServiceName, n);
    }
}
