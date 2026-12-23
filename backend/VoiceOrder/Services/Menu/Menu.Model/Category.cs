using System.ComponentModel.DataAnnotations;

namespace Menu.Model;

public class Category
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}
