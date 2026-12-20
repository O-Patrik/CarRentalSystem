namespace EquipmentRental.Demo.Models;

public sealed class Equipment
{
    public Guid Id { get; }
    public string Name { get; }
    public string Category { get; }
    public decimal DailyRate { get; }

    public bool IsRented { get; private set; }

    public Equipment(
        Guid id,
        string name,
        string category,
        decimal dailyRate)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid equipment ID.");

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);

        if (dailyRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(dailyRate));

        Id = id;
        Name = name.Trim();
        Category = category.Trim();
        DailyRate = dailyRate;
    }

    public decimal CalculatePrice(int days)
    {
        if (days < 1 || days > 30)
            throw new ArgumentOutOfRangeException(nameof(days));

        return decimal.Round(
            DailyRate * days,
            2,
            MidpointRounding.AwayFromZero);
    }

    public decimal Rent(int days)
    {
        if (IsRented)
            throw new InvalidOperationException(
                "Equipment is already rented.");

        decimal price = CalculatePrice(days);

        IsRented = true;

        return price;
    }

    public void Return()
    {
        if (!IsRented)
            throw new InvalidOperationException(
                "Equipment is not rented.");

        IsRented = false;
    }
}
