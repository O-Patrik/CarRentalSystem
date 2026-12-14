using CarRental.Fleet.Services;
using CarRental.Shared.Configuration;
using Xunit;

namespace CarRental.Core.Tests;

public class CategoryCatalogTests
{
    private static PricingOptions CreateOptions()
    {
        return new PricingOptions
        {
            Economic = new DiscountPricingOptions
            {
                DailyRate = 150m,
                DiscountThreshold = 7,
                Discount = 0.10m
            },

            SUV = new DiscountPricingOptions
            {
                DailyRate = 250m,
                DiscountThreshold = 7,
                Discount = 0.15m
            },

            Premium = new PremiumPricingOptions
            {
                DailyRate = 400m,
                InsurancePerDay = 50m
            }
        };
    }

    [Fact]
    public void Catalog_ContainsThreeCategories()
    {
        var catalog = new CategoryCatalog(CreateOptions());

        Assert.Equal(3, catalog.GetAll().Count);
    }

    [Fact]
    public void GetByName_IgnoresCase()
    {
        var catalog = new CategoryCatalog(CreateOptions());

        var category = catalog.GetByName("economic");

        Assert.Equal(945m, category.CalculatePrice(7));
    }

    [Fact]
    public void GetByName_UnknownCategory_Throws()
    {
        var catalog = new CategoryCatalog(CreateOptions());

        Assert.Throws<KeyNotFoundException>(
            () => catalog.GetByName("Unknown"));
    }
}
