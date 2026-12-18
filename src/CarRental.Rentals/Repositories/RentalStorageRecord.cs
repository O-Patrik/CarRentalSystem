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
    DateTimeOffset? CancelledAt,
    DateTimeOffset? PickedUpAt = null,
    int? PickupMileage = null,
    DateTimeOffset? ReturnedAt = null,
    int? ReturnMileage = null,
    DateTimeOffset? ClosedAt = null,
    bool HasDamage = false,
    decimal ExtraMileageCost = 0m,
    decimal LateReturnCost = 0m,
    decimal DamageCost = 0m)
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
            rental.CancelledAt,
            rental.PickedUpAt,
            rental.PickupMileage,
            rental.ReturnedAt,
            rental.ReturnMileage,
            rental.ClosedAt,
            rental.HasDamage,
            rental.ExtraMileageCost,
            rental.LateReturnCost,
            rental.DamageCost);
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

        if (Status == RentalStatus.Reserved ||
            Status == RentalStatus.Cancelled)
        {
            if (PickedUpAt.HasValue ||
                PickupMileage.HasValue ||
                ReturnedAt.HasValue ||
                ReturnMileage.HasValue ||
                ClosedAt.HasValue ||
                HasDamage ||
                ExtraMileageCost != 0 ||
                LateReturnCost != 0 ||
                DamageCost != 0)
                throw new InvalidOperationException(
                    "Unexpected lifecycle information.");
        }

        switch (Status)
        {
            case RentalStatus.Reserved:
                if (FinalCost.HasValue ||
                    CancelledAt.HasValue)
                    throw new InvalidOperationException(
                        "Invalid reserved rental data.");

                break;

            case RentalStatus.Cancelled:
                if (!CancelledAt.HasValue ||
                    !FinalCost.HasValue)
                    throw new InvalidOperationException(
                        "Missing cancellation information.");

                rental.RestoreCancellation(
                    CancelledAt.Value,
                    FinalCost.Value);

                break;

            case RentalStatus.InProgress:
            case RentalStatus.Returned:
            case RentalStatus.Closed:

                if (CancelledAt.HasValue ||
                    !PickedUpAt.HasValue ||
                    !PickupMileage.HasValue)
                    throw new InvalidOperationException(
                        "Invalid rental lifecycle data.");

                rental.RestoreLifecycle(
                    Status,
                    PickedUpAt.Value,
                    PickupMileage.Value,
                    ReturnedAt,
                    ReturnMileage,
                    ClosedAt,
                    HasDamage,
                    ExtraMileageCost,
                    LateReturnCost,
                    DamageCost,
                    FinalCost);

                break;

            default:
                throw new InvalidOperationException(
                    "Unsupported rental status.");
        }

        return rental;
    }
}
