using CarRental.Rentals.Interfaces;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;

namespace CarRental.Bookings.Services;

public sealed class RentalAvailabilityService :
    ICarBookingGuard,
    ICarAvailabilityReader
{
    private readonly IRentalRepository _rentals;
    private readonly TimeProvider _clock;

    public RentalAvailabilityService(
        IRentalRepository rentals,
        TimeProvider clock)
    {
        _rentals = rentals;
        _clock = clock;
    }

    public bool HasOverlap(
        Guid carId,
        RentalPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);

        return _rentals
            .FindByCarId(carId)
            .Any(rental =>
                rental.IsActive &&
                rental.Period.Overlaps(period));
    }

    public bool HasActiveOrFutureBookings(Guid carId)
    {
        var now = _clock.GetUtcNow();

        return _rentals
            .FindByCarId(carId)
            .Any(rental =>
                rental.Status == RentalStatus.InProgress ||
                (rental.Status == RentalStatus.Reserved &&
                 rental.Period.EndDate > now));
    }
}
