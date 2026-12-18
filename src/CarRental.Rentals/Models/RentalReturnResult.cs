namespace CarRental.Rentals.Models;

public sealed record RentalReturnResult(
    Guid RentalId,
    decimal ReservedPrice,
    int TravelledKilometers,
    long IncludedKilometers,
    long ExtraKilometers,
    int LateDays,
    decimal ExtraMileageCost,
    decimal LateReturnCost,
    decimal DamageCost,
    decimal FinalCost,
    bool HasDamage);
