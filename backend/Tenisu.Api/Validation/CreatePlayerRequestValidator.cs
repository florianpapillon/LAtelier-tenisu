using FluentValidation;
using Tenisu.Api.Contracts;

namespace Tenisu.Api.Validation;

public sealed class CreatePlayerRequestValidator : AbstractValidator<CreatePlayerRequest>
{
    private const int MaxNameLength = 50;

    public CreatePlayerRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(MaxNameLength).OverridePropertyName("firstname");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(MaxNameLength).OverridePropertyName("lastname");
        RuleFor(x => x.ShortName).NotEmpty().MaximumLength(10).OverridePropertyName("shortname");
        RuleFor(x => x.Sex)
            .NotEmpty()
            .Must(sex => sex is "M" or "F").WithMessage("'sex' doit valoir 'M' ou 'F'.")
            .OverridePropertyName("sex");
        RuleFor(x => x.Picture).NotEmpty().MustBeHttpsUrl().OverridePropertyName("picture");
        RuleFor(x => x.Country).NotNull().SetValidator(new CountryRequestValidator()!).OverridePropertyName("country");
        RuleFor(x => x.Data).NotNull().SetValidator(new PlayerDataRequestValidator()!).OverridePropertyName("data");
    }
}
