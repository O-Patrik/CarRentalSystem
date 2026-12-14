namespace CarRental.Shared.Configuration;

public sealed class PricingOptions
{
    public DiscountPricingOptions Economic { get; init; } = new();

    public DiscountPricingOptions SUV { get; init; } = new();

    public PremiumPricingOptions Premium { get; init; } = new();
}

public sealed class DiscountPricingOptions
{
    public decimal DailyRate { get; init; }

    public int DiscountThreshold { get; init; }

    public decimal Discount { get; init; }
}

public sealed class PremiumPricingOptions
{
    public decimal DailyRate { get; init; }

    public decimal InsurancePerDay { get; init; }
}
