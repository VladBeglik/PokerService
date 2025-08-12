using MicroElements.Swashbuckle.NodaTime;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace Poker.API.Infrastructure;

public static class SwaggerExtensions
{
    #region class SwaggerDocumentFilter
    private class SwaggerDocumentFilter : IDocumentFilter
    {
        private readonly string _pathBase;

        public SwaggerDocumentFilter(string pathBase)
        {
            _pathBase = pathBase;
        }
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            swaggerDoc.Servers.Add(new OpenApiServer() { Url = _pathBase });
        }
    }
    #endregion

    public static IServiceCollection AddCustomSwagger(this IServiceCollection services, IConfiguration config, string version = "v1")
    {
        services.AddSwaggerGen(o =>
        {
            o.CustomSchemaIds(type => type.ToString());

            var pathBase = config["PATH_BASE"];

            if (!string.IsNullOrEmpty(pathBase))
            {
                o.DocumentFilter<SwaggerDocumentFilter>(pathBase);
            }

            o.SwaggerDoc(version, new OpenApiInfo
            {
                Title = $"{nameof(Poker)} API",
                Version = version,
                Description = "Default list request: {\"startRow\":0,\"endRow\":10,\"sortModel\":[],\"filterModel\":{}}"
            });
            o.UseInlineDefinitionsForEnums();

            o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    Password = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri($"{config.GetConnectionString("Identity")}/connect/authorize"),
                        //Scopes = new Dictionary<string, string> { { "volga", "volga" } },
                        TokenUrl = new Uri($"{config.GetConnectionString("Identity")}/connect/token"),
                    }
                },
                In = ParameterLocation.Header,
                //Name = "Authorization",
                //Description = "Bearer token_name"
            });

            o.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Id = "Bearer",
                            Type = ReferenceType.SecurityScheme
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header,
                    },
                    new List<string>()
                }
            });

            var xmlFileAPI = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPathAPI = Path.Combine(AppContext.BaseDirectory, xmlFileAPI);
            o.IncludeXmlComments(xmlPathAPI);

            var xmlFileApp = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPathApp = Path.Combine(AppContext.BaseDirectory, xmlFileApp);
            o.IncludeXmlComments(xmlPathApp);
            o.ConfigureForNodaTimeWithSystemTextJson();
        });

        return services;
    }
}
