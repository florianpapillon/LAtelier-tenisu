using System.Net;
using Microsoft.Extensions.Options;
using Tenisu.Web.Configuration;
using Tenisu.Web.Services;
using Tenisu.Web.Tests.TestSupport;

namespace Tenisu.Web.Tests.Services;

public class FunctionKeyHandlerTests
{
    private static async Task<HttpRequestMessage> SendAsync(string? key)
    {
        var stub = StubHttpHandler.Json(HttpStatusCode.OK, "{}");
        var handler = new FunctionKeyHandler(Options.Create(new BackendOptions { FunctionKey = key }))
        {
            InnerHandler = stub
        };

        using var client = new HttpClient(handler);
        await client.GetAsync("https://api.test/api/players");

        return stub.Request!;
    }

    [Test]
    public async Task SendAsync_AddsFunctionKeyHeader()
    {
        var request = await SendAsync("secret");

        Assert.That(request.Headers.GetValues(FunctionKeyHandler.HeaderName), Is.EqualTo(new[] { "secret" }));
    }

    [Test]
    public async Task SendAsync_WithoutKey_AddsNoHeader()
    {
        var request = await SendAsync(null);

        Assert.That(request.Headers.Contains(FunctionKeyHandler.HeaderName), Is.False);
    }
}
