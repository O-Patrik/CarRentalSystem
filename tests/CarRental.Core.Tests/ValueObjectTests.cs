using CarRental.Fleet.Models.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public class ValueObjectTests
{
    [Theory]
    [InlineData("tm 25 abc")]
    [InlineData("TM-25-ABC")]
    public void LicensePlate_NormalizesValue(string input)
    {
        var plate = new LicensePlate(input);

        Assert.Equal("TM25ABC", plate.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("TM@25")]
    public void LicensePlate_InvalidValue_Throws(string input)
    {
        Assert.Throws<ArgumentException>(
            () => new LicensePlate(input));
    }

    [Fact]
    public void LicensePlate_SameValue_AreEqual()
    {
        var first = new LicensePlate("tm 25 abc");
        var second = new LicensePlate("TM25ABC");

        Assert.Equal(first, second);
    }

    [Fact]
    public void Mileage_ValidValue_IsStored()
    {
        var mileage = new Mileage(25000);

        Assert.Equal(25000, mileage.Kilometers);
    }

    [Fact]
    public void Mileage_NegativeValue_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Mileage(-1));
    }
}
