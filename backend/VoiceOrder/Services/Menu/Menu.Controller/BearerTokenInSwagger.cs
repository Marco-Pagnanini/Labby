using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Menu.Controller;

/// <summary>
/// Adds the "Authorize" button to Swagger, so that every call carries the pasted token.
/// </summary>
public class BearerTokenInSwagger : IOpenApiDocumentTransformer
{
    private const string Scheme = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.AddComponent<IOpenApiSecurityScheme>(Scheme, new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Paste the access token from Keycloak, without the word Bearer."
        });

        document.Security =
        [
            new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(Scheme, document)] = [] }
        ];

        return Task.CompletedTask;
    }
}
