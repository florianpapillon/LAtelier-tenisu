using Tenisu.Web.Models;

namespace Tenisu.Web.Services;

/// <summary>Accès au backend. Toutes les erreurs sont remontées en <see cref="ApiException"/>.</summary>
public interface ITennisApiClient
{
    Task<IReadOnlyList<Player>> GetPlayersAsync(string? sex = null, CancellationToken cancellationToken = default);

    Task<Player> GetPlayerAsync(int id, CancellationToken cancellationToken = default);

    Task<Statistics> GetStatisticsAsync(CancellationToken cancellationToken = default);

    Task<Player> CreatePlayerAsync(NewPlayer player, CancellationToken cancellationToken = default);
}
