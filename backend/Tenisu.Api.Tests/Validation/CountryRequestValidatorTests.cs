using Tenisu.Api.Contracts;
using Tenisu.Api.Validation;

namespace Tenisu.Api.Tests.Validation;

public class CountryRequestValidatorTests
{
    [TestCase("FRA", true)]
    [TestCase("fr", false)]
    [TestCase("FRAN", false)]
    [TestCase("FRA\n", false)]
    [TestCase(null, false)]
    public void Validate_ChecksCountryCode(string? code, bool expected)
    {
        var result = new CountryRequestValidator()
            .Validate(new CountryRequest("https://example.test/flag.png", code));

        Assert.That(result.IsValid, Is.EqualTo(expected));
    }
}
