using System.Text.Json;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Options;
using Tenisu.Api.Configuration;
using Tenisu.Api.Exceptions;
using Tenisu.Api.Models;
using Tenisu.Api.Repositories.Interfaces;

namespace Tenisu.Api.Repositories;

/// <summary>
/// Stocke les joueurs dans un blob JSON. Le blob est initialisé avec les données de référence
/// au premier accès, et les écritures sont protégées par son ETag.
/// </summary>
public sealed class BlobPlayerRepository(BlobContainerClient container, IOptions<PlayerStorageOptions> options)
    : IPlayerRepository
{
    public const int MaxWriteAttempts = 5;
    private const string SeedResourceName = "Tenisu.Api.Data.players.json";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly BlobClient _blob = container.GetBlobClient(options.Value.BlobName);

    public async Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken cancellationToken) =>
        (await ReadAsync(cancellationToken)).Players;

    public async Task<TResult> UpdateAsync<TResult>(
        Func<IReadOnlyList<Player>, (IReadOnlyList<Player> Players, TResult Result)> change,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxWriteAttempts; attempt++)
        {
            var (players, etag) = await ReadAsync(cancellationToken);
            var (updated, result) = change(players);

            try
            {
                await _blob.UploadAsync(
                    BinaryData.FromObjectAsJson(new PlayerDocument(updated), JsonOptions),
                    CreateUploadOptions(new BlobRequestConditions { IfMatch = etag }),
                    cancellationToken);
                return result;
            }
            catch (RequestFailedException exception) when (exception.Status == 412)
            {
                // Une autre écriture est passée entre-temps : on relit et on recommence.
            }
        }

        throw new ConcurrentUpdateException();
    }

    private async Task<(IReadOnlyList<Player> Players, ETag ETag)> ReadAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await DownloadAsync(cancellationToken);
        }
        catch (RequestFailedException exception) when (exception.Status == 404)
        {
            await SeedAsync(cancellationToken);
            return await DownloadAsync(cancellationToken);
        }
    }

    private async Task<(IReadOnlyList<Player> Players, ETag ETag)> DownloadAsync(CancellationToken cancellationToken)
    {
        BlobDownloadResult download = await _blob.DownloadContentAsync(cancellationToken);

        var document = download.Content.ToObjectFromJson<PlayerDocument>(JsonOptions);
        if (document?.Players is null)
        {
            throw new InvalidDataException($"Le blob '{options.Value.BlobName}' ne contient pas de liste de joueurs.");
        }

        return (document.Players, download.Details.ETag);
    }

    private async Task SeedAsync(CancellationToken cancellationToken)
    {
        await container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

        await using var seed = typeof(BlobPlayerRepository).Assembly.GetManifestResourceStream(SeedResourceName)
            ?? throw new InvalidOperationException($"Ressource '{SeedResourceName}' introuvable.");

        try
        {
            await _blob.UploadAsync(
                await BinaryData.FromStreamAsync(seed, cancellationToken),
                CreateUploadOptions(new BlobRequestConditions { IfNoneMatch = ETag.All }),
                cancellationToken);
        }
        catch (RequestFailedException exception) when (exception.Status is 409 or 412)
        {
            // Une autre instance a initialisé le blob en premier.
        }
    }

    private static BlobUploadOptions CreateUploadOptions(BlobRequestConditions conditions) => new()
    {
        Conditions = conditions,
        HttpHeaders = new BlobHttpHeaders { ContentType = "application/json" }
    };
}
