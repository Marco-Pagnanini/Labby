using Menu.Model;
using Menu.Model.Enums;
using Microsoft.EntityFrameworkCore;

namespace Menu.Infrastructure.Data;

/// <summary>
/// A small pizzeria menu, to have something to work with on a new computer.
/// </summary>
public static class SampleMenu
{
    /// <summary>Adds the sample menu, but only if there are no categories yet.</summary>
    public static async Task AddIfEmptyAsync(MenuDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Categories.AnyAsync(cancellationToken))
            return;

        var pizze = new Category { Id = Guid.NewGuid(), Name = "Pizze" };
        var fritti = new Category { Id = Guid.NewGuid(), Name = "Fritti" };
        var dolci = new Category { Id = Guid.NewGuid(), Name = "Dolci" };
        var bevande = new Category { Id = Guid.NewGuid(), Name = "Bevande" };

        db.Categories.AddRange(pizze, fritti, dolci, bevande);

        db.Dishes.AddRange(
            Dish(pizze, "Margherita", 6.50m, ["pomodoro", "mozzarella", "basilico"], [Allergen.Gluten, Allergen.Milk]),
            Dish(pizze, "Marinara", 5.50m, ["pomodoro", "aglio", "origano"], [Allergen.Gluten]),
            Dish(pizze, "Diavola", 8.00m, ["pomodoro", "mozzarella", "salame piccante"], [Allergen.Gluten, Allergen.Milk]),
            Dish(pizze, "Tonno e cipolla", 8.50m, ["pomodoro", "mozzarella", "tonno", "cipolla"], [Allergen.Gluten, Allergen.Milk, Allergen.Fish]),
            // Allergens not declared: the voice agent must say so instead of guessing.
            Dish(pizze, "Pizza del giorno", 9.00m, [], null),
            Dish(fritti, "Patatine fritte", 3.50m, ["patate"], []),
            Dish(fritti, "Supplì", 2.00m, ["riso", "pomodoro", "mozzarella"], [Allergen.Gluten, Allergen.Milk, Allergen.Eggs]),
            Dish(dolci, "Tiramisù", 4.50m, ["mascarpone", "savoiardi", "caffè"], [Allergen.Gluten, Allergen.Milk, Allergen.Eggs]),
            // Out of stock.
            Dish(dolci, "Panna cotta", 4.00m, ["panna", "frutti di bosco"], [Allergen.Milk], isAvailable: false),
            Dish(bevande, "Acqua naturale", 1.50m, [], []),
            Dish(bevande, "Birra media", 4.50m, [], [Allergen.Gluten]));

        db.Extras.AddRange(
            Extra(pizze, "Mozzarella di bufala", 2.00m, [Allergen.Milk]),
            Extra(pizze, "Prosciutto crudo", 2.00m, []),
            Extra(fritti, "Maionese", 0.50m, [Allergen.Eggs]));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static Dish Dish(Category category, string name, decimal price, List<string> ingredients, List<Allergen>? allergens, bool isAvailable = true) =>
        new() { CategoryId = category.Id, Name = name, Price = price, Ingredients = ingredients, Allergens = allergens, IsAvailable = isAvailable };

    private static Extra Extra(Category category, string name, decimal price, List<Allergen>? allergens) =>
        new() { CategoryId = category.Id, Name = name, Price = price, Allergens = allergens };
}
