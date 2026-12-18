using CarRental.Rentals.Models;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalLifecycleTests
{
    private static readonly DateTimeOffset Start =
        new(2027, 1, 10, 10, 0, 0, TimeSpan.Zero);

    private static Rental CreateRental()
    {
        return new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "TM88BMW",
            "Premium",
            new RentalPeriod(Start, Start.AddDays(3)),
            400m,
            1350m,
            Start.AddDays(-5));
    }

    private static Rental CreateActiveRental()
    {
        var rental = CreateRental();
        rental.PickUp(Start, 10000);
        return rental;
    }

    private static decimal ReturnNormally(Rental rental)
    {
        return rental.Return(
            Start.AddDays(3),
            10900,
            false,
            0m,
            300,
            0.50m,
            1.5m);
    }

    [Fact]
    public void Pickup_ChangesStatus()
    {
        var rental = CreateRental();

        rental.PickUp(Start, 10000);

        Assert.Equal(RentalStatus.InProgress, rental.Status);
        Assert.Equal(10000, rental.PickupMileage);
        Assert.Equal(Start, rental.PickedUpAt);
    }

    [Fact]
    public void Pickup_BeforeStartDate_Throws()
    {
        var rental = CreateRental();

        Assert.Throws<InvalidOperationException>(
            () => rental.PickUp(Start.AddDays(-1), 10000));
    }

    [Fact]
    public void Pickup_AfterStartDate_Throws()
    {
        var rental = CreateRental();

        Assert.Throws<InvalidOperationException>(
            () => rental.PickUp(Start.AddDays(1), 10000));
    }

    [Fact]
    public void Pickup_NegativeMileage_Throws()
    {
        var rental = CreateRental();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => rental.PickUp(Start, -1));
    }

    [Fact]
    public void Pickup_Twice_Throws()
    {
        var rental = CreateActiveRental();

        Assert.Throws<InvalidOperationException>(
            () => rental.PickUp(Start, 10000));
    }

    [Fact]
    public void Pickup_CancelledRental_Throws()
    {
        var rental = CreateRental();

        rental.Cancel(Start.AddDays(-3), 48);

        Assert.Throws<InvalidOperationException>(
            () => rental.PickUp(Start, 10000));
    }

    [Fact]
    public void Return_WithoutPickup_Throws()
    {
        var rental = CreateRental();

        Assert.Throws<InvalidOperationException>(
            () => ReturnNormally(rental));
    }

    [Fact]
    public void Return_OnTime_NoExtraCost()
    {
        var rental = CreateActiveRental();

        var total = ReturnNormally(rental);

        Assert.Equal(1350m, total);
        Assert.Equal(1350m, rental.FinalCost);
        Assert.Equal(RentalStatus.Returned, rental.Status);
        Assert.Equal(10900, rental.ReturnMileage);
    }

    [Fact]
    public void Return_ExtraMileage_AddsCost()
    {
        var rental = CreateActiveRental();

        var total = rental.Return(
            Start.AddDays(3), 11200,
            false, 0m, 300, 0.50m, 1.5m);

        Assert.Equal(150m, rental.ExtraMileageCost);
        Assert.Equal(1500m, total);
    }

    [Fact]
    public void Return_OneMinuteLate_ChargesFullDay()
    {
        var rental = CreateActiveRental();

        var total = rental.Return(
            Start.AddDays(3).AddMinutes(1), 10900,
            false, 0m, 300, 0.50m, 1.5m);

        Assert.Equal(600m, rental.LateReturnCost);
        Assert.Equal(1950m, total);
    }

    [Fact]
    public void Return_TwoStartedLateDays()
    {
        var rental = CreateActiveRental();

        rental.Return(
            Start.AddDays(4).AddMinutes(1), 10900,
            false, 0m, 300, 0.50m, 1.5m);

        Assert.Equal(1200m, rental.LateReturnCost);
    }

    [Fact]
    public void Return_WithDamage_AddsCost()
    {
        var rental = CreateActiveRental();

        var total = rental.Return(
            Start.AddDays(3), 10900,
            true, 500m, 300, 0.50m, 1.5m);

        Assert.True(rental.HasDamage);
        Assert.Equal(500m, rental.DamageCost);
        Assert.Equal(1850m, total);
    }

    [Fact]
    public void Return_CombinedPenalties()
    {
        var rental = CreateActiveRental();

        var total = rental.Return(
            Start.AddDays(4), 11200,
            true, 500m, 300, 0.50m, 1.5m);

        Assert.Equal(2600m, total);
    }

    [Fact]
    public void Return_LowerMileage_Throws()
    {
        var rental = CreateActiveRental();

        Assert.Throws<ArgumentException>(() =>
            rental.Return(
                Start.AddDays(3), 9999,
                false, 0m, 300, 0.50m, 1.5m));

        Assert.Equal(RentalStatus.InProgress, rental.Status);
    }

    [Fact]
    public void Return_BeforePickup_Throws()
    {
        var rental = CreateActiveRental();

        Assert.Throws<ArgumentException>(() =>
            rental.Return(
                Start.AddMinutes(-1), 10000,
                false, 0m, 300, 0.50m, 1.5m));
    }

    [Fact]
    public void Return_NegativeDamageCost_Throws()
    {
        var rental = CreateActiveRental();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            rental.Return(
                Start.AddDays(3), 10900,
                true, -100m, 300, 0.50m, 1.5m));
    }

    [Fact]
    public void Return_CostWithoutDamage_Throws()
    {
        var rental = CreateActiveRental();

        Assert.Throws<ArgumentException>(() =>
            rental.Return(
                Start.AddDays(3), 10900,
                false, 100m, 300, 0.50m, 1.5m));
    }

    [Fact]
    public void Return_Twice_Throws()
    {
        var rental = CreateActiveRental();

        ReturnNormally(rental);

        Assert.Throws<InvalidOperationException>(
            () => ReturnNormally(rental));
    }

    [Fact]
    public void Close_ReturnedRental_Succeeds()
    {
        var rental = CreateActiveRental();

        ReturnNormally(rental);

        rental.Close(Start.AddDays(3).AddHours(1));

        Assert.Equal(RentalStatus.Closed, rental.Status);
        Assert.Equal(1350m, rental.FinalCost);
        Assert.False(rental.IsActive);
    }

    [Fact]
    public void Close_ReservedRental_Throws()
    {
        var rental = CreateRental();

        Assert.Throws<InvalidOperationException>(
            () => rental.Close(Start));
    }

    [Fact]
    public void Close_ActiveRental_Throws()
    {
        var rental = CreateActiveRental();

        Assert.Throws<InvalidOperationException>(
            () => rental.Close(Start.AddDays(1)));
    }

    [Fact]
    public void Close_Twice_Throws()
    {
        var rental = CreateActiveRental();

        ReturnNormally(rental);

        rental.Close(Start.AddDays(3));

        Assert.Throws<InvalidOperationException>(
            () => rental.Close(Start.AddDays(3)));
    }

    [Fact]
    public void Close_BeforeReturn_Throws()
    {
        var rental = CreateActiveRental();

        ReturnNormally(rental);

        Assert.Throws<ArgumentException>(
            () => rental.Close(Start.AddDays(2)));
    }

    [Fact]
    public void Cancel_AfterPickup_Throws()
    {
        var rental = CreateActiveRental();

        Assert.Throws<InvalidOperationException>(
            () => rental.Cancel(Start, 48));
    }
}
