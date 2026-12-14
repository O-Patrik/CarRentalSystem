using CarRental.Shared.Enums;

namespace CarRental.Shared.Contracts;

public sealed record RentalHistoryEntry(
    Guid RentalId,
    string PlateNumber,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    RentalStatus Status,
    decimal? FinalCost
);
