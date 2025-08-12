using Poker.App.Infrastructure;
using Poker.App.Infrastructure.Exceptions;

namespace Poker.API.Hubs;

public class HubResponse<T>
{
    public HubResponse(T? data)
    {
        Success = true;
        Data = data;
    }

    public HubResponse(CustomException ex)
    {
        Success = false;
        ErrMsg = ex.Message;
    }

    public bool Success { get; init; }
    public T? Data { get; init; }

    public string? ErrMsg { get; set; }
}
public class HubResponse
{
    public HubResponse()
    {
        Success = true;
    }

    public HubResponse(CustomException ex)
    {
        Success = false;
        ErrMsg = ex.Message;
    }

    public bool Success { get; init; }

    public string? ErrMsg { get; set; }
}
