using System.ComponentModel.DataAnnotations;

namespace Tenisu.Web.Models;

/// <summary>Saisie du formulaire. Le poids est saisi en kg ; l'API l'attend en grammes.</summary>
public sealed class PlayerForm
{
    private const string Required = "Ce champ est obligatoire.";
    private const string HttpsPattern = @"^https://\S+$";
    private const string HttpsMessage = "Saisir une URL commençant par https://.";

    [Required(ErrorMessage = Required), StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = Required), StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = Required), StringLength(10, ErrorMessage = "10 caractères au maximum.")]
    public string ShortName { get; set; } = string.Empty;

    [Required(ErrorMessage = Required)]
    public string Sex { get; set; } = "M";

    [Required(ErrorMessage = Required), RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "3 lettres, ex. FRA.")]
    public string CountryCode { get; set; } = string.Empty;

    [Required(ErrorMessage = Required), RegularExpression(HttpsPattern, ErrorMessage = HttpsMessage)]
    public string CountryPicture { get; set; } = string.Empty;

    [Required(ErrorMessage = Required), RegularExpression(HttpsPattern, ErrorMessage = HttpsMessage)]
    public string Picture { get; set; } = string.Empty;

    [Required(ErrorMessage = Required), Range(1, int.MaxValue, ErrorMessage = "Classement à partir de 1.")]
    public int? Rank { get; set; }

    [Required(ErrorMessage = Required), Range(0, int.MaxValue, ErrorMessage = "Valeur positive attendue.")]
    public int? Points { get; set; }

    [Required(ErrorMessage = Required), Range(30, 200, ErrorMessage = "Entre 30 et 200 kg.")]
    public int? WeightKg { get; set; }

    [Required(ErrorMessage = Required), Range(100, 250, ErrorMessage = "Entre 100 et 250 cm.")]
    public int? Height { get; set; }

    [Required(ErrorMessage = Required), Range(14, 70, ErrorMessage = "Entre 14 et 70 ans.")]
    public int? Age { get; set; }

    [RegularExpression("^[01]{0,5}$", ErrorMessage = "Au plus 5 chiffres, 0 ou 1.")]
    public string? LastResults { get; set; }

    /// <summary>À appeler uniquement sur un formulaire validé.</summary>
    public NewPlayer ToNewPlayer() => new(
        FirstName.Trim(),
        LastName.Trim(),
        ShortName.Trim(),
        Sex,
        new Country(CountryPicture.Trim(), CountryCode.ToUpperInvariant()),
        Picture.Trim(),
        new PlayerData(
            Rank!.Value,
            Points!.Value,
            WeightKg!.Value * 1000,
            Height!.Value,
            Age!.Value,
            (LastResults ?? string.Empty).Select(c => c - '0').ToArray()));
}
