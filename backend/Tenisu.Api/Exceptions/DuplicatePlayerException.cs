using Microsoft.AspNetCore.Http;

namespace Tenisu.Api.Exceptions;

public sealed class DuplicatePlayerException(string firstName, string lastName)
    : ApiException(StatusCodes.Status409Conflict, "Joueur déjà existant", $"Le joueur {firstName} {lastName} existe déjà.");
