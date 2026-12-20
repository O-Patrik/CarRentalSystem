namespace CarRental.Reports.Models;

public sealed record ReportPeriod
{
    public DateTimeOffset StartDate { get; }
    public DateTimeOffset EndDate { get; }

    public ReportPeriod(
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        if (endDate <= startDate)
            throw new ArgumentException(
                "Report end date must be after start date.");

        StartDate = startDate;
        EndDate = endDate;
    }

    public double TotalDays =>
        (EndDate - StartDate).TotalDays;

    public bool Contains(DateTimeOffset date) =>
        date >= StartDate && date < EndDate;
}
