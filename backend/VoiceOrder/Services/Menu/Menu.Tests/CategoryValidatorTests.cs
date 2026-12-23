using Menu.Application.Validators;
using Menu.Model;

namespace Menu.Tests;

public class CategoryValidatorTests
{
    private readonly CategoryValidator _validator = new();

    private static Category ValidCategory() => new Category { Name = "Pizze" };

    private void AssertOnlyErrorOn(Category category, string property) =>
        Assert.That(_validator.Validate(category).Errors.Select(e => e.PropertyName), Is.EqualTo(new[] { property }));

    private void AssertValid(Category category) =>
        Assert.That(_validator.Validate(category).Errors, Is.Empty);

    [Test]
    public void Valid_category_is_accepted() => AssertValid(ValidCategory());

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Missing_name_is_rejected(string? name)
    {
        var category = ValidCategory();
        category.Name = name!;

        AssertOnlyErrorOn(category, "Name");
    }

    [Test]
    public void Name_of_100_characters_is_accepted()
    {
        var category = ValidCategory();
        category.Name = new string('a', 100);

        AssertValid(category);
    }

    [Test]
    public void Name_of_101_characters_is_rejected()
    {
        var category = ValidCategory();
        category.Name = new string('a', 101);

        AssertOnlyErrorOn(category, "Name");
    }
}
