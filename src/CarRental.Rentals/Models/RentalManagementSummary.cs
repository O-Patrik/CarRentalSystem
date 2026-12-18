using CarRental.Shared.Enums;

namespace CarRental.Rentals.Models;

public sealed record RentalManagementSummary(
    Guid Id,
    Guid ClientId,
    Guid CarId,
    string PlateNumber,
    string Category,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    RentalStatus Status,
    decimal ReservedPrice,
    decimal? FinalCost,
    DateTimeOffset? PickedUpAt,
    DateTimeOffset? ReturnedAt,
    DateTimeOffset? ClosedAt,
    int? PickupMileage,
    int? ReturnMileage,
    int? CurrentVehicleMileage,
    decimal ExtraMileageCost,
    decimal LateReturnCost,
    decimal DamageCost,
    bool HasDamage);
