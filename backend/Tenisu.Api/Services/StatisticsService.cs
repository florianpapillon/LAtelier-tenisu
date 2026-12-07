using Tenisu.Api.Models;
using Tenisu.Api.Repositories.Interfaces;
using Tenisu.Api.Services.Interfaces;

namespace Tenisu.Api.Services;

public sealed class StatisticsService(IPlayerRepository repository) : IStatisticsService
{
    private const int Decimals = 2;

    public async Task<Statistics> GetStatisticsAsync(CancellationToken cancellationToken)
    {
        var players = await repository.GetAllAsync(cancellationToken);

        return new Statistics(
            FindBestCountry(players),
            ComputeAverageBmi(players),
            ComputeMedianHeight(players));
    }

    /// <summary>
    /// Ratio = victoires / matchs de tous les joueurs du pays.
    /// En cas d'égalité : le plus de matchs joués, puis l'ordre alphabétique du code.
    /// </summary>
    private static CountryWinRatio? FindBestCountry(IReadOnlyList<Player> players) =>
        players
            .GroupBy(p => p.Country.Code)
            .Select(country => new
            {
                Code = country.Key,
                country.First().Country.Picture,
                Wins = country.Sum(p => p.Data.Last.Count(result => result == 1)),
                Matches = country.Sum(p => p.Data.Last.Count)
            })
            .Where(country => country.Matches > 0)
            .OrderByDescending(country => (double)country.Wins / country.Matches)
            .ThenByDescending(country => country.Matches)
            .ThenBy(country => country.Code, StringComparer.Ordinal)
            .Select(country => new CountryWinRatio(
                country.Code,
                country.Picture,
                Round((double)country.Wins / country.Matches),
                country.Wins,
                country.Matches))
            .FirstOrDefault();

    /// <summary>IMC = poids (kg) / taille (m)². Les données sont en grammes et centimètres.</summary>
    private static double? ComputeAverageBmi(IReadOnlyList<Player> players) =>
        players.Count == 0
            ? null
            : Round(players.Average(p => p.Data.Weight / 1000d / Math.Pow(p.Data.Height / 100d, 2)));

    private static double? ComputeMedianHeight(IReadOnlyList<Player> players)
    {
        if (players.Count == 0)
        {
            return null;
        }

        var heights = players.Select(p => p.Data.Height).Order().ToArray();
        var middle = heights.Length / 2;

        return heights.Length % 2 == 1
            ? heights[middle]
            : (heights[middle - 1] + heights[middle]) / 2d;
    }

    private static double Round(double value) => Math.Round(value, Decimals, MidpointRounding.AwayFromZero);
}
