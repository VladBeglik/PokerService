using MediatR;
using MediatR.Pipeline;
using System.Diagnostics;
using System.Reflection;

namespace Poker.API.Infrastructure;

public static class MediatrExtensions
{
    public static IServiceCollection AddCustomMediatr(this IServiceCollection services, Assembly applicationAssemply)
    {
        services.AddMediatR(applicationAssemply);
        //services.AddTransient(typeof(IRequestPreProcessor<>), typeof(RequestLogger<>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestPerformanceBehaviour<,>));

        return services;
    }
}

#region IDontLogMediatrPayload
/// <summary>
/// Необходимо пользоваться интерефейсом в случае, если накладные расходы на логирование содержимого запроса слишком большие
/// </summary>
public interface IDontLogMediatrPayload
{

}
#endregion

#region RequestPerformanceBehaviour
public class RequestPerformanceBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly Stopwatch _timer;
    private readonly ILogger<TRequest> _logger;

    public RequestPerformanceBehaviour(ILogger<TRequest> logger)
    {
        _timer = new Stopwatch();
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        _timer.Start();

        var response = await next();

        _timer.Stop();

        if (_timer.ElapsedMilliseconds > 400)
        {
            var name = typeof(TRequest).Name;

            // TODO: Add User Details
            if (request is IDontLogMediatrPayload)
            {
                _logger.LogWarning("Long Running Request: {Name} ({ElapsedMilliseconds} milliseconds)",
                    name, _timer.ElapsedMilliseconds);
            }
            else
            {
                _logger.LogWarning("Long Running Request: {Name} ({ElapsedMilliseconds} milliseconds) {@Request}",
                    name, _timer.ElapsedMilliseconds, request);
            }
        }

        return response;
    }
}
#endregion

#region RequestLogger
public class RequestLogger<TRequest> : IRequestPreProcessor<TRequest> where TRequest : notnull
{
    private readonly ILogger _logger;

    public RequestLogger(ILogger<TRequest> logger)
    {
        _logger = logger;
    }

    public Task Process(TRequest request, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;

        if (request is IDontLogMediatrPayload)
        {
            _logger.LogInformation("Request: {Name}", name);
        }
        else
        {
            _logger.LogInformation("Request: {Name} {@Request}", name, request);
        }

        return Task.CompletedTask;
    }
}
#endregion
