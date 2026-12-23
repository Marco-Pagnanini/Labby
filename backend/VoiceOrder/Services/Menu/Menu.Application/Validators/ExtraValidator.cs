using FluentValidation;
using Menu.Model;

namespace Menu.Application.Validators;

public class ExtraValidator : AbstractValidator<Extra>
{
    public ExtraValidator()
    {
        RuleFor(e => e.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The name cannot be null")
            .NotEmpty().WithMessage("The name is required")
            .MaximumLength(100).WithMessage("The name cannot be longer than 100 characters");

        RuleFor(e => e.CategoryId)
            .NotEmpty().WithMessage("The category is required");

        RuleFor(e => e.Price)
            .InclusiveBetween(0, 99_999_999.99m).WithMessage("The price must be between 0 and 99999999.99")
            .PrecisionScale(28, 2, true).WithMessage("The price cannot have more than 2 decimal places");

        // null = allergens not declared, empty list = no allergens.
        RuleFor(e => e.Allergens)
            .Must(allergens => allergens is null || allergens.Distinct().Count() == allergens.Count)
            .WithMessage("The same allergen is listed more than once");

        RuleForEach(e => e.Allergens)
            .IsInEnum().WithMessage("Invalid allergen");
    }
}
