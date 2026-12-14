using CarRental.Fleet.Models.Categories;
using Xunit;

namespace CarRental.Core.Tests;

public class CategoryPricingTests
{
    [Theory]
    [InlineData(1, 150)]
    [InlineData(6, 900)]
    [InlineData(7, 945)]
    public void Economic_CalculatesCorrectPrice(
        int days, int expected)
    {
        CarCategory category =
            new EconomicCategory(150m, 7, 0.10m);

        Assert.Equal(
            (decimal)expected,
            category.CalculatePrice(days));
    }

    [Theory]
    [InlineData(1, 250)]
    [InlineData(6, 1500)]
    [InlineData(8, 1700)]
    public void Suv_CalculatesCorrectPrice(
        int days, int expected)
    {
        CarCategory category =
            new SuvCategory(250m, 7, 0.15m);

        Assert.Equal(
            (decimal)expected,
            category.CalculatePrice(days));
    }

    [Theory]
    [InlineData(1, 450)]
    [InlineData(7, 3150)]
    [InlineData(30, 13500)]
    public void Premium_IncludesInsurance(
        int days, int expected)
    {
        CarCategory category =
            new PremiumCategory(400m, 50m);

        Assert.Equal(
            (decimal)expected,
            category.CalculatePrice(days));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CalculatePrice_InvalidDuration_Throws(
        int days)
    {
        CarCategory category =
            new EconomicCategory(150m, 7, 0.10m);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => category.CalculatePrice(days));
    }

    [Fact]
    public void Categories_SupportPolymorphicCalculation()
    {
        CarCategory[] categories =
        {
            new EconomicCategory(150m, 7, 0.10m),
            new SuvCategory(250m, 7, 0.15m),
            new PremiumCategory(400m, 50m)
        };

        decimal[] prices = categories
            .Select(category => category.CalculatePrice(7))
            .ToArray();

        Assert.Equal(
            new[] { 945m, 1487.50m, 3150m },
            prices);
    }

    [Fact]
    public void Economic_SupportsCustomPricing()
    {
        CarCategory category =
            new EconomicCategory(200m, 5, 0.20m);

        Assert.Equal(800m, category.CalculatePrice(5));
    }
}
