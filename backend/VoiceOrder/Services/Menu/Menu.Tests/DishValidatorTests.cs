using Menu.Application.Validators;
using Menu.Model;
using Menu.Model.Enums;

namespace Menu.Tests;

public class DishValidatorTests
{
    private readonly DishValidator _validator = new();

    private static Dish ValidDish() => new Dish { Name = "Margherita", CategoryId = Guid.NewGuid(), Price = 6.50m };

    private void AssertOnlyErrorOn(Dish dish, string property) =>
        Assert.That(_validator.Validate(dish).Errors.Select(e => e.PropertyName), Is.EqualTo(new[] { property }));

    private void AssertValid(Dish dish) =>
        Assert.That(_validator.Validate(dish).Errors, Is.Empty);

    [Test]
    public void Valid_dish_is_accepted() => AssertValid(ValidDish());

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Missing_name_is_rejected(string? name)
    {
        var dish = ValidDish();
        dish.Name = name!;

        AssertOnlyErrorOn(dish, "Name");
    }

    [Test]
    public void Name_of_100_characters_is_accepted()
    {
        var dish = ValidDish();
        dish.Name = new string('a', 100);

        AssertValid(dish);
    }

    [Test]
    public void Name_of_101_characters_is_rejected()
    {
        var dish = ValidDish();
        dish.Name = new string('a', 101);

        AssertOnlyErrorOn(dish, "Name");
    }

    [TestCase(null)]
    [TestCase("")]
    public void Missing_description_is_accepted(string? description)
    {
        var dish = ValidDish();
        dish.Description = description;

        AssertValid(dish);
    }

    [Test]
    public void Description_of_500_characters_is_accepted()
    {
        var dish = ValidDish();
        dish.Description = new string('a', 500);

        AssertValid(dish);
    }

    [Test]
    public void Description_of_501_characters_is_rejected()
    {
        var dish = ValidDish();
        dish.Description = new string('a', 501);

        AssertOnlyErrorOn(dish, "Description");
    }

    [Test]
    public void Null_ingredients_are_rejected()
    {
        var dish = ValidDish();
        dish.Ingredients = null!;

        AssertOnlyErrorOn(dish, "Ingredients");
    }

    [TestCase]
    [TestCase("tomato", "mozzarella")]
    public void Valid_ingredients_are_accepted(params string[] ingredients)
    {
        var dish = ValidDish();
        dish.Ingredients = [.. ingredients];

        AssertValid(dish);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Blank_ingredient_is_rejected(string ingredient)
    {
        var dish = ValidDish();
        dish.Ingredients = ["tomato", ingredient];

        AssertOnlyErrorOn(dish, "Ingredients[1]");
    }

    [Test]
    public void Empty_category_is_rejected()
    {
        var dish = ValidDish();
        dish.CategoryId = Guid.Empty;

        AssertOnlyErrorOn(dish, "CategoryId");
    }

    [TestCase(0)]
    [TestCase(6.5)]
    [TestCase(6.55)]
    [TestCase(99999999.99)]
    public void Price_in_range_is_accepted(decimal price)
    {
        var dish = ValidDish();
        dish.Price = price;

        AssertValid(dish);
    }

    [TestCase(-0.01)]
    [TestCase(-1)]
    [TestCase(100000000)]
    [TestCase(6.555)]
    public void Invalid_price_is_rejected(decimal price)
    {
        var dish = ValidDish();
        dish.Price = price;

        AssertOnlyErrorOn(dish, "Price");
    }

    [Test]
    public void Undeclared_allergens_are_accepted()
    {
        var dish = ValidDish();
        dish.Allergens = null;

        AssertValid(dish);
    }

    [TestCase]
    [TestCase(Allergen.Gluten, Allergen.Milk)]
    public void Declared_allergens_are_accepted(params Allergen[] allergens)
    {
        var dish = ValidDish();
        dish.Allergens = [.. allergens];

        AssertValid(dish);
    }

    [Test]
    public void Duplicate_allergens_are_rejected()
    {
        var dish = ValidDish();
        dish.Allergens = [Allergen.Milk, Allergen.Milk];

        AssertOnlyErrorOn(dish, "Allergens");
    }

    [TestCase(0)]
    [TestCase(99)]
    public void Unknown_allergen_is_rejected(int allergen)
    {
        var dish = ValidDish();
        dish.Allergens = [(Allergen)allergen];

        AssertOnlyErrorOn(dish, "Allergens[0]");
    }
}
