using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Authorization;
using NodaTime;
using Poker.API.Hubs;
using Poker.API.Hubs.Notifications;
using Poker.API.Infrastructure;
using Poker.API.Infrastructure.Filters;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Infrastructure;
using Poker.App.NoLImitHoldem.Consumers;
using Poker.App.Users.Consumers;
using System.Reflection;
using Poker.App.Omaha.Consumers;

var appAssembly = typeof(RangesGenerator).GetTypeInfo().Assembly;

var builder = WebApplication.CreateBuilder(args);

builder.Logging
    .AddSimpleConsole(o =>
    {
        o.TimestampFormat = "HH:mm:ss ";
        o.UseUtcTimestamp = true;
    })
    .AddCustomSeq(builder.Configuration);


builder.Services
    .AddCustomHttpClient(builder.Configuration)
    .AddCustomSwagger(builder.Configuration)
    .AddCustomSignalR()
    .AddCustomAuth(builder.Configuration)
    .AddCustomAudit(builder.Configuration, appAssembly)
    .AddAuthorization()
    .AddCustomMediatr(appAssembly)
    .AddSingleton<IClock>(sp => SystemClock.Instance)
    .AddKafka(builder.Configuration, builder.Environment.IsDevelopment())
    .AddProjectDbContexts(builder.Configuration)
    .AddAutoMapper(appAssembly)
    .AddHttpContextAccessor()
    .AddCustomCors();

builder.Services
    .AddControllers(o =>
    {
        if (!builder.Environment.IsDevelopment())
            o.Filters.Add(new AuthorizeFilter());

        o.Filters.Add<ModelBindingErrorFilter>();
        o.Filters.Add<OperationCancelledExceptionFilter>();
        o.Filters.Add<CustomExceptionFilter>();
    })
    //.AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining(typeof(CreateNLHLobbyCommandValidator)))
    .AddCustomJsonOptions(builder.Environment);


builder.Services
    .AddSingleton<ILobbyQueue, LobbyQueue>()
    .AddScoped<ICurrentUserService, CurrentUserService>()
    .AddTransient<IClientHub, PokerClientHub>()
    //.AddSingleton<IApiMethodMetadataProvider, ApiMethodMetadataService>()
    .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
    .AddSingleton<ILobbyState, LobbyState>();

if (!builder.Environment.IsDevelopment())
{
    builder.Services
        //.AddHostedService<LobbyRemovalHostedService>()
        ////.AddHostedService<BalanceReservedKafkaConsumerService>()
        .AddHostedService<NoLimitHoldemLobbyCreatedKafkaConsumer>()
        .AddHostedService<OmahaLobbyCreatedKafkaConsumer>()
        //.AddHostedService<NoLimitHoldemLobbyUpdatedKafkaConsumer>()
        .AddHostedService<VpipUpdatedKafkaConsumer>()
        //.AddHostedService<RebuyOnRequesrKafkaConsumerService>()
        .AddHostedService<UserPermissionsUpdatedConsumer>();
}


builder.Services
    .Configure<ForwardedHeadersOptions>(o =>
    {
        o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        o.RequireHeaderSymmetry = false;

        o.KnownNetworks.Clear();
        o.KnownProxies.Clear();
    });


var pathBase = builder.Configuration["PATH_BASE"];

var app = builder.Build();
app.Lifetime.ApplicationStarted.Register(app.CloseOldActiveSessions);

if (!builder.Environment.IsDevelopment())
{
    app.Lifetime.ApplicationStarted.Register(app.DatabaseMigrate);

    app.Lifetime.ApplicationStopping.Register(app.OnApplicationStopped);
}


app.MapControllers();
app.UseForwardedHeaders();

if (!string.IsNullOrEmpty(pathBase))
    app.UsePathBase(pathBase);


if (builder.Environment.IsProduction())
{
    //app.UseHsts();
}
else
{
    if (builder.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }

    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint($"{pathBase}/swagger/v1/swagger.json", $"{nameof(Poker)} API V1");
        o.InjectStylesheet($"{pathBase}/swagger-ui/SwaggerDark.css");
        o.OAuthClientId("ro-1");

    }).UseCors(CorsPolicy.DEFAULT);
}



app.UseStaticFiles();

app.UseRouting();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();


app.Use(async (context, next) =>
{
    context.Request.EnableBuffering();
    await next();
});

app.UseCustomAudit();

app.MapHub<PokerHub>("api/hubs/general", o =>
{
    o.Transports = HttpTransportType.WebSockets | HttpTransportType.LongPolling;
}).RequireCors(CorsPolicy.SIGNALR);

app
    .MapControllers()
    .RequireCors(CorsPolicy.DEFAULT);

app.Run();
