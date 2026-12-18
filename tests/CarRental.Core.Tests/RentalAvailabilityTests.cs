using CarRental.Bookings.Services;
using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalAvailabilityTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private readonly RentalRepository _repository = new();

    private readonly Guid _carId = Guid.NewGuid();

    private readonly RentalAvailabilityService _service;

    public RentalAvailabilityTests()
    {
        _service = new RentalAvailabilityService(
            _repository,
            new TestClock());
    }

    private static RentalPeriod Period(
        int start,
        int end)
    {
        return new RentalPeriod(
            Now.AddDays(start),
            Now.AddDays(end));
    }

    private Rental AddRental(
        int start = 5,
        int end = 8,
        Guid? carId = null)
    {
        var rental = new Rental(
            Guid.NewGuid(),
            Guid.NewGuid(),
            carId ?? _carId,
            "TM88BMW",
            "Premium",
            Period(start, end),
            400m,
            450m * (end - start),
            Now);

        _repository.Add(rental);

        return rental;
    }

    [Fact]
    public void EmptyRepository_HasNoOverlap()
    {
        Assert.False(
            _service.HasOverlap(_carId, Period(5, 8)));
    }

    [Fact]
    public void ExistingRental_BlocksSamePeriod()
    {
        AddRental();

        Assert.True(
            _service.HasOverlap(_carId, Period(5, 8)));
    }

    [Fact]
    public void ExistingRental_BlocksPartialOverlap()
    {
        AddRental();

        Assert.True(
            _service.HasOverlap(_carId, Period(7, 10)));
    }

    [Fact]
    public void ExistingRental_BlocksContainedPeriod()
    {
        AddRental();

        Assert.True(
            _service.HasOverlap(_carId, Period(6, 7)));
    }

    [Fact]
    public void ExistingRental_AllowsAdjacentPeriod()
    {
        AddRental();

        Assert.False(
            _service.HasOverlap(_carId, Period(8, 10)));
    }

    [Fact]
    public void ExistingRental_AllowsEarlierPeriod()
    {
        AddRental();

        Assert.False(
            _service.HasOverlap(_carId, Period(1, 5)));
    }

    [Fact]
    public void ExistingRental_DoesNotBlockOtherCars()
    {
        AddRental();

        Assert.False(
            _service.HasOverlap(
                Guid.NewGuid(), Period(5, 8)));
    }

    [Fact]
    public void CancelledRental_ReleasesPeriod()
    {
        var rental = AddRental();

        rental.Cancel(Now.AddDays(1), 48);

        _repository.Update(rental);

        Assert.False(
            _service.HasOverlap(_carId, Period(5, 8)));
    }

    [Fact]
    public void FutureRental_BlocksFleetOperations()
    {
        AddRental();

        Assert.True(
            _service.HasActiveOrFutureBookings(_carId));
    }

    [Fact]
    public void CurrentReservation_BlocksFleetOperations()
    {
        AddRental(-1, 2);

        Assert.True(
            _service.HasActiveOrFutureBookings(_carId));
    }

    [Fact]
    public void ExpiredReservation_DoesNotBlockFleetOperations()
    {
        AddRental(-5, -2);

        Assert.False(
            _service.HasActiveOrFutureBookings(_carId));
    }

    [Fact]
    public void CancelledRental_DoesNotBlockFleetOperations()
    {
        var rental = AddRental();

        rental.Cancel(Now.AddDays(1), 48);

        _repository.Update(rental);

        Assert.False(
            _service.HasActiveOrFutureBookings(_carId));
    }

    [Fact]
    public void OtherCarRental_DoesNotBlockFleetOperations()
    {
        AddRental(carId: Guid.NewGuid());

        Assert.False(
            _service.HasActiveOrFutureBookings(_carId));
    }

    private sealed class TestClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
            => Now;
    }
}
