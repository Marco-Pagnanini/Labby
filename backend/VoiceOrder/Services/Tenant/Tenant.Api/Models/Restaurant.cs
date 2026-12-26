namespace Tenant.Api.Models;

public class Restaurant
{
    /// <summary>Created by the server. The other services save it as TenantId.</summary>
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>The number the customers call, with the country code: +390710000000.</summary>
    public string PhoneNumber { get; set; } = string.Empty;
}
