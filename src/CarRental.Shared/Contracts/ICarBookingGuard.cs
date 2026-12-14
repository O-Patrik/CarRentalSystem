namespace CarRental.Shared.Contracts;

public interface ICarBookingGuard
{
    bool HasActiveOrFutureBookings(Guid carId);
}
