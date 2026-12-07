using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Tenisu.Api.Contracts;
using Tenisu.Api.Exceptions;
using Tenisu.Api.Services.Interfaces;

namespace Tenisu.Api.Functions;

public sealed class PlayersFunctions(IPlayerService players)
{
    [Function("GetPlayers")]
    public async Task<IActionResult> GetPlayers(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "players")] HttpRequest request,
        CancellationToken cancellationToken) =>
        new OkObjectResult(await players.GetPlayersAsync(
            request.Query["sex"], request.Query["country"], cancellationToken));

    [Function("GetPlayerById")]
    public async Task<IActionResult> GetPlayerById(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "players/{id:int}")] HttpRequest request,
        int id,
        CancellationToken cancellationToken) =>
        new OkObjectResult(await players.GetByIdAsync(id, cancellationToken));

    [Function("CreatePlayer")]
    public async Task<IActionResult> CreatePlayer(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "players")] HttpRequest request,
        CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(request, cancellationToken);
        var player = await players.CreateAsync(body, cancellationToken);

        return new CreatedResult($"/api/players/{player.Id}", player);
    }

    [Function("DeletePlayer")]
    public async Task<IActionResult> DeletePlayer(
        [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "players/{id:int}")] HttpRequest request,
        int id,
        CancellationToken cancellationToken)
    {
        await players.DeleteAsync(id, cancellationToken);

        return new NoContentResult();
    }

    private static async Task<CreatePlayerRequest> ReadBodyAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        if (!request.HasJsonContentType())
        {
            throw new UnsupportedMediaTypeException();
        }

        try
        {
            return await request.ReadFromJsonAsync<CreatePlayerRequest>(cancellationToken)
                ?? throw new BadRequestException("Le corps de la requête est vide.");
        }
        catch (JsonException exception)
        {
            throw new BadRequestException("Le corps de la requête n'est pas un JSON valide.", exception);
        }
    }
}
