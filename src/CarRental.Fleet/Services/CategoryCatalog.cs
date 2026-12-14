using CarRental.Fleet.Models.Categories;
using CarRental.Shared.Configuration;

namespace CarRental.Fleet.Services;

public sealed class CategoryCatalog
{
    private readonly Dictionary<string, CarCategory> _categories;

    public CategoryCatalog(PricingOptions options)
    {
        CarCategory[] categories =
        {
            new EconomicCategory(
                options.Economic.DailyRate,
                options.Economic.DiscountThreshold,
                options.Economic.Discount),

            new SuvCategory(
                options.SUV.DailyRate,
                options.SUV.DiscountThreshold,
                options.SUV.Discount),

            new PremiumCategory(
                options.Premium.DailyRate,
                options.Premium.InsurancePerDay)
        };

        _categories = categories.ToDictionary(
            category => category.Name,
            StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<CarCategory> GetAll()
    {
        return _categories.Values.ToList().AsReadOnly();
    }

    public CarCategory GetByName(string name)
    {
        if (!string.IsNullOrWhiteSpace(name) &&
            _categories.TryGetValue(name.Trim(), out var category))
        {
            return category;
        }

        throw new KeyNotFoundException(
            $"Unknown car category: {name}");
    }
}
