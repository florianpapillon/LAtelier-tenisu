using Microsoft.AspNetCore.Http;

namespace Tenisu.Api.Exceptions;

public sealed class UnsupportedMediaTypeException()
    : ApiException(StatusCodes.Status415UnsupportedMediaType, "Format non pris en charge",
        "Le corps de la requête doit être au format application/json.");
