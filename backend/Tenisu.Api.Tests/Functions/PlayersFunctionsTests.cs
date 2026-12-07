using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using NSubstitute;
using Tenisu.Api.Contracts;
using Tenisu.Api.Exceptions;
using Tenisu.Api.Functions;
using Tenisu.Api.Services.Interfaces;
using Tenisu.Api.Tests.TestSupport;

namespace Tenisu.Api.Tests.Functions;

public class PlayersFunctionsTests
{
    private IPlayerService _service = null!;
    private PlayersFunctions _functions = null!;

    [SetUp]
    public void SetUp()
    {
        _service = Substitute.For<IPlayerService>();
        _functions = new PlayersFunctions(_service);
    }

    private static HttpRequest Request(string body = "", string contentType = "application/json")
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = contentType;
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
        return context.Request;
    }

    [Test]
    public async Task GetPlayers_ForwardsQueryFilters()
    {
        var request = Request();
        request.QueryString = new QueryString("?sex=F&country=USA");

        var result = await _functions.GetPlayers(request, default);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        await _service.Received(1).GetPlayersAsync("F", "USA", default);
    }

    [Test]
    public async Task GetPlayerById_ReturnsOkWithPlayer()
    {
        var player = TestData.Player(7);
        _service.GetByIdAsync(7, default).Returns(player);

        var result = await _functions.GetPlayerById(Request(), 7, default);

        Assert.That(((OkObjectResult)result).Value, Is.SameAs(player));
    }

    [Test]
    public async Task CreatePlayer_ReturnsCreatedWithLocation()
    {
        _service.CreateAsync(Arg.Any<CreatePlayerRequest>(), default).Returns(TestData.Player(103));

        var result = await _functions.CreatePlayer(Request("""{"firstname":"Roger"}"""), default);

        Assert.That(((CreatedResult)result).Location, Is.EqualTo("/api/players/103"));
        await _service.Received(1).CreateAsync(Arg.Is<CreatePlayerRequest>(r => r.FirstName == "Roger"), default);
    }

    [TestCase("")]
    [TestCase("{ not json")]
    [TestCase("null")]
    [TestCase("""{"data":{"rank":"first"}}""")]
    public void CreatePlayer_UnreadableBody_Throws(string body) =>
        Assert.ThrowsAsync<BadRequestException>(() => _functions.CreatePlayer(Request(body), default));

    [Test]
    public void CreatePlayer_NotJson_Throws() =>
        Assert.ThrowsAsync<UnsupportedMediaTypeException>(
            () => _functions.CreatePlayer(Request("a=b", "application/x-www-form-urlencoded"), default));

    [Test]
    public async Task DeletePlayer_ReturnsNoContent()
    {
        var result = await _functions.DeletePlayer(Request(), 17, default);

        Assert.That(result, Is.InstanceOf<NoContentResult>());
        await _service.Received(1).DeleteAsync(17, default);
    }

    [Test]
    public void EveryHttpTrigger_RequiresAFunctionKey()
    {
        var levels = typeof(PlayersFunctions).Assembly.GetTypes()
            .SelectMany(type => type.GetMethods())
            .SelectMany(method => method.GetParameters())
            .Select(parameter => parameter.GetCustomAttribute<HttpTriggerAttribute>())
            .OfType<HttpTriggerAttribute>()
            .Select(trigger => trigger.AuthLevel)
            .ToList();

        Assert.That(levels, Is.Not.Empty.And.All.EqualTo(AuthorizationLevel.Function));
    }
}
