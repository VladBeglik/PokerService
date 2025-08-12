using IdentityModel.AspNetCore.OAuth2Introspection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Poker.API.Infrastructure;

public static class IdentityExtensions
{
    public static IServiceCollection AddCustomAuth(this IServiceCollection services, IConfiguration configuration)
    {
        // prevent from mapping "sub" claim to nameidentifier.
        JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

        var identityUrl = configuration.GetConnectionString("Identity");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.Audience = "volga";
                o.Authority = identityUrl;
                o.RequireHttpsMetadata = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false,
                    ClockSkew = new TimeSpan(0, 5, 0)
                };
                o.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = CustomTokenRetriever.FromHeaderAndQueryString(context.Request);
                        if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments($"/api/hubs"))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddSingleton<IAuthorizationPolicyProvider, CustomAuthorizationPolicyProvider>();
        services.AddSingleton<IAuthorizationHandler, EmptyRequirementHandler>();

        return services;
    }


    #region CustomTokenRetriever

    public class CustomTokenRetriever
    {
        internal const string TokenItemsKey = "idsrv4:tokenvalidation:token";
        internal const string SignalRTokenKey = "access_token";

        static Func<HttpRequest, string> AuthHeaderTokenRetriever { get; set; }
        static Func<HttpRequest, string> QueryStringTokenRetriever { get; set; }

        static CustomTokenRetriever()
        {
            AuthHeaderTokenRetriever = TokenRetrieval.FromAuthorizationHeader();
            QueryStringTokenRetriever = TokenRetrieval.FromQueryString();
        }

        public static string? FromHeaderAndQueryString(HttpRequest request)
        {
            var token = AuthHeaderTokenRetriever(request);

            if (!string.IsNullOrEmpty(token))
                return token;

            token = QueryStringTokenRetriever(request);

            if (!string.IsNullOrEmpty(token))
                return token;

            token = request.HttpContext.Items[TokenItemsKey] as string;

            if (!string.IsNullOrEmpty(token))
                return token;

            if (request.Query.TryGetValue(SignalRTokenKey, out var extract))
                token = extract.ToString();

            return token;
        }
    }
    #endregion

    #region CustomAuthorizationPolicyProvider
    public class CustomAuthorizationPolicyProvider : IAuthorizationPolicyProvider
    {
        #region props
        public DefaultAuthorizationPolicyProvider FallbackPolicyProvider { get; }
        #endregion

        #region ctor
        public CustomAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            FallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        }
        #endregion

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireClaim("scope", "volga")
                .Build();

            return Task.FromResult(policy);
        }

        public Task<AuthorizationPolicy?> GetPolicyAsync(string? policyName)
        {
            if (policyName == null || policyName == JwtBearerDefaults.AuthenticationScheme)
            {
                return GetDefaultPolicyAsync()!;
            }

            return FallbackPolicyProvider.GetPolicyAsync(policyName);
        }

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
        {
            return FallbackPolicyProvider.GetFallbackPolicyAsync();
        }
    }

    public class EmptyRequirement : IAuthorizationRequirement
    {
    }

    public class EmptyRequirementHandler : AuthorizationHandler<EmptyRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, EmptyRequirement requirement)
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }
    }
    #endregion
}
