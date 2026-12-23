namespace Menu.Application.Validators;
using FluentValidation;
using Menu.Model;

public class CategoryValidator : AbstractValidator<Category>
{
    public CategoryValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Il nome è obbligatorio")
            .MaximumLength(100).WithMessage("Il nome può avere al massimo 100 caratteri");
        
    }
    
}