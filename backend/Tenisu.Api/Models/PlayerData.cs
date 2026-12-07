using System.Text.Json.Serialization;

namespace Tenisu.Api.Models;

/// <param name="Weight">Poids en grammes.</param>
/// <param name="Height">Taille en centimètres.</param>
/// <param name="Last">Derniers matchs : 1 = victoire, 0 = défaite.</param>
public sealed record PlayerData(
    [property: JsonPropertyName("rank")] int Rank,
    [property: JsonPropertyName("points")] int Points,
    [property: JsonPropertyName("weight")] int Weight,
    [property: JsonPropertyName("height")] int Height,
    [property: JsonPropertyName("age")] int Age,
    [property: JsonPropertyName("last")] IReadOnlyList<int> Last);
