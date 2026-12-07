using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Tenisu.Web.Services;

namespace Tenisu.Web.Tests.TestSupport;

internal static class PageContext
{
    public static BunitContext Create(ITennisApiClient api)
    {
        var context = new BunitContext();
        context.Services.AddSingleton(api);
        return context;
    }
}
