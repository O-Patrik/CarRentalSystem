using CarRental.Bookings.Services;
using CarRental.Shared.ValueObjects;
using Xunit;

namespace CarRental.Core.Tests;

public class BookingScheduleTests
{
    private static readonly DateTimeOffset Now =
        new(2030, 1, 1, 10, 0, 0, TimeSpan.Zero);

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private readonly BookingSchedule _schedule =
        new(new FixedClock());

    private readonly Guid _carId = Guid.NewGuid();

    private static RentalPeriod Period(int start, int end)
    {
        return new RentalPeriod(
            Now.AddDays(start), Now.AddDays(end));
    }

    [Fact]
    public void Register_OverlappingBooking_Throws()
    {
        _schedule.Register(
            Guid.NewGuid(), _carId, Period(1, 5));

        Assert.Throws<InvalidOperationException>(() =>
            _schedule.Register(
                Guid.NewGuid(), _carId, Period(3, 7)));
    }

    [Fact]
    public void Register_AdjacentBookings_IsAllowed()
    {
        _schedule.Register(
            Guid.NewGuid(), _carId, Period(1, 5));

        _schedule.Register(
            Guid.NewGuid(), _carId, Period(5, 7));

        Assert.True(
            _schedule.HasActiveOrFutureBookings(_carId));
    }

    [Fact]
    public void DifferentCar_DoesNotOverlap()
    {
        _schedule.Register(
            Guid.NewGuid(), _carId, Period(1, 5));

        Assert.False(_schedule.HasOverlap(
            Guid.NewGuid(), Period(1, 5)));
    }

    [Fact]
    public void Remove_ReleasesInterval()
    {
        var bookingId = Guid.NewGuid();

        _schedule.Register(
            bookingId, _carId, Period(1, 5));

        Assert.True(_schedule.Remove(bookingId));

        Assert.False(_schedule.HasOverlap(
            _carId, Period(1, 5)));
    }

    [Fact]
    public void ExpiredBooking_DoesNotBlockDeletion()
    {
        _schedule.Register(
            Guid.NewGuid(), _carId, Period(-5, -1));

        Assert.False(
            _schedule.HasActiveOrFutureBookings(_carId));
    }
}
