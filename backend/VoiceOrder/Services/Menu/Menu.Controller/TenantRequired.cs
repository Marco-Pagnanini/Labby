using Microsoft.AspNetCore.Authorization;

namespace Menu.Controller;

/// <summary>Refuses with 403 every call without a restaurant.</summary>
public class TenantRequired : IAuthorizationRequirement;

public class TenantRequiredHandler(CurrentTenant currentTenant) : AuthorizationHandler<TenantRequired>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, TenantRequired requirement)
    {
        if (currentTenant.Find() is not null)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
