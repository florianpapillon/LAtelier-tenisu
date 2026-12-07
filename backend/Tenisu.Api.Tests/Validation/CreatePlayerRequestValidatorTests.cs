using Tenisu.Api.Contracts;
using Tenisu.Api.Tests.TestSupport;
using Tenisu.Api.Validation;

namespace Tenisu.Api.Tests.Validation;

public class CreatePlayerRequestValidatorTests
{
    private readonly CreatePlayerRequestValidator _validator = new();

    private IEnumerable<string> InvalidProperties(CreatePlayerRequest request) =>
        _validator.Validate(request).Errors.Select(error => error.PropertyName).Distinct();

    [Test]
    public void Validate_ValidRequest_HasNoError() =>
        Assert.That(InvalidProperties(TestData.ValidRequest()), Is.Empty);

    [Test]
    public void Validate_EmptyRequest_ReportsEveryRequiredField()
    {
        var request = new CreatePlayerRequest(null, null, null, null, null, null, null);

        Assert.That(InvalidProperties(request), Is.EquivalentTo(
            new[] { "firstname", "lastname", "shortname", "sex", "country", "picture", "data" }));
    }

    [TestCase("X")]
    [TestCase("m")]
    public void Validate_UnknownSex_IsRejected(string sex) =>
        Assert.That(InvalidProperties(TestData.ValidRequest() with { Sex = sex }), Is.EqualTo(new[] { "sex" }));

    [TestCase("not-a-url")]
    [TestCase("http://example.test/a.png")]
    [TestCase("javascript:alert(1)")]
    public void Validate_NonHttpsPicture_IsRejected(string picture) =>
        Assert.That(InvalidProperties(TestData.ValidRequest() with { Picture = picture }),
            Is.EqualTo(new[] { "picture" }));
}
