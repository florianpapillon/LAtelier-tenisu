using FluentValidation;
using Tenisu.Api.Exceptions;
using Tenisu.Api.Services;
using Tenisu.Api.Tests.TestSupport;
using Tenisu.Api.Validation;

namespace Tenisu.Api.Tests.Services;

public class PlayerServiceTests
{
    private InMemoryPlayerRepository _repository = null!;
    private PlayerService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new InMemoryPlayerRepository(TestData.ClientPlayers());
        _service = new PlayerService(_repository, new CreatePlayerRequestValidator());
    }

    [Test]
    public async Task GetPlayersAsync_SortsFromBestToWorstRank()
    {
        var players = await _service.GetPlayersAsync(null, null, default);

        Assert.That(players.Select(p => p.Id), Is.EqualTo(new[] { 17, 52, 102, 65, 95 }));
    }

    [Test]
    public async Task GetPlayersAsync_SameRank_BestPointsFirst()
    {
        var service = new PlayerService(
            new InMemoryPlayerRepository(
                TestData.Player(1, rank: 1, points: 10),
                TestData.Player(2, rank: 1, points: 20)),
            new CreatePlayerRequestValidator());

        var players = await service.GetPlayersAsync(null, null, default);

        Assert.That(players.Select(p => p.Id), Is.EqualTo(new[] { 2, 1 }));
    }

    [TestCase("f", null, new[] { 102, 95 })]
    [TestCase(null, "usa", new[] { 102, 95 })]
    [TestCase("M", "ESP", new[] { 17 })]
    [TestCase(null, "XXX", new int[0])]
    public async Task GetPlayersAsync_AppliesFilters(string? sex, string? country, int[] expectedIds)
    {
        var players = await _service.GetPlayersAsync(sex, country, default);

        Assert.That(players.Select(p => p.Id), Is.EqualTo(expectedIds));
    }

    [Test]
    public void GetPlayersAsync_UnknownSex_Throws() =>
        Assert.ThrowsAsync<BadRequestException>(() => _service.GetPlayersAsync("X", null, default));

    [Test]
    public async Task GetByIdAsync_ExistingPlayer_ReturnsIt()
    {
        var player = await _service.GetByIdAsync(65, default);

        Assert.That(player.LastName, Is.EqualTo("Wawrinka"));
    }

    [Test]
    public void GetByIdAsync_UnknownPlayer_Throws() =>
        Assert.ThrowsAsync<PlayerNotFoundException>(() => _service.GetByIdAsync(999, default));

    [Test]
    public async Task CreateAsync_ValidRequest_AssignsNextIdAndPersists()
    {
        var created = await _service.CreateAsync(TestData.ValidRequest(), default);

        Assert.Multiple(() =>
        {
            Assert.That(created.Id, Is.EqualTo(103));
            Assert.That(_repository.Players, Has.Count.EqualTo(6));
            Assert.That(_repository.Players, Does.Contain(created));
        });
    }

    [Test]
    public async Task CreateAsync_FirstPlayer_GetsIdOne()
    {
        var service = new PlayerService(new InMemoryPlayerRepository(), new CreatePlayerRequestValidator());

        var created = await service.CreateAsync(TestData.ValidRequest(), default);

        Assert.That(created.Id, Is.EqualTo(1));
    }

    [Test]
    public async Task CreateAsync_SameNameAndSex_Throws()
    {
        await _service.CreateAsync(TestData.ValidRequest(), default);
        var duplicate = TestData.ValidRequest() with { FirstName = " roger ", LastName = "FEDERER" };

        Assert.ThrowsAsync<DuplicatePlayerException>(() => _service.CreateAsync(duplicate, default));
        Assert.That(_repository.Players, Has.Count.EqualTo(6));
    }

    [Test]
    public void CreateAsync_InvalidRequest_ThrowsAndPersistsNothing()
    {
        var request = TestData.ValidRequest() with { FirstName = "" };

        Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(request, default));
        Assert.That(_repository.Players, Has.Count.EqualTo(5));
    }

    [Test]
    public async Task DeleteAsync_ExistingPlayer_RemovesIt()
    {
        await _service.DeleteAsync(17, default);

        Assert.That(_repository.Players.Select(p => p.Id), Does.Not.Contain(17));
    }

    [Test]
    public void DeleteAsync_UnknownPlayer_Throws() =>
        Assert.ThrowsAsync<PlayerNotFoundException>(() => _service.DeleteAsync(999, default));
}
