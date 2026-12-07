using FluentValidation;
using Tenisu.Api.Contracts;

namespace Tenisu.Api.Validation;

public sealed class CountryRequestValidator : AbstractValidator<CountryRequest>
{
    public CountryRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(@"^[A-Z]{3}\z").WithMessage("'code' doit comporter 3 lettres majuscules (ex. FRA).")
            .OverridePropertyName("code");
        RuleFor(x => x.Picture).NotEmpty().MustBeHttpsUrl().OverridePropertyName("picture");
    }
}
