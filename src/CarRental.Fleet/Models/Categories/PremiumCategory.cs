namespace CarRental.Fleet.Models.Categories;

public sealed class PremiumCategory : CarCategory
{
    public override string Name => "Premium";

    public decimal InsurancePerDay { get; }

    public PremiumCategory(
        decimal dailyRate,
        decimal insurancePerDay)
        : base(dailyRate)
    {
        if (insurancePerDay < 0)
            throw new ArgumentOutOfRangeException(
                nameof(insurancePerDay));

        InsurancePerDay = insurancePerDay;
    }

    protected override decimal CalculateCore(int days)
    {
        return days * (DailyRate + InsurancePerDay);
    }
}
