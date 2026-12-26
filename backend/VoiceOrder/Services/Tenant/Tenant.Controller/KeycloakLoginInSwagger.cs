using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tenant.Controller;

/// <summary>
/// Makes the "Authorize" button in Swagger open the Keycloak login page.
/// </summary>
public class KeycloakLoginInSwagger(IConfiguration configuration) : IOpenApiDocumentTransformer
{
    private const string Scheme = "Keycloak";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        // The AppHost passes the Keycloak address through WithReference(keycloak).
        var realm = $"{configuration["services:keycloak:https:0"]}/realms/labby/protocol/openid-connect";

        document.AddComponent<IOpenApiSecurityScheme>(Scheme, new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.OAuth2,
            Flows = new OpenApiOAuthFlows
            {
                AuthorizationCode = new OpenApiOAuthFlow
                {
                    AuthorizationUrl = new Uri($"{realm}/auth"),
                    TokenUrl = new Uri($"{realm}/token"),
                    Scopes = new Dictionary<string, string>()
                }
            }
        });

        document.Security =
        [
            new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(Scheme, document)] = [] }
        ];

        return Task.CompletedTask;
    }
}
