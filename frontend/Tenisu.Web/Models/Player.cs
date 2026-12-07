namespace Tenisu.Web.Models;

public sealed record Player(
    int Id,
    string FirstName,
    string LastName,
    string ShortName,
    string Sex,
    Country Country,
    string Picture,
    PlayerData Data);

public sealed record Country(string Picture, string Code);

public sealed record PlayerData(int Rank, int Points, int Weight, int Height, int Age, IReadOnlyList<int> Last);
