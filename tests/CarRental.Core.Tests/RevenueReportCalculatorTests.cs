using CarRental.Rentals.Models;
using CarRental.Reports.Models;
using CarRental.Reports.Services;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RevenueReportCalculatorTests
{
    private static readonly DateTimeOffset Start =
        new(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly RevenueReportCalculator _calculator = new();

    private readonly ReportPeriod _period =
        new(Start, Start.AddDays(30));

    private static Rental CreateRental(
        string category = "Economic",
        Guid? carId = null)
    {
        return new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            carId ?? Guid.NewGuid(),
            "TM01ABC",
            category,
            new RentalPeriod(Start, Start.AddDays(2)),
            150m,
            300m,
            Start.AddDays(-10));
    }

    private static Rental CompletedRental(
        string category = "Economic",
        Guid? carId = null)
    {
        var rental = CreateRental(category, carId);

        rental.PickUp(Start, 10000);

        rental.Return(
            Start.AddDays(3),
            10700,
            true, 200m,
            300, 0.50m, 1.5m);

        rental.Close(Start.AddDays(3));

        return rental;
    }

    [Fact]
    public void ByCategory_EmptyInput_ReturnsEmpty()
    {
        Assert.Empty(_calculator.ByCategory(
            Array.Empty<Rental>(), _period));
    }

    [Fact]
    public void ByCategory_ReservedRental_IsExcluded()
    {
        Assert.Empty(_calculator.ByCategory(
            new[] { CreateRental() }, _period));
    }

    [Fact]
    public void ByCategory_ReturnedUnpaidRental_IsExcluded()
    {
        var rental = CreateRental();

        rental.PickUp(Start, 10000);

        rental.Return(
            Start.AddDays(2),
            10000, false, 0m,
            300, 0.50m, 1.5m);

        Assert.Empty(_calculator.ByCategory(
            new[] { rental }, _period));
    }

    [Fact]
    public void ByCategory_ClosedRental_CalculatesBreakdown()
    {
        var result = Assert.Single(
            _calculator.ByCategory(
                new[] { CompletedRental() }, _period));

        Assert.Equal(300m, result.BaseRevenue);
        Assert.Equal(50m, result.ExtraMileageRevenue);
        Assert.Equal(225m, result.LateReturnRevenue);
        Assert.Equal(200m, result.DamageCharges);
        Assert.Equal(775m, result.TotalRevenue);
        Assert.Equal(1, result.CompletedRentals);
    }

    [Fact]
    public void ByCategory_GroupsMultipleRentals()
    {
        var result = Assert.Single(
            _calculator.ByCategory(
                new[]
                {
                    CompletedRental(),
                    CompletedRental()
                }, _period));

        Assert.Equal(1550m, result.TotalRevenue);
        Assert.Equal(2, result.CompletedRentals);
    }

    [Fact]
    public void ByCategory_SeparatesCategories()
    {
        var result = _calculator.ByCategory(
            new[]
            {
                CompletedRental("Economic"),
                CompletedRental("SUV"),
                CompletedRental("Premium")
            }, _period);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void ByCategory_CancellationFee_IsIncluded()
    {
        var rental = CreateRental();

        rental.Cancel(Start.AddHours(-12), 48);

        var period = new ReportPeriod(
            Start.AddDays(-1), Start.AddDays(30));

        var result = Assert.Single(
            _calculator.ByCategory(
                new[] { rental }, period));

        Assert.Equal(150m, result.CancellationRevenue);
        Assert.Equal(1, result.CancelledRentals);
        Assert.Equal(0m, result.BaseRevenue);
    }

    [Fact]
    public void ByCategory_OutsidePeriod_IsExcluded()
    {
        var period = new ReportPeriod(
            Start.AddDays(10), Start.AddDays(20));

        Assert.Empty(_calculator.ByCategory(
            new[] { CompletedRental() }, period));
    }

    [Fact]
    public void ByVehicle_GroupsByVehicleId()
    {
        var carId = Guid.NewGuid();

        var result = Assert.Single(
            _calculator.ByVehicle(
                new[]
                {
                    CompletedRental("Economic", carId),
                    CompletedRental("Economic", carId)
                }, _period));

        Assert.Equal(carId, result.CarId);
        Assert.Equal(1550m, result.TotalRevenue);
        Assert.Equal(2, result.CompletedRentals);
    }

    [Fact]
    public void ByVehicle_SortsByRevenueDescending()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        var result = _calculator.ByVehicle(
            new[]
            {
                CompletedRental("Economic", first),
                CompletedRental("Economic", second),
                CompletedRental("Economic", second)
            }, _period);

        Assert.Equal(2, result.Count);
        Assert.Equal(second, result[0].CarId);
        Assert.Equal(1550m, result[0].TotalRevenue);
        Assert.Equal(775m, result[1].TotalRevenue);
    }
}
