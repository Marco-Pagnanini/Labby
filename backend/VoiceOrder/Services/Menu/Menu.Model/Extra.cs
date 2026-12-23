using System.ComponentModel.DataAnnotations;
using Menu.Model.Enums;

namespace Menu.Model;

/// <summary>
/// Aggiunta a pagamento, valida per tutti i piatti della categoria.
/// </summary>
public class Extra
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(0, 99_999_999.99)]
    public decimal Price { get; set; }
    
    public List<Allergen>? Allergens { get; set; }
    
}
