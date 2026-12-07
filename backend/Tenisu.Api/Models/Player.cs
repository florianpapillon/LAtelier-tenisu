using System.Text.Json.Serialization;

namespace Tenisu.Api.Models;

// Les noms JSON reprennent exactement le format des données fournies par le client.
public sealed record Player(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("firstname")] string FirstName,
    [property: JsonPropertyName("lastname")] string LastName,
    [property: JsonPropertyName("shortname")] string ShortName,
    [property: JsonPropertyName("sex")] string Sex,
    [property: JsonPropertyName("country")] Country Country,
    [property: JsonPropertyName("picture")] string Picture,
    [property: JsonPropertyName("data")] PlayerData Data);
