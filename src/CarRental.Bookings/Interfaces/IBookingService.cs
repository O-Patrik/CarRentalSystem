using CarRental.Bookings.Models;
using CarRental.Shared.ValueObjects;

namespace CarRental.Bookings.Interfaces;

public interface IBookingService
{
    BookingSummary Reserve(
        Guid carId,
        RentalPeriod period);

    CancellationResult Cancel(Guid rentalId);

    IReadOnlyList<BookingSummary> GetMyReservations();
}
