namespace Tenisu.Web.Models;

public sealed record Statistics(CountryWinRatio? BestCountry, double? AverageBmi, double? MedianHeight);

public sealed record CountryWinRatio(string Code, string Picture, double WinRatio, int Wins, int Matches);
