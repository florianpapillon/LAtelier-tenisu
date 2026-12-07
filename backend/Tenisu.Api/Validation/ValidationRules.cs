using FluentValidation;

namespace Tenisu.Api.Validation;

public static class ValidationRules
{
    public static IRuleBuilderOptions<T, string?> MustBeHttpsUrl<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => string.IsNullOrEmpty(value)
                || (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("'{PropertyName}' doit être une URL https absolue.");
}
