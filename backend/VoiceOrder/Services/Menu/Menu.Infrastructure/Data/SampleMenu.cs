using Menu.Application.Abstractions;
using Menu.Model;
using Menu.Model.Enums;
using Microsoft.EntityFrameworkCore;

namespace Menu.Infrastructure.Data;

/// <summary>
/// The menus of the two sample restaurants of Tenant, to have something to work with on a new computer.
/// </summary>
public static class SampleMenu
{
    // The same Ids as SampleRestaurants in Tenant.
    public static readonly Guid DaMario = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DaLuigi = Guid.Parse("22222222-2222-2222-2222-222222222222");

    /// <summary>Adds the two sample menus. A restaurant that already has categories is not changed.</summary>
    public static async Task AddIfEmptyAsync(DbContextOptions<MenuDbContext> options, CancellationToken cancellationToken = default)
    {
        await AddIfEmptyAsync(options, DaMario, AddMenuOfDaMario, cancellationToken);
        await AddIfEmptyAsync(options, DaLuigi, AddMenuOfDaLuigi, cancellationToken);
    }

    // At startup there is no call, so here we say which restaurant it is.
    private static async Task AddIfEmptyAsync(
        DbContextOptions<MenuDbContext> options, Guid tenantId, Action<MenuDbContext> addMenu, CancellationToken cancellationToken)
    {
        await using var db = new MenuDbContext(options, new SampleTenant(tenantId));

        if (await db.Categories.AnyAsync(cancellationToken))
            return;

        addMenu(db);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void AddMenuOfDaMario(MenuDbContext db)
    {
        var pizze = Category(DaMario, "Pizze");
        var fritti = Category(DaMario, "Fritti");
        var dolci = Category(DaMario, "Dolci");
        var bevande = Category(DaMario, "Bevande");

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
    }

    private static void AddMenuOfDaLuigi(MenuDbContext db)
    {
        var pizze = Category(DaLuigi, "Pizze");

        db.Categories.Add(pizze);

        // The same name as at Da Mario, with another price: two different dishes.
        db.Dishes.AddRange(
            Dish(pizze, "Margherita", 7.00m, ["pomodoro", "mozzarella", "basilico"], [Allergen.Gluten, Allergen.Milk]),
            Dish(pizze, "Quattro formaggi", 9.00m, ["mozzarella", "gorgonzola", "fontina", "parmigiano"], [Allergen.Gluten, Allergen.Milk]));
    }

    private static Category Category(Guid tenantId, string name) =>
        new() { Id = Guid.NewGuid(), TenantId = tenantId, Name = name };

    private static Dish Dish(Category category, string name, decimal price, List<string> ingredients, List<Allergen>? allergens, bool isAvailable = true) =>
        new() { TenantId = category.TenantId, CategoryId = category.Id, Name = name, Price = price, Ingredients = ingredients, Allergens = allergens, IsAvailable = isAvailable };

    private static Extra Extra(Category category, string name, decimal price, List<Allergen>? allergens) =>
        new() { TenantId = category.TenantId, CategoryId = category.Id, Name = name, Price = price, Allergens = allergens };

    private record SampleTenant(Guid Id) : ICurrentTenant;
}
