using CarRental.Rentals.Models;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalAggregateTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private static Rental CreateRental()
    {
        return new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "TM88BMW",
            "Premium",
            new RentalPeriod(
                Now.AddDays(5),
                Now.AddDays(8)),
            400m,
            1350m,
            Now);
    }

    [Fact]
    public void NewRental_IsReserved()
    {
        var rental = CreateRental();

        Assert.Equal(
            RentalStatus.Reserved,
            rental.Status);

        Assert.True(rental.IsActive);
        Assert.Null(rental.FinalCost);
    }

    [Fact]
    public void NewRental_PreservesPrice()
    {
        var rental = CreateRental();

        Assert.Equal(400m, rental.DailyRate);
        Assert.Equal(1350m, rental.ReservedPrice);
    }

    [Theory]
    [InlineData(72)]
    [InlineData(48)]
    public void EarlyCancellation_IsFree(int hours)
    {
        var rental = CreateRental();

        var fee = rental.Cancel(
            rental.Period.StartDate.AddHours(-hours),
            48);

        Assert.Equal(0m, fee);
        Assert.Equal(0m, rental.FinalCost);
    }

    [Theory]
    [InlineData(47)]
    [InlineData(24)]
    [InlineData(1)]
    public void LateCancellation_ChargesDailyRate(
        int hours)
    {
        var rental = CreateRental();

        var fee = rental.Cancel(
            rental.Period.StartDate.AddHours(-hours),
            48);

        Assert.Equal(400m, fee);
        Assert.Equal(400m, rental.FinalCost);
    }

    [Fact]
    public void Cancellation_ChangesStatus()
    {
        var rental = CreateRental();

        rental.Cancel(Now.AddDays(1), 48);

        Assert.Equal(
            RentalStatus.Cancelled,
            rental.Status);

        Assert.False(rental.IsActive);
    }

    [Fact]
    public void CancelledRental_CannotCancelAgain()
    {
        var rental = CreateRental();

        rental.Cancel(Now.AddDays(1), 48);

        Assert.Throws<InvalidOperationException>(
            () => rental.Cancel(
                Now.AddDays(2), 48));
    }

    [Fact]
    public void Cancellation_StoresDate()
    {
        var rental = CreateRental();
        var date = Now.AddDays(1);

        rental.Cancel(date, 48);

        Assert.Equal(date, rental.CancelledAt);
    }

    [Fact]
    public void Cancellation_BeforeCreation_IsRejected()
    {
        var rental = CreateRental();

        Assert.Throws<ArgumentException>(
            () => rental.Cancel(
                Now.AddDays(-1), 48));

        Assert.Equal(
            RentalStatus.Reserved,
            rental.Status);
    }

    [Fact]
    public void InvalidCancellationRule_IsRejected()
    {
        var rental = CreateRental();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => rental.Cancel(
                Now.AddDays(1), -1));
    }

    [Fact]
    public void EmptyIdentifier_IsRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new Rental(
                Guid.Empty,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "TM88BMW",
                "Premium",
                new RentalPeriod(
                    Now.AddDays(1),
                    Now.AddDays(3)),
                400m,
                900m,
                Now));
    }

    [Fact]
    public void InvalidPrice_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Rental(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid(),
                "TM88BMW",
                "Premium",
                new RentalPeriod(
                    Now.AddDays(1),
                    Now.AddDays(3)),
                400m,
                -100m,
                Now));
    }
}
