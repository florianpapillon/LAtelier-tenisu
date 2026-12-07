using Bunit;
using Tenisu.Web.Components.Pages;
using Tenisu.Web.Services;
using Tenisu.Web.Tests.TestSupport;

namespace Tenisu.Web.Tests.Components.Pages;

public class PlayerDetailsTests
{
    [Test]
    public void PlayerDetails_ShowsPlayer()
    {
        using var context = PageContext.Create(new FakeTennisApiClient());

        var page = context.Render<PlayerDetails>(parameters => parameters.Add(p => p.Id, 17));

        Assert.Multiple(() =>
        {
            Assert.That(page.Find("h1").TextContent, Is.EqualTo("Rafael Nadal"));
            Assert.That(page.FindAll(".result"), Has.Count.EqualTo(2));
        });
    }

    [Test]
    public void PlayerDetails_UnknownPlayer_ShowsMessage()
    {
        using var context = PageContext.Create(new FakeTennisApiClient { Failure = new ApiException("Introuvable") });

        var page = context.Render<PlayerDetails>(parameters => parameters.Add(p => p.Id, 999));

        Assert.That(page.Find("[role=alert]").TextContent, Does.Contain("Introuvable"));
    }
}
