using Microsoft.AspNetCore.Http;

namespace Tenisu.Api.Exceptions;

public sealed class BadRequestException(string detail, Exception? innerException = null)
    : ApiException(StatusCodes.Status400BadRequest, "Requête invalide", detail, innerException);
