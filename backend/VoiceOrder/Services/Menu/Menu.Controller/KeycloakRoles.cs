using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace Menu.Controller;

/// <summary>
/// Copies the "menu-api" roles from the Keycloak token to where [Authorize(Roles = ...)] looks for them.
/// </summary>
public class KeycloakRoles : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal user)
    {
        var access = user.FindFirstValue("resource_access");

        if (access is null || user.HasClaim(claim => claim.Type == ClaimTypes.Role))
            return Task.FromResult(user);

        using var json = JsonDocument.Parse(access);

        if (json.RootElement.TryGetProperty("menu-api", out var menuApi))
        {
            var roles = menuApi.GetProperty("roles").EnumerateArray()
                .Select(role => new Claim(ClaimTypes.Role, role.GetString()!));
            user.AddIdentity(new ClaimsIdentity(roles));
        }

        return Task.FromResult(user);
    }
}
