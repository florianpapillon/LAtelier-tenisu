using FluentValidation;
using Tenisu.Api.Contracts;
using Tenisu.Api.Exceptions;
using Tenisu.Api.Models;
using Tenisu.Api.Repositories.Interfaces;
using Tenisu.Api.Services.Interfaces;

namespace Tenisu.Api.Services;

public sealed class PlayerService(IPlayerRepository repository, IValidator<CreatePlayerRequest> validator)
    : IPlayerService
{
    /// <summary>Liste du meilleur au moins bon : classement croissant, puis points décroissants.</summary>
    public async Task<IReadOnlyList<Player>> GetPlayersAsync(
        string? sex, string? countryCode, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(sex) && sex.ToUpperInvariant() is not ("M" or "F"))
        {
            throw new BadRequestException("Le filtre 'sex' doit valoir 'M' ou 'F'.");
        }

        var players = await repository.GetAllAsync(cancellationToken);

        return players
            .Where(p => string.IsNullOrEmpty(sex) || p.Sex.Equals(sex, StringComparison.OrdinalIgnoreCase))
            .Where(p => string.IsNullOrEmpty(countryCode)
                || p.Country.Code.Equals(countryCode, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.Data.Rank)
            .ThenByDescending(p => p.Data.Points)
            .ThenBy(p => p.LastName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<Player> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var players = await repository.GetAllAsync(cancellationToken);

        return players.FirstOrDefault(p => p.Id == id) ?? throw new PlayerNotFoundException(id);
    }

    public async Task<Player> CreateAsync(CreatePlayerRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        return await repository.UpdateAsync(players =>
        {
            if (players.Any(p => IsSamePlayer(p, request)))
            {
                throw new DuplicatePlayerException(request.FirstName!, request.LastName!);
            }

            var id = players.Count == 0 ? 1 : players.Max(p => p.Id) + 1;
            var player = ToPlayer(id, request);

            return ((IReadOnlyList<Player>)[.. players, player], player);
        }, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await repository.UpdateAsync(players =>
        {
            IReadOnlyList<Player> remaining = players.Where(p => p.Id != id).ToList();

            return remaining.Count == players.Count
                ? throw new PlayerNotFoundException(id)
                : (remaining, true);
        }, cancellationToken);
    }

    private static bool IsSamePlayer(Player player, CreatePlayerRequest request) =>
        player.Sex == request.Sex
        && player.FirstName.Equals(request.FirstName!.Trim(), StringComparison.OrdinalIgnoreCase)
        && player.LastName.Equals(request.LastName!.Trim(), StringComparison.OrdinalIgnoreCase);

    // Appelée uniquement après validation : les champs obligatoires sont renseignés.
    private static Player ToPlayer(int id, CreatePlayerRequest request) => new(
        id,
        request.FirstName!.Trim(),
        request.LastName!.Trim(),
        request.ShortName!.Trim(),
        request.Sex!,
        new Country(request.Country!.Picture!, request.Country.Code!),
        request.Picture!,
        new PlayerData(
            request.Data!.Rank!.Value,
            request.Data.Points!.Value,
            request.Data.Weight!.Value,
            request.Data.Height!.Value,
            request.Data.Age!.Value,
            [.. request.Data.Last!]));
}
