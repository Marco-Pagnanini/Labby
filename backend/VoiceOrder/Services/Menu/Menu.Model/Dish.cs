using System.ComponentModel.DataAnnotations;
using Menu.Model.Enums;

namespace Menu.Model;

public class Dish
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, 99_999_999.99)]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;
    public List<string> Ingredients { get; set; } = [];
    public List<Allergen>? Allergens { get; set; }
}
