namespace Tenisu.Api.Exceptions;

/// <summary>Erreur fonctionnelle dont le message peut être renvoyé au client.</summary>
public abstract class ApiException(int statusCode, string title, string detail, Exception? innerException = null)
    : Exception(detail, innerException)
{
    public int StatusCode { get; } = statusCode;

    public string Title { get; } = title;
}
