using Menu.Model.Enums;

namespace Menu.Model;

/// <summary>
/// Aggiunta a pagamento, valida per tutti i piatti della categoria.
/// </summary>
public class Extra
{
    public Guid Id { get; set; }

    /// <summary>The restaurant: the Id that Tenant gave to it. The server writes it, never the caller.</summary>
    public Guid TenantId { get; set; }

    public Guid CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }
    
    public List<Allergen>? Allergens { get; set; }
    
}
