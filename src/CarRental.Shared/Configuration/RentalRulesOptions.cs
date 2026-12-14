namespace CarRental.Shared.Configuration;

public sealed class RentalRulesOptions
{
    public int MinRentalDays { get; init; } = 1;

    public int MaxRentalDays { get; init; } = 30;

    public int IncludedKmPerDay { get; init; } = 300;

    public decimal ExtraKmPrice { get; init; } = 0.50m;

    public decimal LatePenaltyMultiplier { get; init; } = 1.5m;

    public int FreeCancellationHours { get; init; } = 48;

    public int MaxActiveReservations { get; init; } = 2;

    public bool AllowPastReservations { get; init; } = false;
}
