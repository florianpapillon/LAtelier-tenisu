using Tenisu.Web.Models;
using Tenisu.Web.Services;

namespace Tenisu.Web.Tests.TestSupport;

internal sealed class FakeTennisApiClient : ITennisApiClient
{
    public static readonly Player Nadal = new(
        17, "Rafael", "Nadal", "R.NAD", "M", new Country("https://example.test/esp.png", "ESP"),
        "https://example.test/nadal.png", new PlayerData(1, 1982, 85_000, 185, 33, [1, 0]));

    public ApiException? Failure { get; set; }

    public Statistics Statistics { get; set; } =
        new(new CountryWinRatio("SRB", "https://example.test/srb.png", 1, 5, 5), 23.36, 185);

    public List<string?> RequestedSexes { get; } = [];

    public NewPlayer? Created { get; private set; }

    public Task<IReadOnlyList<Player>> GetPlayersAsync(string? sex = null, CancellationToken cancellationToken = default)
    {
        RequestedSexes.Add(sex);
        return Result<IReadOnlyList<Player>>([Nadal]);
    }

    public Task<Player> GetPlayerAsync(int id, CancellationToken cancellationToken = default) => Result(Nadal);

    public Task<Statistics> GetStatisticsAsync(CancellationToken cancellationToken = default) => Result(Statistics);

    public Task<Player> CreatePlayerAsync(NewPlayer player, CancellationToken cancellationToken = default)
    {
        Created = player;
        return Result(Nadal with { Id = 103 });
    }

    private Task<T> Result<T>(T value) =>
        Failure is null ? Task.FromResult(value) : Task.FromException<T>(Failure);
}
