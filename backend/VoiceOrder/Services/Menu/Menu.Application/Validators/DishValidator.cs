using FluentValidation;
using Menu.Model;

namespace Menu.Application.Validators;

public class DishValidator : AbstractValidator<Dish>
{
    public DishValidator()
    {
        RuleFor(d => d.Name)
            .NotEmpty().WithMessage("Il nome è obbligatorio")
            .MaximumLength(100).WithMessage("Il nome può avere al massimo 100 caratteri");

        RuleFor(d => d.Description)
            .MaximumLength(500).WithMessage("La descrizione può avere al massimo 500 caratteri");

        RuleFor(d => d.CategoryId)
            .NotEmpty().WithMessage("La categoria è obbligatoria");

        RuleFor(d => d.Price)
            .InclusiveBetween(0, 99_999_999.99m).WithMessage("Il prezzo deve essere tra 0 e 99999999,99")
            .PrecisionScale(28, 2, true).WithMessage("Il prezzo può avere al massimo 2 decimali");

        RuleForEach(d => d.Ingredients)
            .NotEmpty().WithMessage("Un ingrediente non può essere vuoto");

        // null = allergeni non dichiarati, lista vuota = nessun allergene.
        RuleFor(d => d.Allergens)
            .Must(allergens => allergens is null || allergens.Distinct().Count() == allergens.Count)
            .WithMessage("Lo stesso allergene è indicato più volte");

        RuleForEach(d => d.Allergens)
            .IsInEnum().WithMessage("Allergene non valido");
    }
}
