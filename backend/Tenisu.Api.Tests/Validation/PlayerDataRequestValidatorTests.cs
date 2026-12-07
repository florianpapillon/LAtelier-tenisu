using Tenisu.Api.Contracts;
using Tenisu.Api.Tests.TestSupport;
using Tenisu.Api.Validation;

namespace Tenisu.Api.Tests.Validation;

public class PlayerDataRequestValidatorTests
{
    private static IEnumerable<TestCaseData> InvalidData()
    {
        var valid = TestData.ValidRequest().Data!;

        yield return new TestCaseData(valid with { Rank = 0 }, "rank");
        yield return new TestCaseData(valid with { Points = -1 }, "points");
        yield return new TestCaseData(valid with { Weight = 80 }, "weight");
        yield return new TestCaseData(valid with { Height = 0 }, "height");
        yield return new TestCaseData(valid with { Age = null }, "age");
        yield return new TestCaseData(valid with { Last = [2] }, "last");
        yield return new TestCaseData(valid with { Last = [1, 1, 1, 1, 1, 1] }, "last");
    }

    [TestCaseSource(nameof(InvalidData))]
    public void Validate_OutOfRangeValue_IsRejected(PlayerDataRequest data, string property)
    {
        var errors = new PlayerDataRequestValidator().Validate(data).Errors;

        Assert.That(errors.Select(error => error.PropertyName), Is.EqualTo(new[] { property }));
    }
}
