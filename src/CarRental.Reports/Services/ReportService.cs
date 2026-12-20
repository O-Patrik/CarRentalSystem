using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Models;
using CarRental.Reports.Interfaces;
using CarRental.Reports.Models;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;

namespace CarRental.Reports.Services;

public sealed class ReportService : IReportService
{
    private readonly ICarRepository _cars;
    private readonly IRentalRepository _rentals;
    private readonly ICurrentUser _session;
    private readonly FleetUsageReportBuilder _usage;
    private readonly RevenueReportCalculator _revenue;

    public ReportService(
        ICarRepository cars,
        IRentalRepository rentals,
        ICurrentUser session,
        FleetUsageReportBuilder usage,
        RevenueReportCalculator revenue)
    {
        _cars = cars;
        _rentals = rentals;
        _session = session;
        _usage = usage;
        _revenue = revenue;
    }

    public IReadOnlyList<VehicleUsageReport> GetVehicleUsage(
        ReportPeriod period)
    {
        RequireAdministrator();
        ArgumentNullException.ThrowIfNull(period);

        return _usage.Build(period);
    }

    public IReadOnlyList<CategoryRevenueReport> GetCategoryRevenue(
        ReportPeriod period)
    {
        RequireAdministrator();
        ArgumentNullException.ThrowIfNull(period);

        return _revenue.ByCategory(
            _rentals.GetAll(), period);
    }

    public IReadOnlyList<VehicleRevenueReport> GetVehicleRevenue(
        ReportPeriod period)
    {
        RequireAdministrator();
        ArgumentNullException.ThrowIfNull(period);

        return _revenue.ByVehicle(
            _rentals.GetAll(), period);
    }

    private static bool OverlapsPeriod(
        Rental rental,
        ReportPeriod period)
    {
        return rental.Period.StartDate < period.EndDate
            && rental.Period.EndDate > period.StartDate;
    }

    public IReadOnlyList<RentalStatusReport>
        GetRentalStatusDistribution(ReportPeriod period)
    {
        RequireAdministrator();
        ArgumentNullException.ThrowIfNull(period);

        var rentals = _rentals.GetAll()
            .Where(r => OverlapsPeriod(r, period))
            .ToLookup(r => r.Status);

        return Enum.GetValues<RentalStatus>()
            .Select(status => new RentalStatusReport(
                status,
                rentals[status].Count()))
            .ToList()
            .AsReadOnly();
    }

    public DashboardReport GetDashboard(
        ReportPeriod period)
    {
        RequireAdministrator();
        ArgumentNullException.ThrowIfNull(period);

        var cars = _cars.GetAll();
        var rentals = _rentals.GetAll();

        var usage = _usage.Build(period);

        var revenue = _revenue.ByCategory(
            rentals, period);

        return new DashboardReport(
            period,
            cars.Count,
            cars.Count(c => c.Status == CarStatus.Available),
            cars.Count(c => c.Status == CarStatus.Rented),
            cars.Count(c => c.Status == CarStatus.InService),
            rentals.Count(r => OverlapsPeriod(r, period)),
            revenue.Sum(r => r.CompletedRentals),
            revenue.Sum(r => r.CancelledRentals),
            revenue.Sum(r => r.TotalRevenue),
            usage.Count == 0
                ? 0m
                : decimal.Round(
                    usage.Average(r =>
                        r.UtilizationPercentage), 2),
            revenue.Sum(r => r.ExtraMileageRevenue),
            revenue.Sum(r => r.LateReturnRevenue),
            revenue.Sum(r => r.DamageCharges),
            revenue.Sum(r => r.CancellationRevenue));
    }

    private void RequireAdministrator()
    {
        if (!_session.IsAuthenticated
            || _session.Role != UserRole.Administrator
            || !_session.UserId.HasValue
            || _session.UserId.Value == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Administrator access is required.");
        }
    }
}
