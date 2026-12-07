using Tenisu.Api.Models;
using Tenisu.Api.Services;
using Tenisu.Api.Tests.TestSupport;

namespace Tenisu.Api.Tests.Services;

public class StatisticsServiceTests
{
    private static Task<Statistics> ComputeAsync(params Player[] players) =>
        new StatisticsService(new InMemoryPlayerRepository(players)).GetStatisticsAsync(default);

    [Test]
    public async Task GetStatisticsAsync_ClientData_ReturnsExpectedValues()
    {
        var statistics = await ComputeAsync(TestData.ClientPlayers());

        Assert.Multiple(() =>
        {
            Assert.That(statistics.BestCountry!.Code, Is.EqualTo("SRB"));
            Assert.That(statistics.BestCountry!.WinRatio, Is.EqualTo(1d));
            Assert.That(statistics.AverageBmi, Is.EqualTo(23.36));
            Assert.That(statistics.MedianHeight, Is.EqualTo(185d));
        });
    }

    [Test]
    public async Task GetStatisticsAsync_AggregatesMatchesByCountry()
    {
        var statistics = await ComputeAsync(
            TestData.Player(1, country: "USA", last: [1, 1]),
            TestData.Player(2, country: "USA", last: [0, 0]),
            TestData.Player(3, country: "FRA", last: [1, 1, 0]));

        Assert.That(statistics.BestCountry,
            Is.EqualTo(new CountryWinRatio("FRA", "https://example.test/FRA.png", 0.67, 2, 3)));
    }

    [Test]
    public async Task GetStatisticsAsync_SameRatio_PrefersCountryWithMoreMatches()
    {
        var statistics = await ComputeAsync(
            TestData.Player(1, country: "AAA", last: [1]),
            TestData.Player(2, country: "ZZZ", last: [1, 1, 1]));

        Assert.That(statistics.BestCountry!.Code, Is.EqualTo("ZZZ"));
    }

    [Test]
    public async Task GetStatisticsAsync_EvenNumberOfPlayers_MedianIsMeanOfMiddleHeights()
    {
        var statistics = await ComputeAsync(
            TestData.Player(1, height: 200),
            TestData.Player(2, height: 170),
            TestData.Player(3, height: 181),
            TestData.Player(4, height: 180));

        Assert.That(statistics.MedianHeight, Is.EqualTo(180.5));
    }

    [Test]
    public async Task GetStatisticsAsync_NoPlayers_ReturnsNullValues()
    {
        var statistics = await ComputeAsync();

        Assert.That(statistics, Is.EqualTo(new Statistics(null, null, null)));
    }

    [Test]
    public async Task GetStatisticsAsync_NoMatchPlayed_HasNoBestCountry()
    {
        var statistics = await ComputeAsync(TestData.Player(last: []));

        Assert.That(statistics.BestCountry, Is.Null);
    }
}
