using Azure;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Polly.RateLimiting;
using Tenisu.Api.Errors;
using Tenisu.Api.Exceptions;

namespace Tenisu.Api.Tests.Errors;

public class ProblemDetailsMapperTests
{
    private static IEnumerable<TestCaseData> Exceptions()
    {
        yield return new TestCaseData(new BadRequestException("x"), 400);
        yield return new TestCaseData(new PlayerNotFoundException(1), 404);
        yield return new TestCaseData(new DuplicatePlayerException("a", "b"), 409);
        yield return new TestCaseData(new ConcurrentUpdateException(), 409);
        yield return new TestCaseData(new UnsupportedMediaTypeException(), 415);
        yield return new TestCaseData(new RateLimiterRejectedException(), 429);
        yield return new TestCaseData(new RequestFailedException(500, "storage"), 503);
        yield return new TestCaseData(new InvalidOperationException("boom"), 500);
    }

    [TestCaseSource(nameof(Exceptions))]
    public void Map_ReturnsExpectedStatus(Exception exception, int status) =>
        Assert.That(ProblemDetailsMapper.Map(exception).Status, Is.EqualTo(status));

    [Test]
    public void Map_UnexpectedException_HidesInternalMessage()
    {
        var problem = ProblemDetailsMapper.Map(new InvalidOperationException("secret"));

        Assert.That(problem.Detail, Does.Not.Contain("secret"));
    }

    [Test]
    public void Map_ValidationException_GroupsErrorsByProperty()
    {
        var exception = new ValidationException(
            [new ValidationFailure("firstname", "a"), new ValidationFailure("firstname", "b")]);

        var problem = (ValidationProblemDetails)ProblemDetailsMapper.Map(exception);

        Assert.That(problem.Errors["firstname"], Is.EqualTo(new[] { "a", "b" }));
    }
}
