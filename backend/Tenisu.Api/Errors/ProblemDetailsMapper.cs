using Azure;
using Azure.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Polly.RateLimiting;
using Tenisu.Api.Exceptions;

namespace Tenisu.Api.Errors;

/// <summary>Traduit une exception en réponse RFC 7807 sans divulguer de détail technique.</summary>
public static class ProblemDetailsMapper
{
    public static ProblemDetails Map(Exception exception) => exception switch
    {
        ValidationException validation => new ValidationProblemDetails(
            validation.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Données invalides"
        },
        ApiException api => Create(api.StatusCode, api.Title, api.Message),
        RateLimiterRejectedException => Create(
            StatusCodes.Status429TooManyRequests,
            "Trop de requêtes",
            "La limite d'appels est atteinte. Veuillez réessayer plus tard."),
        RequestFailedException or AuthenticationFailedException => Create(
            StatusCodes.Status503ServiceUnavailable,
            "Service indisponible",
            "Le stockage des données est momentanément inaccessible."),
        _ => Create(
            StatusCodes.Status500InternalServerError,
            "Erreur interne",
            "Une erreur inattendue s'est produite.")
    };

    private static ProblemDetails Create(int status, string title, string detail) =>
        new() { Status = status, Title = title, Detail = detail };
}
