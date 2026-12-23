namespace Menu.Application.Validators;
using FluentValidation;
using Menu.Model;

public class CategoryValidator : AbstractValidator<Category>
{
    public CategoryValidator()
    {
        RuleFor(c => c.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The name cannot be null")
            .NotEmpty().WithMessage("The name is required")
            .MaximumLength(100).WithMessage("The name cannot be longer than 100 characters");
        
    }
    
}