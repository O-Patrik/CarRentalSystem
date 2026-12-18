using CarRental.Rentals.Models;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;

namespace CarRental.Rentals.Repositories;

internal sealed record RentalStorageRecord(
    Guid Id,
    Guid ClientId,
    Guid CarId,
    string PlateNumber,
    string CategoryName,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    decimal DailyRate,
    decimal ReservedPrice,
    DateTimeOffset CreatedAt,
    RentalStatus Status,
    decimal? FinalCost,
    DateTimeOffset? CancelledAt)
{
    public static RentalStorageRecord FromRental(Rental rental)
    {
        return new RentalStorageRecord(
            rental.Id,
            rental.ClientId,
            rental.CarId,
            rental.PlateNumber,
            rental.CategoryName,
            rental.Period.StartDate,
            rental.Period.EndDate,
            rental.DailyRate,
            rental.ReservedPrice,
            rental.CreatedAt,
            rental.Status,
            rental.FinalCost,
            rental.CancelledAt);
    }

    public Rental ToRental()
    {
        var rental = new Rental(
            Id,
            ClientId,
            CarId,
            PlateNumber,
            CategoryName,
            new RentalPeriod(StartDate, EndDate),
            DailyRate,
            ReservedPrice,
            CreatedAt);

        switch (Status)
        {
            case RentalStatus.Reserved:

                if (FinalCost.HasValue || CancelledAt.HasValue)
                    throw new InvalidOperationException(
                        "Invalid reserved rental data.");

                break;

            case RentalStatus.Cancelled:

                if (!CancelledAt.HasValue || !FinalCost.HasValue)
                    throw new InvalidOperationException(
                        "Invalid cancellation data.");

                rental.RestoreCancellation(
                    CancelledAt.Value,
                    FinalCost.Value);

                break;

            default:

                throw new InvalidOperationException(
                    "Unsupported rental status.");
        }

        return rental;
    }
}
