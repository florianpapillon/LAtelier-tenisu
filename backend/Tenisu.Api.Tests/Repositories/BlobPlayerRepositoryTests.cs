using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Tenisu.Api.Configuration;
using Tenisu.Api.Exceptions;
using Tenisu.Api.Models;
using Tenisu.Api.Repositories;
using Tenisu.Api.Tests.TestSupport;

namespace Tenisu.Api.Tests.Repositories;

public class BlobPlayerRepositoryTests
{
    private BlobContainerClient _container = null!;
    private BlobClient _blob = null!;
    private BlobPlayerRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _blob = Substitute.For<BlobClient>();
        _container = Substitute.For<BlobContainerClient>();
        _container.GetBlobClient("players.json").Returns(_blob);
        _repository = new BlobPlayerRepository(_container, Options.Create(new PlayerStorageOptions()));
    }

    private static Response<BlobDownloadResult> Download(params Player[] players) =>
        Response.FromValue(
            BlobsModelFactory.BlobDownloadResult(
                BinaryData.FromObjectAsJson(new PlayerDocument(players)),
                BlobsModelFactory.BlobDownloadDetails(eTag: new ETag("v1"))),
            Substitute.For<Response>());

    private Task<Response<BlobContentInfo>> AnyUpload() =>
        _blob.UploadAsync(Arg.Any<BinaryData>(), Arg.Any<BlobUploadOptions>(), Arg.Any<CancellationToken>());

    private Task<bool> AddPlayerAsync() =>
        _repository.UpdateAsync(
            players => ((IReadOnlyList<Player>)[.. players, TestData.Player(2)], true), default);

    [Test]
    public async Task GetAllAsync_ReturnsPlayersFromBlob()
    {
        _blob.DownloadContentAsync(Arg.Any<CancellationToken>()).Returns(Download(TestData.Player(42)));

        var players = await _repository.GetAllAsync(default);

        Assert.That(players.Select(p => p.Id), Is.EqualTo(new[] { 42 }));
    }

    [Test]
    public async Task GetAllAsync_MissingBlob_SeedsItWithoutOverwriting()
    {
        var calls = 0;
        _blob.DownloadContentAsync(Arg.Any<CancellationToken>()).Returns(_ => ++calls == 1
            ? throw new RequestFailedException(404, "absent")
            : Task.FromResult(Download(TestData.Player())));

        await _repository.GetAllAsync(default);

        await _blob.Received(1).UploadAsync(
            Arg.Is<BinaryData>(data => data.ToString().Contains("Djokovic")),
            Arg.Is<BlobUploadOptions>(o => o.Conditions.IfNoneMatch == ETag.All),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task UpdateAsync_WritesWithETagCondition()
    {
        _blob.DownloadContentAsync(Arg.Any<CancellationToken>()).Returns(Download(TestData.Player()));

        await AddPlayerAsync();

        await _blob.Received(1).UploadAsync(
            Arg.Any<BinaryData>(),
            Arg.Is<BlobUploadOptions>(o => o.Conditions.IfMatch == new ETag("v1")),
            Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task UpdateAsync_ConcurrentWrite_RetriesFromFreshData()
    {
        _blob.DownloadContentAsync(Arg.Any<CancellationToken>()).Returns(Download(TestData.Player()));
        var calls = 0;
        AnyUpload().Returns(_ => ++calls == 1
            ? throw new RequestFailedException(412, "conflit")
            : Task.FromResult<Response<BlobContentInfo>>(null!));

        await AddPlayerAsync();

        await _blob.Received(2).DownloadContentAsync(Arg.Any<CancellationToken>());
        Assert.That(calls, Is.EqualTo(2));
    }

    [Test]
    public void UpdateAsync_PersistentConflict_Throws()
    {
        _blob.DownloadContentAsync(Arg.Any<CancellationToken>()).Returns(Download(TestData.Player()));
        AnyUpload().ThrowsAsync(new RequestFailedException(412, "conflit"));

        Assert.ThrowsAsync<ConcurrentUpdateException>(AddPlayerAsync);
    }
}
