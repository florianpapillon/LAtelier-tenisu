using System.Text.Json.Serialization;

namespace Tenisu.Api.Models;

public sealed record Country(
    [property: JsonPropertyName("picture")] string Picture,
    [property: JsonPropertyName("code")] string Code);
