using FluentValidation;
using Tenant.Model;

namespace Tenant.Application.Validators;

public class RestaurantValidator : AbstractValidator<Restaurant>
{
    public RestaurantValidator()
    {
        RuleFor(r => r.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The name is required")
            .MaximumLength(100).WithMessage("The name cannot be longer than 100 characters");

        // The voice agent looks for the exact number, so it must always be written in the same way.
        RuleFor(r => r.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The phone number is required")
            .Matches(@"^\+[1-9][0-9]{6,14}\z").WithMessage("The phone number must start with + and the country code, without spaces, for example +390710000000");
    }
}
