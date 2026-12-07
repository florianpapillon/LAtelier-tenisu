using FluentValidation;
using Tenisu.Api.Contracts;

namespace Tenisu.Api.Validation;

public sealed class PlayerDataRequestValidator : AbstractValidator<PlayerDataRequest>
{
    public const int MaxLastResults = 5;

    public PlayerDataRequestValidator()
    {
        RuleFor(x => x.Rank).NotNull().GreaterThanOrEqualTo(1).OverridePropertyName("rank");
        RuleFor(x => x.Points).NotNull().GreaterThanOrEqualTo(0).OverridePropertyName("points");
        RuleFor(x => x.Weight).NotNull().InclusiveBetween(30_000, 200_000).OverridePropertyName("weight");
        RuleFor(x => x.Height).NotNull().InclusiveBetween(100, 250).OverridePropertyName("height");
        RuleFor(x => x.Age).NotNull().InclusiveBetween(14, 70).OverridePropertyName("age");
        RuleFor(x => x.Last)
            .NotNull()
            .Must(last => last is null || (last.Count <= MaxLastResults && last.All(result => result is 0 or 1)))
            .WithMessage($"'last' accepte au plus {MaxLastResults} résultats valant 0 ou 1.")
            .OverridePropertyName("last");
    }
}
