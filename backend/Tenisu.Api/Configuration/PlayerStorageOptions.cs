namespace Tenisu.Api.Configuration;

/// <summary>Emplacement du blob contenant les joueurs.</summary>
public sealed class PlayerStorageOptions
{
    public const string SectionName = "PlayerStorage";

    /// <summary>URI du service Blob, utilisée avec l'identité managée (Azure).</summary>
    public string? ServiceUri { get; set; }

    /// <summary>Chaîne de connexion, utilisée en local avec Azurite.</summary>
    public string? ConnectionString { get; set; }

    public string ContainerName { get; set; } = "tennis-data";

    public string BlobName { get; set; } = "players.json";
}
