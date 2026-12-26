using System.Security.Claims;
using Menu.Application.Abstractions;

namespace Menu.Controller;

/// <summary>
/// Finds the restaurant of the call. An owner has it in the Keycloak token.
/// The voice agent works for every restaurant, so it writes it in a header: from anyone else the header is ignored.
/// </summary>
public class CurrentTenant(IHttpContextAccessor httpContext) : ICurrentTenant
{
    public const string Header = "X-Tenant-Id";

    public Guid Id => Find() ?? throw new InvalidOperationException("This call has no restaurant.");

    public Guid? Find()
    {
        if (httpContext.HttpContext is not { } context)
            return null;

        // "azp" is the client that asked Keycloak for the token. Only the voice agent has the secret to be "voice-agent".
        var tenant = context.User.FindFirstValue("azp") == "voice-agent"
            ? context.Request.Headers[Header].ToString()
            : context.User.FindFirstValue("tenant_id");

        return Guid.TryParse(tenant, out var id) && id != Guid.Empty ? id : null;
    }
}
