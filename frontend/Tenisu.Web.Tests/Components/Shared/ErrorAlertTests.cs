using Bunit;
using Tenisu.Web.Components.Shared;
using Tenisu.Web.Services;

namespace Tenisu.Web.Tests.Components.Shared;

public class ErrorAlertTests
{
    [Test]
    public void ErrorAlert_WithoutError_RendersNothing()
    {
        using var context = new BunitContext();

        var alert = context.Render<ErrorAlert>();

        Assert.That(alert.Markup.Trim(), Is.Empty);
    }

    [Test]
    public void ErrorAlert_ListsValidationErrors()
    {
        using var context = new BunitContext();

        var alert = context.Render<ErrorAlert>(parameters =>
            parameters.Add(a => a.Error, new ApiException("Invalide", ["un", "deux"])));

        Assert.That(alert.FindAll("li"), Has.Count.EqualTo(2));
    }
}
