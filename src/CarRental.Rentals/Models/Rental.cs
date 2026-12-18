using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;

namespace CarRental.Rentals.Models;

public sealed class Rental
{
    public Guid Id { get; }

    public Guid ClientId { get; }

    public Guid CarId { get; }

    public string PlateNumber { get; }

    public string CategoryName { get; }

    public RentalPeriod Period { get; }

    public decimal DailyRate { get; }

    public decimal ReservedPrice { get; }

    public DateTimeOffset CreatedAt { get; }

    public RentalStatus Status { get; private set; }

    public decimal? FinalCost { get; private set; }

    public DateTimeOffset? CancelledAt { get; private set; }

    public Rental(
        Guid id,
        Guid clientId,
        Guid carId,
        string plateNumber,
        string categoryName,
        RentalPeriod period,
        decimal dailyRate,
        decimal reservedPrice,
        DateTimeOffset createdAt)
    {
        if (id == Guid.Empty ||
            clientId == Guid.Empty ||
            carId == Guid.Empty)
        {
            throw new ArgumentException(
                "Invalid rental identifiers.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(
            plateNumber);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            categoryName);

        ArgumentNullException.ThrowIfNull(period);

        if (dailyRate <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(dailyRate));

        if (reservedPrice <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(reservedPrice));

        Id = id;
        ClientId = clientId;
        CarId = carId;
        PlateNumber = plateNumber.Trim();
        CategoryName = categoryName.Trim();
        Period = period;
        DailyRate = dailyRate;
        ReservedPrice = reservedPrice;
        CreatedAt = createdAt;
        Status = RentalStatus.Reserved;
    }

    public bool IsActive =>
        Status == RentalStatus.Reserved ||
        Status == RentalStatus.InProgress;

    public decimal Cancel(
        DateTimeOffset cancelledAt,
        int freeCancellationHours)
    {
        if (Status != RentalStatus.Reserved)
        {
            throw new InvalidOperationException(
                "Only reserved rentals can be cancelled.");
        }

        if (freeCancellationHours < 0)
            throw new ArgumentOutOfRangeException(
                nameof(freeCancellationHours));

        if (cancelledAt < CreatedAt)
        {
            throw new ArgumentException(
                "Invalid cancellation date.");
        }

        var remainingTime =
            Period.StartDate - cancelledAt;

        decimal fee =
            remainingTime >=
            TimeSpan.FromHours(freeCancellationHours)
                ? 0m
                : DailyRate;

        FinalCost = fee;
        CancelledAt = cancelledAt;
        Status = RentalStatus.Cancelled;

        return fee;
    }

    internal void RestoreCancellation(
        DateTimeOffset cancelledAt,
        decimal finalCost)
    {
        if (Status != RentalStatus.Reserved)
            throw new InvalidOperationException(
                "Invalid rental state.");

        if (cancelledAt < CreatedAt)
            throw new ArgumentException(
                "Invalid cancellation date.");

        if (finalCost != 0m && finalCost != DailyRate)
            throw new ArgumentException(
                "Invalid cancellation fee.");

        CancelledAt = cancelledAt;
        FinalCost = finalCost;
        Status = RentalStatus.Cancelled;
    }

}
