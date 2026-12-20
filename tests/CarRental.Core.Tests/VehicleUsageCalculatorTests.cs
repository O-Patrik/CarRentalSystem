using CarRental.Fleet.Models;
using CarRental.Fleet.Models.Categories;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Rentals.Models;
using CarRental.Reports.Models;
using CarRental.Reports.Services;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class VehicleUsageCalculatorTests
{
    private static readonly DateTimeOffset Start =
        new(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly VehicleUsageCalculator _calculator = new();

    private readonly ReportPeriod _period =
        new(Start, Start.AddDays(30));

    private static Car CreateCar() =>
        new(
            Guid.NewGuid(),
            new LicensePlate("TM01ABC"),
            "Dacia",
            "Logan",
            2024,
            new EconomicCategory(150m, 7, 0.10m),
            new Mileage(10000));

    private static Rental CreateRental(
        Car car, int start, int end)
    {
        return new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            car.Id,
            car.PlateNumber.Value,
            car.Category.Name,
            new RentalPeriod(
                Start.AddDays(start),
                Start.AddDays(end)),
            150m,
            (end - start) * 150m,
            Start.AddDays(start - 10));
    }

    private static Rental CompletedRental(
        Car car, int start, int end)
    {
        var rental = CreateRental(car, start, end);

        rental.PickUp(Start.AddDays(start), 10000);

        rental.Return(
            Start.AddDays(end),
            10000, false, 0m,
            300, 0.50m, 1.5m);

        rental.Close(Start.AddDays(end));

        return rental;
    }

    [Theory]
    [InlineData(0, 10, 10)]
    [InlineData(-5, 5, 5)]
    [InlineData(25, 35, 5)]
    [InlineData(-5, 35, 30)]
    [InlineData(-10, -5, 0)]
    [InlineData(30, 35, 0)]
    public void Calculate_ClipsRentalToReportPeriod(
        int start, int end, int expected)
    {
        var car = CreateCar();
        var rental = CompletedRental(car, start, end);

        var result = _calculator.Calculate(
            car, new[] { rental }, _period,
            Start.AddDays(40));

        Assert.Equal((decimal)expected, result.RentedDays);
    }

    [Fact]
    public void Calculate_EmptyRentals_ReturnsZero()
    {
        var result = _calculator.Calculate(
            CreateCar(), Array.Empty<Rental>(),
            _period, Start.AddDays(30));

        Assert.Equal(0m, result.RentedDays);
        Assert.Equal(0m, result.UtilizationPercentage);
    }

    [Fact]
    public void Calculate_ReservedRental_IsExcluded()
    {
        var car = CreateCar();
        var rental = CreateRental(car, 0, 10);

        var result = _calculator.Calculate(
            car, new[] { rental }, _period,
            Start.AddDays(30));

        Assert.Equal(0m, result.RentedDays);
    }

    [Fact]
    public void Calculate_CancelledRental_IsExcluded()
    {
        var car = CreateCar();
        var rental = CreateRental(car, 0, 10);

        rental.Cancel(Start.AddDays(-3), 48);

        var result = _calculator.Calculate(
            car, new[] { rental }, _period,
            Start.AddDays(30));

        Assert.Equal(0m, result.RentedDays);
    }

    [Fact]
    public void Calculate_OverlappingRentals_AreMerged()
    {
        var car = CreateCar();

        var rentals = new[]
        {
            CompletedRental(car, 0, 15),
            CompletedRental(car, 10, 25)
        };

        var result = _calculator.Calculate(
            car, rentals, _period,
            Start.AddDays(30));

        Assert.Equal(25m, result.RentedDays);
        Assert.Equal(83.33m, result.UtilizationPercentage);
        Assert.Equal(2, result.RentalCount);
    }

    [Fact]
    public void Calculate_InProgressRental_UsesCurrentTime()
    {
        var car = CreateCar();
        var rental = CreateRental(car, 0, 20);

        rental.PickUp(Start, 10000);

        var result = _calculator.Calculate(
            car, new[] { rental }, _period,
            Start.AddDays(5));

        Assert.Equal(5m, result.RentedDays);
    }

    [Fact]
    public void Calculate_OtherVehicle_IsExcluded()
    {
        var car = CreateCar();
        var other = CreateCar();

        var rental = CompletedRental(other, 0, 10);

        var result = _calculator.Calculate(
            car, new[] { rental }, _period,
            Start.AddDays(30));

        Assert.Equal(0m, result.RentedDays);
    }
}
