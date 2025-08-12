using Confluent.Kafka;
using Google.Protobuf;
using Kafka.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Poker.App.Infrastructure;

public abstract class BaseKafkaConsumerService<T> : BackgroundService where T : class, IMessage<T>, INotification, new()
{
    #region Fields
    readonly ILogger _logger;
    readonly IKafkaConsumerWrapper _consumerWrapper;
    readonly IConsumer<string, T> _consumer;
    readonly IServiceScopeFactory _scope;
    #endregion

    #region Ctor
    public BaseKafkaConsumerService(ILogger logger, IKafkaConsumerWrapper consumerWrapper, IServiceScopeFactory scope)
    {
        _logger = logger;
        _consumerWrapper = consumerWrapper;
        _scope = scope;
        _consumer = _consumerWrapper.CreateConsumer<T>(ConsumerId);
        _logger.LogInformation("{object} kafka consumer started", typeof(T).Name);
    }
    #endregion
    public abstract string ConsumerId { get; }
    public abstract string TopicName { get; }

    protected virtual async Task PreHandle(string key, T notification, CancellationToken ct = default)
    {
        using var scope = _scope.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        await mediator.Publish(notification, ct);
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                _consumer.Subscribe(TopicName);

                await Task.Yield();

                var consumeResult = _consumer.Consume(TimeSpan.FromSeconds(5));
                if (consumeResult is null || consumeResult.IsPartitionEOF) continue;

                try
                {
                    await PreHandle(consumeResult.Message.Key, consumeResult.Message.Value, ct);

                    _consumer.Commit(consumeResult);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while processing message. ConsumeResult {consumeResult}", consumeResult);
                    await Task.Delay(9000, ct);
                }
            }
            catch (ConsumeException ex)
            {
                _logger.LogError("Consume error. Reason {reason}. Error {error}", ex.Error.Reason, ex.Error);
                await Task.Delay(9000, ct);
            }
        }

        _consumer.Close();
    }

    #region Dispose
    public new void Dispose()
    {
        _consumer.Close();
        base.Dispose();
    }
    #endregion
}
