using FluentValidation;
using Menu.Model;

namespace Menu.Application.Validators;

public class DishValidator : AbstractValidator<Dish>
{
    public DishValidator()
    {
        RuleFor(d => d.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The name cannot be null")
            .NotEmpty().WithMessage("The name is required")
            .MaximumLength(100).WithMessage("The name cannot be longer than 100 characters");

        RuleFor(d => d.Description)
            .MaximumLength(500).WithMessage("The description cannot be longer than 500 characters");

        RuleFor(d => d.CategoryId)
            .NotEmpty().WithMessage("The category is required");

        RuleFor(d => d.Price)
            .InclusiveBetween(0, 99_999_999.99m).WithMessage("The price must be between 0 and 99999999.99")
            .PrecisionScale(28, 2, true).WithMessage("The price cannot have more than 2 decimal places");

        RuleFor(d => d.Ingredients)
            .NotNull().WithMessage("The ingredients list cannot be null");

        RuleForEach(d => d.Ingredients)
            .NotEmpty().WithMessage("An ingredient cannot be empty");

        // null = allergens not declared, empty list = no allergens.
        RuleFor(d => d.Allergens)
            .Must(allergens => allergens is null || allergens.Distinct().Count() == allergens.Count)
            .WithMessage("The same allergen is listed more than once");

        RuleForEach(d => d.Allergens)
            .IsInEnum().WithMessage("Invalid allergen");
    }
}
