namespace CarRental.Fleet.Models.Categories;

public sealed class SuvCategory : CarCategory
{
    public override string Name => "SUV";

    public int DiscountThreshold { get; }

    public decimal Discount { get; }

    public SuvCategory(
        decimal dailyRate,
        int discountThreshold,
        decimal discount)
        : base(dailyRate)
    {
        if (discountThreshold <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(discountThreshold));

        if (discount < 0 || discount > 1)
            throw new ArgumentOutOfRangeException(
                nameof(discount));

        DiscountThreshold = discountThreshold;
        Discount = discount;
    }

    protected override decimal CalculateCore(int days)
    {
        decimal price = days * DailyRate;

        if (days >= DiscountThreshold)
            price *= 1 - Discount;

        return price;
    }
}
