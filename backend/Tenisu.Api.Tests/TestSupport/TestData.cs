using Tenisu.Api.Contracts;
using Tenisu.Api.Models;

namespace Tenisu.Api.Tests.TestSupport;

internal static class TestData
{
    public static Player Player(
        int id = 1, string lastName = "Doe", string sex = "M", string country = "FRA",
        int rank = 1, int points = 100, int weight = 80_000, int height = 180, int[]? last = null) =>
        new(id, "John", lastName, "J.DOE", sex,
            new Country($"https://example.test/{country}.png", country),
            "https://example.test/player.png",
            new PlayerData(rank, points, weight, height, 30, last ?? [1, 0]));

    /// <summary>Les joueurs fournis par le client, réduits aux champs utiles aux calculs.</summary>
    public static Player[] ClientPlayers() =>
    [
        Player(52, "Djokovic", "M", "SRB", 2, 2542, 80_000, 188, [1, 1, 1, 1, 1]),
        Player(95, "Venus", "F", "USA", 52, 1105, 74_000, 185, [0, 1, 0, 0, 1]),
        Player(65, "Wawrinka", "M", "SUI", 21, 1784, 81_000, 183, [1, 1, 1, 0, 1]),
        Player(102, "Serena", "F", "USA", 10, 3521, 72_000, 175, [0, 1, 1, 1, 0]),
        Player(17, "Nadal", "M", "ESP", 1, 1982, 85_000, 185, [1, 0, 0, 0, 1])
    ];

    public static CreatePlayerRequest ValidRequest() => new(
        "Roger", "Federer", "R.FED", "M",
        new CountryRequest("https://example.test/SUI.png", "SUI"),
        "https://example.test/federer.png",
        new PlayerDataRequest(3, 2000, 85_000, 185, 37, [1, 1, 0, 1, 1]));
}
