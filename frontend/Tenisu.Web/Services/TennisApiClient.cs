using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tenisu.Web.Models;

namespace Tenisu.Web.Services;

public sealed class TennisApiClient(HttpClient http, ILogger<TennisApiClient> logger) : ITennisApiClient
{
    private const string Unavailable = "Le service est momentanément indisponible.";

    public Task<IReadOnlyList<Player>> GetPlayersAsync(string? sex = null, CancellationToken cancellationToken = default)
    {
        var uri = string.IsNullOrEmpty(sex) ? "api/players" : $"api/players?sex={Uri.EscapeDataString(sex)}";

        return SendAsync<IReadOnlyList<Player>>(() => http.GetAsync(uri, cancellationToken), cancellationToken);
    }

    public Task<Player> GetPlayerAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync<Player>(() => http.GetAsync($"api/players/{id}", cancellationToken), cancellationToken);

    public Task<Statistics> GetStatisticsAsync(CancellationToken cancellationToken = default) =>
        SendAsync<Statistics>(() => http.GetAsync("api/statistics", cancellationToken), cancellationToken);

    public Task<Player> CreatePlayerAsync(NewPlayer player, CancellationToken cancellationToken = default) =>
        SendAsync<Player>(() => http.PostAsJsonAsync("api/players", player, cancellationToken), cancellationToken);

    private async Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await send();

            if (!response.IsSuccessStatusCode)
            {
                throw await ToExceptionAsync(response, cancellationToken);
            }

            return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                ?? throw new ApiException(Unavailable);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException
            || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogError(exception, "Échec de l'appel au backend");
            throw new ApiException(Unavailable, innerException: exception);
        }
    }

    private async Task<ApiException> ToExceptionAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        logger.LogWarning("Le backend a répondu {StatusCode}", (int)response.StatusCode);

        if (response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            return RateLimitExceeded(response);
        }

        if (response.Content.Headers.ContentType?.MediaType != "application/problem+json")
        {
            return new ApiException(Unavailable);
        }

        var problem = await response.Content.ReadFromJsonAsync<Problem>(cancellationToken);

        return new ApiException(
            problem?.Detail ?? problem?.Title ?? Unavailable,
            problem?.Errors?.SelectMany(error => error.Value).ToList());
    }

    private static ApiException RateLimitExceeded(HttpResponseMessage response)
    {
        var delay = response.Headers.RetryAfter?.Delta is { } retryAfter
            ? $"dans {Math.Ceiling(retryAfter.TotalSeconds)} secondes"
            : "dans quelques instants";

        return new ApiException($"Limite d'appels à l'API dépassée. Veuillez réessayer {delay}.");
    }

    private sealed record Problem(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
