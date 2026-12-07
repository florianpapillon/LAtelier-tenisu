using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Tenisu.Api.Services.Interfaces;

namespace Tenisu.Api.Functions;

public sealed class StatisticsFunctions(IStatisticsService statistics)
{
    [Function("GetStatistics")]
    public async Task<IActionResult> GetStatistics(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "statistics")] HttpRequest request,
        CancellationToken cancellationToken) =>
        new OkObjectResult(await statistics.GetStatisticsAsync(cancellationToken));
}
