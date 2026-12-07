using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tenisu.Api.Configuration;
using Tenisu.Api.Services.Interfaces;

namespace Tenisu.Api.Tests.Configuration;

public class ServiceCollectionExtensionsTests
{
    private static ServiceProvider Build(params (string Key, string Value)[] settings)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings.ToDictionary(s => s.Key, s => (string?)s.Value))
            .Build();

        return new ServiceCollection().AddTenisuServices(configuration).BuildServiceProvider();
    }

    [Test]
    public void AddTenisuServices_ResolvesServices()
    {
        using var provider = Build(("PlayerStorage:ConnectionString", "UseDevelopmentStorage=true"));
        using var scope = provider.CreateScope();

        Assert.Multiple(() =>
        {
            Assert.That(scope.ServiceProvider.GetService<IPlayerService>(), Is.Not.Null);
            Assert.That(scope.ServiceProvider.GetService<IStatisticsService>(), Is.Not.Null);
        });
    }

    [Test]
    public void AddTenisuServices_WithoutStorageSettings_FailsWithExplicitError()
    {
        using var provider = Build();

        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<BlobContainerClient>());
    }
}
