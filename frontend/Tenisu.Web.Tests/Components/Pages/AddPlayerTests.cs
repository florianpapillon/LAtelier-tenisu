using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Tenisu.Web.Components.Pages;
using Tenisu.Web.Services;
using Tenisu.Web.Tests.TestSupport;

namespace Tenisu.Web.Tests.Components.Pages;

public class AddPlayerTests
{
    private static void Fill(IRenderedComponent<AddPlayer> page)
    {
        (string Id, string Value)[] fields =
        [
            ("firstname", "Roger"), ("lastname", "Federer"), ("shortname", "R.FED"), ("countrycode", "SUI"),
            ("countrypicture", "https://example.test/f.png"), ("picture", "https://example.test/p.png"),
            ("rank", "3"), ("points", "2000"), ("weight", "85"), ("height", "185"), ("age", "37"), ("last", "11")
        ];

        foreach (var (id, value) in fields)
        {
            page.Find($"input#{id}").Change(value);
        }
    }

    [Test]
    public void AddPlayer_ValidForm_CreatesPlayerAndNavigatesToIt()
    {
        var api = new FakeTennisApiClient();
        using var context = PageContext.Create(api);
        var page = context.Render<AddPlayer>();
        Fill(page);

        page.Find("form").Submit();

        Assert.Multiple(() =>
        {
            Assert.That(api.Created!.LastName, Is.EqualTo("Federer"));
            Assert.That(context.Services.GetRequiredService<NavigationManager>().Uri, Does.EndWith("players/103"));
        });
    }

    [Test]
    public void AddPlayer_EmptyForm_DoesNotCallApi()
    {
        var api = new FakeTennisApiClient();
        using var context = PageContext.Create(api);
        var page = context.Render<AddPlayer>();

        page.Find("form").Submit();

        Assert.Multiple(() =>
        {
            Assert.That(api.Created, Is.Null);
            Assert.That(page.FindAll(".validation-message"), Is.Not.Empty);
        });
    }

    [Test]
    public void AddPlayer_ApiRejection_ShowsErrors()
    {
        var api = new FakeTennisApiClient { Failure = new ApiException("Joueur déjà existant") };
        using var context = PageContext.Create(api);
        var page = context.Render<AddPlayer>();
        Fill(page);

        page.Find("form").Submit();

        Assert.That(page.Find("[role=alert]").TextContent, Does.Contain("Joueur déjà existant"));
    }
}
