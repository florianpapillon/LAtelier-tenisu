using Microsoft.AspNetCore.Http;

namespace Tenisu.Api.Exceptions;

public sealed class ConcurrentUpdateException()
    : ApiException(StatusCodes.Status409Conflict, "Modification concurrente",
        "Les données ont été modifiées en même temps par une autre requête. Veuillez réessayer.");
