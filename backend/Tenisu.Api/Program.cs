using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tenisu.Api.Configuration;
using Tenisu.Api.Middleware;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();
// L'ordre compte : la gestion des exceptions englobe le limiteur pour traduire ses rejets.
builder.UseMiddleware<ExceptionHandlingMiddleware>();
builder.UseMiddleware<RateLimitingMiddleware>();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights()
    .AddTenisuServices(builder.Configuration);

builder.Build().Run();
