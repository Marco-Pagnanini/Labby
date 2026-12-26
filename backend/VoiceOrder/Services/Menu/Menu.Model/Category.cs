namespace Menu.Model;

public class Category
{
    public Guid Id { get; set; }

    /// <summary>The restaurant: the Id that Tenant gave to it. The server writes it, never the caller.</summary>
    public Guid TenantId { get; set; }

    public string Name { get; set; } = string.Empty;
}
