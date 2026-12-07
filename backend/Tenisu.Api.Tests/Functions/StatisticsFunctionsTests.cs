using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Tenisu.Api.Functions;
using Tenisu.Api.Models;
using Tenisu.Api.Services.Interfaces;

namespace Tenisu.Api.Tests.Functions;

public class StatisticsFunctionsTests
{
    [Test]
    public async Task GetStatistics_ReturnsOkWithStatistics()
    {
        var statistics = new Statistics(null, 23.36, 185);
        var service = Substitute.For<IStatisticsService>();
        service.GetStatisticsAsync(default).Returns(statistics);

        var result = await new StatisticsFunctions(service).GetStatistics(new DefaultHttpContext().Request, default);

        Assert.That(((OkObjectResult)result).Value, Is.SameAs(statistics));
    }
}
