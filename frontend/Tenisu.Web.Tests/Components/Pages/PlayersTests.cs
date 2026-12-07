using Bunit;
using Tenisu.Web.Components.Pages;
using Tenisu.Web.Services;
using Tenisu.Web.Tests.TestSupport;

namespace Tenisu.Web.Tests.Components.Pages;

public class PlayersTests
{
    [Test]
    public void Players_ListsPlayersWithLinkToDetails()
    {
        using var context = PageContext.Create(new FakeTennisApiClient());

        var page = context.Render<Players>();

        Assert.That(page.Find("tbody a").GetAttribute("href"), Is.EqualTo("players/17"));
    }

    [Test]
    public void Players_ChangingFilter_ReloadsList()
    {
        var api = new FakeTennisApiClient();
        using var context = PageContext.Create(api);
        var page = context.Render<Players>();

        page.Find("select#sex").Change("F");

        Assert.That(api.RequestedSexes, Is.EqualTo(new[] { "", "F" }));
    }

    [Test]
    public void Players_ApiFailure_ShowsMessage()
    {
        using var context = PageContext.Create(new FakeTennisApiClient { Failure = new ApiException("Indisponible") });

        var page = context.Render<Players>();

        Assert.That(page.Find("[role=alert]").TextContent, Does.Contain("Indisponible"));
    }
}
