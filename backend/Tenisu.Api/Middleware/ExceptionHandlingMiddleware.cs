using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;
using Polly.RateLimiting;
using Tenisu.Api.Errors;

namespace Tenisu.Api.Middleware;

/// <summary>Point unique de gestion des exceptions pour toutes les fonctions HTTP.</summary>
public sealed class ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger) : IFunctionsWorkerMiddleware
{
    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var httpContext = context.GetHttpContext();
            if (httpContext is null || httpContext.Response.HasStarted)
            {
                throw;
            }

            await WriteProblemAsync(httpContext, exception);
        }
    }

    public async Task WriteProblemAsync(HttpContext httpContext, Exception exception)
    {
        var problem = ProblemDetailsMapper.Map(exception);
        problem.Instance = httpContext.Request.Path;

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Échec de la requête {Path}", httpContext.Request.Path.Value);
        }
        else
        {
            logger.LogWarning("Requête {Path} rejetée : {Reason}", httpContext.Request.Path.Value, exception.Message);
        }

        httpContext.Response.StatusCode = problem.Status!.Value;

        if (exception is RateLimiterRejectedException { RetryAfter: { } retryAfter })
        {
            httpContext.Response.Headers.RetryAfter =
                Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
        }

        // Le type d'exécution est transmis pour conserver le champ "errors" de ValidationProblemDetails.
        await httpContext.Response.WriteAsJsonAsync(
            problem, problem.GetType(), options: null, contentType: "application/problem+json");
    }
}
