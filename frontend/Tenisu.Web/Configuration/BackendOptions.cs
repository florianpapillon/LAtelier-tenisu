using System.ComponentModel.DataAnnotations;

namespace Tenisu.Web.Configuration;

public sealed class BackendOptions
{
    public const string SectionName = "Backend";

    [Required, Url]
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>Clé Azure Functions. Elle reste côté serveur et n'est jamais envoyée au navigateur.</summary>
    public string? FunctionKey { get; set; }
}
