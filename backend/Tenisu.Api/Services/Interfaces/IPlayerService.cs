using Tenisu.Api.Contracts;
using Tenisu.Api.Models;

namespace Tenisu.Api.Services.Interfaces;

public interface IPlayerService
{
    Task<IReadOnlyList<Player>> GetPlayersAsync(string? sex, string? countryCode, CancellationToken cancellationToken);

    Task<Player> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Player> CreateAsync(CreatePlayerRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
