using System.Text.Json.Serialization;

namespace Tenisu.Api.Models;

/// <summary>Structure du fichier JSON stocké dans le blob.</summary>
public sealed record PlayerDocument(
    [property: JsonPropertyName("players")] IReadOnlyList<Player> Players);
