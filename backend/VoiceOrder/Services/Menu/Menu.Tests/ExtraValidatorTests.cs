using Menu.Application.Validators;
using Menu.Model;
using Menu.Model.Enums;

namespace Menu.Tests;

public class ExtraValidatorTests
{
    private readonly ExtraValidator _validator = new();

    private static Extra ValidExtra() => new Extra { Name = "Margherita", CategoryId = Guid.NewGuid(), Price = 6.50m };

    private void AssertOnlyErrorOn(Extra extra, string property) =>
        Assert.That(_validator.Validate(extra).Errors.Select(e => e.PropertyName), Is.EqualTo(new[] { property }));

    private void AssertValid(Extra extra) =>
        Assert.That(_validator.Validate(extra).Errors, Is.Empty);

    [Test]
    public void Valid_extra_is_accepted() => AssertValid(ValidExtra());

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Missing_name_is_rejected(string? name)
    {
        var extra = ValidExtra();
        extra.Name = name!;

        AssertOnlyErrorOn(extra, "Name");
    }

    [Test]
    public void Name_of_100_characters_is_accepted()
    {
        var extra = ValidExtra();
        extra.Name = new string('a', 100);

        AssertValid(extra);
    }

    [Test]
    public void Name_of_101_characters_is_rejected()
    {
        var extra = ValidExtra();
        extra.Name = new string('a', 101);

        AssertOnlyErrorOn(extra, "Name");
    }

    [Test]
    public void Empty_category_is_rejected()
    {
        var extra = ValidExtra();
        extra.CategoryId = Guid.Empty;

        AssertOnlyErrorOn(extra, "CategoryId");
    }

    [TestCase(0)]
    [TestCase(6.5)]
    [TestCase(6.55)]
    [TestCase(99999999.99)]
    public void Price_in_range_is_accepted(decimal price)
    {
        var extra = ValidExtra();
        extra.Price = price;

        AssertValid(extra);
    }

    [TestCase(-0.01)]
    [TestCase(-1)]
    [TestCase(100000000)]
    [TestCase(6.555)]
    public void Invalid_price_is_rejected(decimal price)
    {
        var extra = ValidExtra();
        extra.Price = price;

        AssertOnlyErrorOn(extra, "Price");
    }

    [Test]
    public void Undeclared_allergens_are_accepted()
    {
        var extra = ValidExtra();
        extra.Allergens = null;

        AssertValid(extra);
    }

    [TestCase]
    [TestCase(Allergen.Gluten, Allergen.Milk)]
    public void Declared_allergens_are_accepted(params Allergen[] allergens)
    {
        var extra = ValidExtra();
        extra.Allergens = [.. allergens];

        AssertValid(extra);
    }

    [Test]
    public void Duplicate_allergens_are_rejected()
    {
        var extra = ValidExtra();
        extra.Allergens = [Allergen.Milk, Allergen.Milk];

        AssertOnlyErrorOn(extra, "Allergens");
    }

    [TestCase(0)]
    [TestCase(99)]
    public void Unknown_allergen_is_rejected(int allergen)
    {
        var extra = ValidExtra();
        extra.Allergens = [(Allergen)allergen];

        AssertOnlyErrorOn(extra, "Allergens[0]");
    }
}
