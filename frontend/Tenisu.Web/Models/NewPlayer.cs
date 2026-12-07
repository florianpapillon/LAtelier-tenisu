namespace Tenisu.Web.Models;

/// <summary>Corps de la requête de création (l'identifiant est attribué par l'API).</summary>
public sealed record NewPlayer(
    string FirstName,
    string LastName,
    string ShortName,
    string Sex,
    Country Country,
    string Picture,
    PlayerData Data);
