namespace Tenisu.Api.Models;

/// <summary>Statistiques globales. Les valeurs sont nulles s'il n'y a rien à calculer.</summary>
public sealed record Statistics(
    CountryWinRatio? BestCountry,
    double? AverageBmi,
    double? MedianHeight);

public sealed record CountryWinRatio(string Code, string Picture, double WinRatio, int Wins, int Matches);
