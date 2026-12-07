using Microsoft.AspNetCore.Http;

namespace Tenisu.Api.Exceptions;

public sealed class PlayerNotFoundException(int id)
    : ApiException(StatusCodes.Status404NotFound, "Joueur introuvable", $"Aucun joueur avec l'identifiant {id}.");
