using Bunit;
using Tenisu.Web.Components.Pages;
using Tenisu.Web.Models;
using Tenisu.Web.Tests.TestSupport;

namespace Tenisu.Web.Tests.Components.Pages;

public class StatisticsDashboardTests
{
    [Test]
    public void StatisticsDashboard_ShowsThreeStatistics()
    {
        using var context = PageContext.Create(new FakeTennisApiClient());

        var page = context.Render<StatisticsDashboard>();

        Assert.That(page.FindAll(".value").Select(e => e.TextContent.Trim()),
            Has.Some.Contains("SRB").And.Some.Contains("185 cm"));
    }

    [Test]
    public void StatisticsDashboard_NoData_ShowsDashes()
    {
        var api = new FakeTennisApiClient { Statistics = new Statistics(null, null, null) };
        using var context = PageContext.Create(api);

        var page = context.Render<StatisticsDashboard>();

        Assert.That(page.FindAll(".value").Select(e => e.TextContent.Trim()), Is.All.EqualTo("–"));
    }
}
