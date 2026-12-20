using CarRental.Rentals.Models;
using CarRental.Reports.Models;
using CarRental.Shared.Enums;

namespace CarRental.Reports.Services;

public sealed class RevenueReportCalculator
{
    private static bool IsCompleted(
        Rental rental,
        ReportPeriod period)
    {
        return rental.Status == RentalStatus.Closed
            && rental.ClosedAt.HasValue
            && period.Contains(rental.ClosedAt.Value);
    }

    private static bool IsCancelled(
        Rental rental,
        ReportPeriod period)
    {
        return rental.Status == RentalStatus.Cancelled
            && rental.CancelledAt.HasValue
            && period.Contains(rental.CancelledAt.Value);
    }

    public IReadOnlyList<CategoryRevenueReport> ByCategory(
        IEnumerable<Rental> rentals,
        ReportPeriod period)
    {
        ArgumentNullException.ThrowIfNull(rentals);
        ArgumentNullException.ThrowIfNull(period);

        return rentals
            .Where(r => IsCompleted(r, period)
                     || IsCancelled(r, period))
            .GroupBy(r => r.CategoryName,
                StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var completed = group
                    .Where(r => IsCompleted(r, period))
                    .ToList();

                var cancelled = group
                    .Where(r => IsCancelled(r, period))
                    .ToList();

                return new CategoryRevenueReport(
                    group.Key,
                    completed.Count,
                    cancelled.Count,
                    completed.Sum(r => r.ReservedPrice),
                    cancelled.Sum(r => r.FinalCost ?? 0m),
                    completed.Sum(r => r.ExtraMileageCost),
                    completed.Sum(r => r.LateReturnCost),
                    completed.Sum(r => r.DamageCost));
            })
            .OrderByDescending(r => r.TotalRevenue)
            .ThenBy(r => r.Category)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<VehicleRevenueReport> ByVehicle(
        IEnumerable<Rental> rentals,
        ReportPeriod period)
    {
        ArgumentNullException.ThrowIfNull(rentals);
        ArgumentNullException.ThrowIfNull(period);

        return rentals
            .Where(r => IsCompleted(r, period)
                     || IsCancelled(r, period))
            .GroupBy(r => r.CarId)
            .Select(group =>
            {
                var latest = group
                    .OrderByDescending(r => r.CreatedAt)
                    .ThenBy(r => r.Id)
                    .First();

                return new VehicleRevenueReport(
                    group.Key,
                    latest.PlateNumber,
                    latest.CategoryName,
                    group.Count(r => IsCompleted(r, period)),
                    group.Sum(r => r.FinalCost ?? 0m));
            })
            .OrderByDescending(r => r.TotalRevenue)
            .ThenBy(r => r.PlateNumber)
            .ToList()
            .AsReadOnly();
    }
}
