using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Polly.RateLimiting;
using Polly.Registry;
using Tenisu.Api.Configuration;
using Tenisu.Api.Middleware;

namespace Tenisu.Api.Tests.Middleware;

public class RateLimitingMiddlewareTests
{
    private ServiceProvider _provider = null!;
    private RateLimitingMiddleware _middleware = null!;
    private int _executions;

    [SetUp]
    public void SetUp()
    {
        // Configuration vide : on vérifie les valeurs par défaut (3 appels par minute).
        _provider = new ServiceCollection()
            .AddTenisuServices(new ConfigurationBuilder().Build())
            .BuildServiceProvider();
        _middleware = new RateLimitingMiddleware(_provider.GetRequiredService<ResiliencePipelineProvider<string>>());
        _executions = 0;
    }

    [TearDown]
    public void TearDown() => _provider.Dispose();

    private Task InvokeAsync() =>
        _middleware.Invoke(Substitute.For<FunctionContext>(), _ =>
        {
            _executions++;
            return Task.CompletedTask;
        });

    [Test]
    public async Task Invoke_FourthCallWithinAMinute_IsRejected()
    {
        for (var call = 0; call < 3; call++)
        {
            await InvokeAsync();
        }

        var exception = Assert.ThrowsAsync<RateLimiterRejectedException>(InvokeAsync);

        Assert.Multiple(() =>
        {
            Assert.That(_executions, Is.EqualTo(3));
            Assert.That(exception!.RetryAfter, Is.EqualTo(TimeSpan.FromMinutes(1)));
        });
    }
}
