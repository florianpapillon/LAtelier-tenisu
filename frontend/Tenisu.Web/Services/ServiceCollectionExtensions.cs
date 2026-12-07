using Microsoft.Extensions.Options;
using Tenisu.Web.Configuration;

namespace Tenisu.Web.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTennisApiClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<BackendOptions>()
            .Bind(configuration.GetSection(BackendOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddTransient<FunctionKeyHandler>();
        services.AddHttpClient<ITennisApiClient, TennisApiClient>((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<BackendOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            })
            .AddHttpMessageHandler<FunctionKeyHandler>();

        return services;
    }
}
