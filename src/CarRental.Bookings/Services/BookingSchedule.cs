using CarRental.Shared.Contracts;
using CarRental.Shared.ValueObjects;

namespace CarRental.Bookings.Services;

public sealed class BookingSchedule :
    ICarBookingGuard,
    ICarAvailabilityReader
{
    private sealed record BookingSlot(
        Guid CarId,
        RentalPeriod Period);

    private readonly Dictionary<Guid, BookingSlot> _slots
        = new();

    private readonly TimeProvider _clock;

    public BookingSchedule(TimeProvider clock)
    {
        _clock = clock;
    }

    public bool HasOverlap(
        Guid carId,
        RentalPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);

        return _slots.Values.Any(slot =>
            slot.CarId == carId &&
            slot.Period.Overlaps(period));
    }

    public bool HasActiveOrFutureBookings(Guid carId)
    {
        var now = _clock.GetUtcNow();

        return _slots.Values.Any(slot =>
            slot.CarId == carId &&
            slot.Period.EndDate > now);
    }

    public void Register(
        Guid bookingId,
        Guid carId,
        RentalPeriod period)
    {
        if (bookingId == Guid.Empty ||
            carId == Guid.Empty)
        {
            throw new ArgumentException("Invalid identifier.");
        }

        ArgumentNullException.ThrowIfNull(period);

        if (_slots.ContainsKey(bookingId))
        {
            throw new InvalidOperationException(
                "Booking already registered.");
        }

        if (HasOverlap(carId, period))
        {
            throw new InvalidOperationException(
                "Booking overlaps an existing reservation.");
        }

        _slots.Add(
            bookingId,
            new BookingSlot(carId, period));
    }

    public bool Remove(Guid bookingId)
    {
        return _slots.Remove(bookingId);
    }
}
