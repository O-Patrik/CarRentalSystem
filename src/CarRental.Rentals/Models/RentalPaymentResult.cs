namespace CarRental.Rentals.Models;

public sealed record RentalPaymentResult(
    Guid RentalId,
    decimal PaidAmount,
    DateTimeOffset PaidAt);
