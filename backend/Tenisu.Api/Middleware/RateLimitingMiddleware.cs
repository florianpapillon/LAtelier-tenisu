using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Polly;
using Polly.Registry;

namespace Tenisu.Api.Middleware;

/// <summary>
/// Exécute chaque fonction dans le pipeline de résilience. Au-delà du quota, une
/// <see cref="Polly.RateLimiting.RateLimiterRejectedException"/> est levée (traduite en 429).
/// </summary>
public sealed class RateLimitingMiddleware(ResiliencePipelineProvider<string> pipelines) : IFunctionsWorkerMiddleware
{
    public const string PipelineName = "api-rate-limit";

    private readonly ResiliencePipeline _pipeline = pipelines.GetPipeline(PipelineName);

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next) =>
        await _pipeline.ExecuteAsync(async _ => await next(context), context.CancellationToken);
}
