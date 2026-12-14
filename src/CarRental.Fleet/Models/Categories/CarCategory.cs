namespace CarRental.Fleet.Models.Categories;

public abstract class CarCategory
{
    public abstract string Name { get; }

    public decimal DailyRate { get; }

    protected CarCategory(decimal dailyRate)
    {
        if (dailyRate <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(dailyRate));

        DailyRate = dailyRate;
    }

    public decimal CalculatePrice(int days)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(days));

        return decimal.Round(
            CalculateCore(days),
            2,
            MidpointRounding.AwayFromZero);
    }

    protected abstract decimal CalculateCore(int days);
}
