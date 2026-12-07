using Tenisu.Api.Models;
using Tenisu.Api.Repositories.Interfaces;

namespace Tenisu.Api.Tests.TestSupport;

internal sealed class InMemoryPlayerRepository(params Player[] players) : IPlayerRepository
{
    public IReadOnlyList<Player> Players { get; private set; } = players;

    public Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken cancellationToken) => Task.FromResult(Players);

    public Task<TResult> UpdateAsync<TResult>(
        Func<IReadOnlyList<Player>, (IReadOnlyList<Player> Players, TResult Result)> change,
        CancellationToken cancellationToken)
    {
        var (updated, result) = change(Players);
        Players = updated;
        return Task.FromResult(result);
    }
}
