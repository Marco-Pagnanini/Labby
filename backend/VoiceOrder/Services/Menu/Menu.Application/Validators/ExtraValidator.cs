using FluentValidation;
using Menu.Model;

namespace Menu.Application.Validators;

public class ExtraValidator : AbstractValidator<Extra>
{
    public ExtraValidator()
    {
        RuleFor(e => e.Name)
            .NotEmpty().WithMessage("Il nome è obbligatorio")
            .MaximumLength(100).WithMessage("Il nome può avere al massimo 100 caratteri");

        RuleFor(e => e.CategoryId)
            .NotEmpty().WithMessage("La categoria è obbligatoria");

        RuleFor(e => e.Price)
            .InclusiveBetween(0, 99_999_999.99m).WithMessage("Il prezzo deve essere tra 0 e 99999999,99")
            .PrecisionScale(28, 2, true).WithMessage("Il prezzo può avere al massimo 2 decimali");

        // null = allergeni non dichiarati, lista vuota = nessun allergene.
        RuleFor(e => e.Allergens)
            .Must(allergens => allergens is null || allergens.Distinct().Count() == allergens.Count)
            .WithMessage("Lo stesso allergene è indicato più volte");

        RuleForEach(e => e.Allergens)
            .IsInEnum().WithMessage("Allergene non valido");
    }
}
