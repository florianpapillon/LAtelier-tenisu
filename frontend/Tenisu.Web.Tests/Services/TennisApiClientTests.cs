using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Tenisu.Web.Models;
using Tenisu.Web.Services;
using Tenisu.Web.Tests.TestSupport;

namespace Tenisu.Web.Tests.Services;

public class TennisApiClientTests
{
    private static TennisApiClient Client(StubHttpHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("https://api.test/") },
            NullLogger<TennisApiClient>.Instance);

    [Test]
    public async Task GetPlayersAsync_CallsEndpointAndReadsApiFormat()
    {
        var handler = StubHttpHandler.Json(HttpStatusCode.OK, """
            [{"id":17,"firstname":"Rafael","lastname":"Nadal","shortname":"R.NAD","sex":"M",
              "country":{"picture":"p","code":"ESP"},"picture":"p",
              "data":{"rank":1,"points":1982,"weight":85000,"height":185,"age":33,"last":[1,0]}}]
            """);

        var players = await Client(handler).GetPlayersAsync("M");

        Assert.Multiple(() =>
        {
            Assert.That(handler.Request!.RequestUri!.PathAndQuery, Is.EqualTo("/api/players?sex=M"));
            Assert.That(players.Single().FirstName, Is.EqualTo("Rafael"));
            Assert.That(players.Single().Data.Rank, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task CreatePlayerAsync_PostsPlayerAsJson()
    {
        var handler = StubHttpHandler.Json(HttpStatusCode.Created, """{"id":103}""");

        var p = FakeTennisApiClient.Nadal;
        var player = new NewPlayer(p.FirstName, p.LastName, p.ShortName, p.Sex, p.Country, p.Picture, p.Data);

        var created = await Client(handler).CreatePlayerAsync(player);

        Assert.Multiple(() =>
        {
            Assert.That(handler.Request!.Method, Is.EqualTo(HttpMethod.Post));
            Assert.That(handler.RequestBody, Does.Contain("\"lastName\":\"Nadal\""));
            Assert.That(created.Id, Is.EqualTo(103));
        });
    }

    [Test]
    public void ProblemResponse_ExposesDetailAndValidationErrors()
    {
        var handler = StubHttpHandler.Json(HttpStatusCode.BadRequest,
            """{"title":"Données invalides","errors":{"firstname":["requis"]}}""", "application/problem+json");

        var exception = Assert.ThrowsAsync<ApiException>(() => Client(handler).GetStatisticsAsync());

        Assert.Multiple(() =>
        {
            Assert.That(exception!.Message, Is.EqualTo("Données invalides"));
            Assert.That(exception.Errors, Is.EqualTo(new[] { "requis" }));
        });
    }

    [Test]
    public void TooManyRequests_TellsWhenToRetry()
    {
        var handler = new StubHttpHandler(() =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new(TimeSpan.FromSeconds(60));
            return response;
        });

        var exception = Assert.ThrowsAsync<ApiException>(() => Client(handler).GetPlayersAsync());

        Assert.That(exception!.Message, Does.Contain("Limite").And.Contain("60 secondes"));
    }

    [Test]
    public void NetworkFailure_IsReportedAsApiException() =>
        Assert.ThrowsAsync<ApiException>(
            () => Client(new StubHttpHandler(() => throw new HttpRequestException())).GetPlayerAsync(1));

    [Test]
    public void UnexpectedContent_IsReportedAsApiException() =>
        Assert.ThrowsAsync<ApiException>(
            () => Client(StubHttpHandler.Json(HttpStatusCode.OK, "<html>")).GetPlayerAsync(1));
}
