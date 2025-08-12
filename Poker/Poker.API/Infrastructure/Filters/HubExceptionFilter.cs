using Microsoft.AspNetCore.SignalR;
using Poker.API.Hubs;
using Poker.App.Infrastructure;
using Poker.App.Infrastructure.Exceptions;

namespace Poker.API.Infrastructure.Filters;

public class HubExceptionFilter : IHubFilter
{
    readonly ILogger<HubExceptionFilter> _logger;
    public HubExceptionFilter(ILogger<HubExceptionFilter> logger)
    {
        _logger = logger;
    }
    public async ValueTask<object?> InvokeMethodAsync(HubInvocationContext invocationContext, Func<HubInvocationContext, ValueTask<object?>> next)
    {
        var isTask = invocationContext.HubMethod.ReturnType == typeof(Task);
        try
        {
            if (isTask)
            {
                await next(invocationContext);
                return new HubResponse();
            }
            else
            {

                return new HubResponse<object?>(
                    await next(invocationContext)
                    );
            }
        }
        catch (CustomException ex)
        {
            _logger.LogError("Hub invocation error: {@0}", ex);
#if DEBUG
            throw;
#else
            return new HubResponse(ex);
#endif
        }
        catch
        {
            throw;
        }
    }
}
