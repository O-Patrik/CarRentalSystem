namespace CarRental.Bookings.Models;

public sealed record CancellationResult(
    Guid RentalId,
    decimal CancellationFee);
