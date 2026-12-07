using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tenisu.Web.Services;

namespace Tenisu.Web.Tests.Services;

public class ServiceCollectionExtensionsTests
{
    [Test]
    public void AddTennisApiClient_RegistersTypedClient()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Backend:BaseUrl"] = "https://api.test" })
            .Build();

        using var provider = new ServiceCollection()
            .AddLogging()
            .AddTennisApiClient(configuration)
            .BuildServiceProvider();

        Assert.That(provider.GetService<ITennisApiClient>(), Is.InstanceOf<TennisApiClient>());
    }
}
