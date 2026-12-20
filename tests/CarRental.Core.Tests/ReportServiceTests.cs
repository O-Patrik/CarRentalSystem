using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Repositories;
using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Reports.Interfaces;
using CarRental.Reports.Models;
using CarRental.Reports.Services;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class ReportServiceTests
{
    private static readonly DateTimeOffset Start =
        new(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly ReportPeriod _period =
        new(Start, Start.AddDays(30));

    private readonly CarRepository _cars = new();
    private readonly RentalRepository _rentals = new();

    private sealed class TestSession : ICurrentUser
    {
        public Guid? UserId { get; init; }
        public UserRole? Role { get; init; }
        public bool IsAuthenticated { get; init; }
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() =>
            Start.AddDays(40);
    }

    private IReportService CreateService(
        UserRole? role = UserRole.Administrator,
        bool authenticated = true,
        Guid? userId = null)
    {
        var session = new TestSession
        {
            UserId = userId ?? Guid.NewGuid(),
            Role = role,
            IsAuthenticated = authenticated
        };

        return BuildService(session);
    }

    private IReportService BuildService(ICurrentUser session)
    {
        return new ReportService(
            _cars,
            _rentals,
            session,
            new FleetUsageReportBuilder(
                _cars,
                _rentals,
                new VehicleUsageCalculator(),
                new FixedClock()),
            new RevenueReportCalculator());
    }

    private Car AddCar()
    {
        var car = new Car(
            Guid.NewGuid(),
            new LicensePlate("TM01ABC"),
            "Dacia",
            "Logan",
            2024,
            new EconomicCategory(150m, 7, 0.10m),
            new Mileage(10000));

        _cars.Add(car);

        return car;
    }

    private Rental CreateRental(Car car)
    {
        return new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            car.Id,
            car.PlateNumber.Value,
            car.Category.Name,
            new RentalPeriod(Start, Start.AddDays(2)),
            150m,
            300m,
            Start.AddDays(-10));
    }

    private Rental AddClosedRental(Car car)
    {
        var rental = CreateRental(car);

        rental.PickUp(Start, 10000);

        rental.Return(
            Start.AddDays(2),
            10600,
            false, 0m,
            300, 0.50m, 1.5m);

        rental.Close(Start.AddDays(2));

        _rentals.Add(rental);

        return rental;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Client_CannotAccessReports(int operation)
    {
        var service = CreateService(UserRole.Client);

        Assert.Throws<UnauthorizedAccessException>(() =>
        {
            switch (operation)
            {
                case 1:
                    service.GetDashboard(_period);
                    break;
                case 2:
                    service.GetVehicleUsage(_period);
                    break;
                case 3:
                    service.GetCategoryRevenue(_period);
                    break;
                case 4:
                    service.GetVehicleRevenue(_period);
                    break;
                case 5:
                    service.GetRentalStatusDistribution(_period);
                    break;
            }
        });
    }

    [Fact]
    public void UnauthenticatedUser_IsRejected()
    {
        var service = CreateService(
            role: null,
            authenticated: false);

        Assert.Throws<UnauthorizedAccessException>(() =>
            service.GetDashboard(_period));
    }

    [Fact]
    public void AdministratorWithEmptyId_IsRejected()
    {
        var service = CreateService(
            userId: Guid.Empty);

        Assert.Throws<UnauthorizedAccessException>(() =>
            service.GetDashboard(_period));
    }

    [Fact]
    public void AdministratorWithMissingId_IsRejected()
    {
        var service = BuildService(new TestSession
        {
            UserId = null,
            Role = UserRole.Administrator,
            IsAuthenticated = true
        });

        Assert.Throws<UnauthorizedAccessException>(() =>
            service.GetDashboard(_period));
    }

    [Fact]
    public void EmptyDashboard_ReturnsZeroValues()
    {
        var service = CreateService();

        var result = service.GetDashboard(_period);

        Assert.Equal(0, result.TotalVehicles);
        Assert.Equal(0, result.TotalRentals);
        Assert.Equal(0m, result.TotalRevenue);
        Assert.Equal(0m, result.AverageUtilizationPercentage);
    }

    [Fact]
    public void StatusDistribution_IncludesAllStatuses()
    {
        var car = AddCar();

        _rentals.Add(CreateRental(car));
        AddClosedRental(car);

        var service = CreateService();

        var result =
            service.GetRentalStatusDistribution(_period);

        Assert.Equal(
            Enum.GetValues<RentalStatus>().Length,
            result.Count);

        Assert.Equal(2, result.Sum(r => r.Count));

        Assert.Equal(1, result.Single(r =>
            r.Status == RentalStatus.Reserved).Count);

        Assert.Equal(1, result.Single(r =>
            r.Status == RentalStatus.Closed).Count);
    }

    [Fact]
    public void Dashboard_AggregatesRevenue()
    {
        var car = AddCar();

        AddClosedRental(car);

        var service = CreateService();

        var result = service.GetDashboard(_period);

        Assert.Equal(1, result.TotalVehicles);
        Assert.Equal(1, result.CompletedRentals);
        Assert.Equal(300m, result.TotalRevenue);
        Assert.Equal(0m, result.CancellationRevenue);
    }

    [Fact]
    public void VehicleUsage_UsesRepositoryData()
    {
        var car = AddCar();

        AddClosedRental(car);

        var service = CreateService();

        var result = Assert.Single(
            service.GetVehicleUsage(_period));

        Assert.Equal(car.Id, result.CarId);
        Assert.Equal(2m, result.RentedDays);
        Assert.Equal(6.67m, result.UtilizationPercentage);
    }
}
