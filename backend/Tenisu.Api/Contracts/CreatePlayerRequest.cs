using System.Text.Json.Serialization;

namespace Tenisu.Api.Contracts;

// Tout est nullable : un champ absent doit produire une erreur de validation, pas une valeur par défaut.
public sealed record CreatePlayerRequest(
    [property: JsonPropertyName("firstname")] string? FirstName,
    [property: JsonPropertyName("lastname")] string? LastName,
    [property: JsonPropertyName("shortname")] string? ShortName,
    [property: JsonPropertyName("sex")] string? Sex,
    [property: JsonPropertyName("country")] CountryRequest? Country,
    [property: JsonPropertyName("picture")] string? Picture,
    [property: JsonPropertyName("data")] PlayerDataRequest? Data);

public sealed record CountryRequest(
    [property: JsonPropertyName("picture")] string? Picture,
    [property: JsonPropertyName("code")] string? Code);

public sealed record PlayerDataRequest(
    [property: JsonPropertyName("rank")] int? Rank,
    [property: JsonPropertyName("points")] int? Points,
    [property: JsonPropertyName("weight")] int? Weight,
    [property: JsonPropertyName("height")] int? Height,
    [property: JsonPropertyName("age")] int? Age,
    [property: JsonPropertyName("last")] IReadOnlyList<int>? Last);
