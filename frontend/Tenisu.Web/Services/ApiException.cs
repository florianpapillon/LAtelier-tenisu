namespace Tenisu.Web.Services;

/// <summary>Erreur dont le message peut être affiché à l'utilisateur.</summary>
public sealed class ApiException(string message, IReadOnlyList<string>? errors = null, Exception? innerException = null)
    : Exception(message, innerException)
{
    public IReadOnlyList<string> Errors { get; } = errors ?? [];
}
