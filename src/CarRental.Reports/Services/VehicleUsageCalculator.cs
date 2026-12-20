using CarRental.Fleet.Models;
using CarRental.Rentals.Models;
using CarRental.Reports.Models;
using CarRental.Shared.Enums;

namespace CarRental.Reports.Services;

public sealed class VehicleUsageCalculator
{
    public VehicleUsageReport Calculate(
        Car car,
        IEnumerable<Rental> rentals,
        ReportPeriod period,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(car);
        ArgumentNullException.ThrowIfNull(rentals);
        ArgumentNullException.ThrowIfNull(period);

        var intervals =
            new List<(DateTimeOffset Start, DateTimeOffset End)>();

        foreach (var rental in rentals.Where(r => r.CarId == car.Id))
        {
            if (rental.Status is not (
                RentalStatus.InProgress or
                RentalStatus.Returned or
                RentalStatus.Closed))
            {
                continue;
            }

            if (!rental.PickedUpAt.HasValue)
                continue;

            var actualStart = rental.PickedUpAt.Value;
            var actualEnd = rental.ReturnedAt ?? now;

            if (actualEnd > now)
                actualEnd = now;

            var start = actualStart > period.StartDate
                ? actualStart
                : period.StartDate;

            var end = actualEnd < period.EndDate
                ? actualEnd
                : period.EndDate;

            if (end > start)
                intervals.Add((start, end));
        }

        int rentalCount = intervals.Count;

        var ordered = intervals
            .OrderBy(x => x.Start)
            .ThenBy(x => x.End)
            .ToList();

        long totalTicks = 0;

        if (ordered.Count > 0)
        {
            var currentStart = ordered[0].Start;
            var currentEnd = ordered[0].End;

            foreach (var interval in ordered.Skip(1))
            {
                if (interval.Start <= currentEnd)
                {
                    if (interval.End > currentEnd)
                        currentEnd = interval.End;
                }
                else
                {
                    totalTicks +=
                        (currentEnd - currentStart).Ticks;

                    currentStart = interval.Start;
                    currentEnd = interval.End;
                }
            }

            totalTicks +=
                (currentEnd - currentStart).Ticks;
        }

        decimal rentedDays =
            (decimal)totalTicks / TimeSpan.TicksPerDay;

        decimal periodDays =
            (decimal)(period.EndDate - period.StartDate).Ticks
            / TimeSpan.TicksPerDay;

        decimal utilization =
            rentedDays / periodDays * 100m;

        return new VehicleUsageReport(
            car.Id,
            car.PlateNumber.Value,
            car.Brand,
            car.Model,
            car.Category.Name,
            rentalCount,
            decimal.Round(rentedDays, 4),
            decimal.Round(periodDays, 4),
            decimal.Round(utilization, 2));
    }
}
