namespace Poker.API.Infrastructure;

public static class HttpClientExtensions
{
    public static IServiceCollection AddCustomHttpClient(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddHttpClient();

        services
           .AddScoped<VolgaTokenDelegatingHandler>();

        services
            .AddHttpClient("identity_client", client => client.BaseAddress = new Uri(config.GetConnectionString("Identity")!))
            .CustomConfigurePrimaryHttpMessageHandler();

        services
            .AddHttpClient("balance_user_client", x =>
            {
                x.BaseAddress = new Uri(config.GetConnectionString("Balance")!);
            });
            //.AddHttpMessageHandler<VolgaTokenDelegatingHandler>();

        return services;
    }

    //отключает проверку на валидность https сертификата
    private static IHttpClientBuilder CustomConfigurePrimaryHttpMessageHandler(this IHttpClientBuilder builder)
    {
        builder
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                ClientCertificateOptions = ClientCertificateOption.Manual,
                ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, cetChain, policyErrors) => true
            });

        return builder;
    }

    //private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(IServiceProvider services, HttpRequestMessage request)
    //{
    //    return HttpPolicyExtensions
    //        .HandleTransientHttpError()
    //        .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
    //        .WaitAndRetryAsync(5, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
    //        onRetry: (outcome, timespan, retryAttempt, context) =>
    //        {
    //            services.GetRequiredService<ILogger<HttpClient>>().LogWarning("Delaying request to {path} for {delay}ms, then making retry {retry}", outcome?.Result?.RequestMessage?.RequestUri, timespan.TotalMilliseconds, retryAttempt);
    //        });
    //}
}

public class VolgaTokenDelegatingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccesor;
    public VolgaTokenDelegatingHandler(IHttpContextAccessor httpContextAccesor)
    {
        _httpContextAccesor = httpContextAccesor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var authorizationHeader = _httpContextAccesor.HttpContext?
            .Request.Headers["Authorization"];

        if (!string.IsNullOrEmpty(authorizationHeader))
        {
            request.Headers.Add("Authorization", authorizationHeader.ToString());
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
