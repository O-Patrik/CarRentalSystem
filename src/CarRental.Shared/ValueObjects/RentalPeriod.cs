namespace CarRental.Shared.ValueObjects;

public sealed record RentalPeriod
{
    public DateTimeOffset StartDate { get; }

    public DateTimeOffset EndDate { get; }

    public int Days => (int)Math.Ceiling(
        (decimal)(EndDate - StartDate).Ticks /
        TimeSpan.TicksPerDay);

    public RentalPeriod(
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        if (endDate <= startDate)
        {
            throw new ArgumentException(
                "End date must be after start date.");
        }

        StartDate = startDate;
        EndDate = endDate;
    }

    public bool Overlaps(RentalPeriod other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return StartDate < other.EndDate &&
               EndDate > other.StartDate;
    }
}
