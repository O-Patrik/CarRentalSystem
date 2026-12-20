using CarRental.Fleet.Interfaces;
using CarRental.Rentals.Interfaces;
using CarRental.Reports.Models;

namespace CarRental.Reports.Services;

public sealed class FleetUsageReportBuilder
{
    private readonly ICarRepository _cars;
    private readonly IRentalRepository _rentals;
    private readonly VehicleUsageCalculator _calculator;
    private readonly TimeProvider _clock;

    public FleetUsageReportBuilder(
        ICarRepository cars,
        IRentalRepository rentals,
        VehicleUsageCalculator calculator,
        TimeProvider clock)
    {
        _cars = cars;
        _rentals = rentals;
        _calculator = calculator;
        _clock = clock;
    }

    public IReadOnlyList<VehicleUsageReport> Build(
        ReportPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);

        var now = _clock.GetUtcNow();

        var rentalsByCar = _rentals.GetAll()
            .ToLookup(rental => rental.CarId);

        return _cars.GetAll()
            .Select(car => _calculator.Calculate(
                car,
                rentalsByCar[car.Id],
                period,
                now))
            .OrderByDescending(
                report => report.UtilizationPercentage)
            .ThenBy(report => report.PlateNumber)
            .ToList()
            .AsReadOnly();
    }
}
