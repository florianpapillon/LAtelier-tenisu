using Tenisu.Api.Models;

namespace Tenisu.Api.Repositories.Interfaces;

public interface IPlayerRepository
{
    Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Applique une modification de façon atomique. <paramref name="change"/> peut être rappelée
    /// si les données changent entre la lecture et l'écriture.
    /// </summary>
    Task<TResult> UpdateAsync<TResult>(
        Func<IReadOnlyList<Player>, (IReadOnlyList<Player> Players, TResult Result)> change,
        CancellationToken cancellationToken);
}
