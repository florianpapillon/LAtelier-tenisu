using System.Globalization;
using System.Threading.RateLimiting;
using Azure.Identity;
using Azure.Storage.Blobs;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using Tenisu.Api.Contracts;
using Tenisu.Api.Middleware;
using Tenisu.Api.Repositories;
using Tenisu.Api.Repositories.Interfaces;
using Tenisu.Api.Services;
using Tenisu.Api.Services.Interfaces;
using Tenisu.Api.Validation;

namespace Tenisu.Api.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTenisuServices(this IServiceCollection services, IConfiguration configuration)
    {
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("fr");

        services.Configure<PlayerStorageOptions>(configuration.GetSection(PlayerStorageOptions.SectionName));
        services.AddSingleton(CreateContainerClient);
        services.AddSingleton<IPlayerRepository, BlobPlayerRepository>();
        services.AddSingleton<IValidator<CreatePlayerRequest>, CreatePlayerRequestValidator>();
        services.AddScoped<IPlayerService, PlayerService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddApiRateLimiting(configuration);

        return services;
    }

    private static void AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RateLimitingOptions>(configuration.GetSection(RateLimitingOptions.SectionName));

        services.AddResiliencePipeline(RateLimitingMiddleware.PipelineName, (builder, context) =>
        {
            var options = context.ServiceProvider.GetRequiredService<IOptions<RateLimitingOptions>>().Value;
            var limiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
            {
                PermitLimit = options.PermitLimit,
                Window = TimeSpan.FromSeconds(options.WindowSeconds),
                QueueLimit = 0
            });

            builder.AddRateLimiter(limiter);
            context.OnPipelineDisposed(() => limiter.Dispose());
        });
    }

    private static BlobContainerClient CreateContainerClient(IServiceProvider provider)
    {
        var options = provider.GetRequiredService<IOptions<PlayerStorageOptions>>().Value;

        if (!string.IsNullOrWhiteSpace(options.ServiceUri))
        {
            return new BlobServiceClient(new Uri(options.ServiceUri), new DefaultAzureCredential())
                .GetBlobContainerClient(options.ContainerName);
        }

        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return new BlobContainerClient(options.ConnectionString, options.ContainerName);
        }

        throw new InvalidOperationException(
            $"Configurer '{PlayerStorageOptions.SectionName}:ServiceUri' ou '{PlayerStorageOptions.SectionName}:ConnectionString'.");
    }
}
