using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Polly.RateLimiting;
using Tenisu.Api.Middleware;

namespace Tenisu.Api.Tests.Middleware;

public class ExceptionHandlingMiddlewareTests
{
    [Test]
    public async Task WriteProblemAsync_RateLimitExceeded_Returns429WithRetryAfter()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Response.Body = new MemoryStream();
        var middleware = new ExceptionHandlingMiddleware(NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.WriteProblemAsync(httpContext, new RateLimiterRejectedException(TimeSpan.FromSeconds(60)));

        Assert.Multiple(() =>
        {
            Assert.That(httpContext.Response.StatusCode, Is.EqualTo(429));
            Assert.That(httpContext.Response.Headers.RetryAfter.ToString(), Is.EqualTo("60"));
        });
    }

    [Test]
    public async Task WriteProblemAsync_WritesProblemJsonWithValidationErrors()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/players";
        var body = new MemoryStream();
        httpContext.Response.Body = body;
        var middleware = new ExceptionHandlingMiddleware(NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.WriteProblemAsync(
            httpContext, new ValidationException([new ValidationFailure("firstname", "requis")]));

        using var json = JsonDocument.Parse(body.ToArray());
        Assert.Multiple(() =>
        {
            Assert.That(httpContext.Response.StatusCode, Is.EqualTo(400));
            Assert.That(httpContext.Response.ContentType, Is.EqualTo("application/problem+json"));
            Assert.That(json.RootElement.GetProperty("instance").GetString(), Is.EqualTo("/api/players"));
            Assert.That(json.RootElement.GetProperty("errors").GetProperty("firstname")[0].GetString(),
                Is.EqualTo("requis"));
        });
    }
}
