using Tenisu.Api.Models;

namespace Tenisu.Api.Services.Interfaces;

public interface IStatisticsService
{
    Task<Statistics> GetStatisticsAsync(CancellationToken cancellationToken);
}
