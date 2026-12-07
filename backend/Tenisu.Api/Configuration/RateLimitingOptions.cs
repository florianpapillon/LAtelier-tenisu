namespace Tenisu.Api.Configuration;

/// <summary>Quota d'appels, partagé par toutes les fonctions et tous les appelants.</summary>
public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public int PermitLimit { get; set; } = 3;

    public int WindowSeconds { get; set; } = 60;
}
