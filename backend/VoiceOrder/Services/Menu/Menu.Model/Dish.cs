using Menu.Model.Enums;

namespace Menu.Model;

public class Dish
{
    public Guid Id { get; set; }

    /// <summary>The restaurant: the Id that Tenant gave to it. The server writes it, never the caller.</summary>
    public Guid TenantId { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;
    public List<string> Ingredients { get; set; } = [];
    public List<Allergen>? Allergens { get; set; }
}
