using System.ComponentModel.DataAnnotations;
using Tenisu.Web.Models;

namespace Tenisu.Web.Tests.Models;

public class PlayerFormTests
{
    [Test]
    public void ToNewPlayer_ConvertsUnitsAndResults()
    {
        var form = new PlayerForm
        {
            FirstName = " Roger ", LastName = "Federer", ShortName = "R.FED", CountryCode = "sui",
            CountryPicture = "https://example.test/f.png", Picture = "https://example.test/p.png",
            Rank = 3, Points = 2000, WeightKg = 85, Height = 185, Age = 37, LastResults = "101"
        };

        var player = form.ToNewPlayer();

        Assert.Multiple(() =>
        {
            Assert.That(player.FirstName, Is.EqualTo("Roger"));
            Assert.That(player.Country.Code, Is.EqualTo("SUI"));
            Assert.That(player.Data.Weight, Is.EqualTo(85_000));
            Assert.That(player.Data.Last, Is.EqualTo(new[] { 1, 0, 1 }));
        });
    }

    [Test]
    public void EmptyForm_IsInvalid()
    {
        var form = new PlayerForm();

        Assert.That(Validator.TryValidateObject(form, new ValidationContext(form), [], true), Is.False);
    }
}
