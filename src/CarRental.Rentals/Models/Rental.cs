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


    public DateTimeOffset? PickedUpAt { get; private set; }

    public DateTimeOffset? ReturnedAt { get; private set; }

    public DateTimeOffset? ClosedAt { get; private set; }

    public int? PickupMileage { get; private set; }

    public int? ReturnMileage { get; private set; }

    public decimal ExtraMileageCost { get; private set; }

    public decimal LateReturnCost { get; private set; }

    public decimal DamageCost { get; private set; }

    public bool HasDamage { get; private set; }

    public void PickUp(
        DateTimeOffset pickedUpAt,
        int mileage)
    {
        if (Status != RentalStatus.Reserved)
            throw new InvalidOperationException(
                "Only reserved rentals can be picked up.");

        if (pickedUpAt.ToOffset(
                Period.StartDate.Offset).Date
            != Period.StartDate.Date)
            throw new InvalidOperationException(
                "Pickup must occur on the reservation start date.");

        if (pickedUpAt < CreatedAt)
            throw new ArgumentException(
                "Pickup cannot precede reservation creation.");

        if (pickedUpAt >= Period.EndDate)
            throw new InvalidOperationException(
                "The reservation period has expired.");

        if (mileage < 0)
            throw new ArgumentOutOfRangeException(
                nameof(mileage));

        PickedUpAt = pickedUpAt;
        PickupMileage = mileage;
        Status = RentalStatus.InProgress;
    }

    public decimal Return(
        DateTimeOffset returnedAt,
        int mileage,
        bool hasDamage,
        decimal damageCost,
        int includedKmPerDay,
        decimal extraKmPrice,
        decimal latePenaltyMultiplier)
    {
        if (Status != RentalStatus.InProgress)
            throw new InvalidOperationException(
                "Only active rentals can be returned.");

        if (!PickedUpAt.HasValue ||
            !PickupMileage.HasValue)
            throw new InvalidOperationException(
                "Pickup information is missing.");

        if (returnedAt < PickedUpAt.Value)
            throw new ArgumentException(
                "Return cannot precede pickup.");

        if (mileage < PickupMileage.Value)
            throw new ArgumentException(
                "Return mileage cannot be lower than pickup mileage.");

        if (damageCost < 0)
            throw new ArgumentOutOfRangeException(
                nameof(damageCost));

        if (!hasDamage && damageCost != 0)
            throw new ArgumentException(
                "Damage costs require reported damage.");

        if (includedKmPerDay < 0)
            throw new ArgumentOutOfRangeException(
                nameof(includedKmPerDay));

        if (extraKmPrice < 0)
            throw new ArgumentOutOfRangeException(
                nameof(extraKmPrice));

        if (latePenaltyMultiplier < 1)
            throw new ArgumentOutOfRangeException(
                nameof(latePenaltyMultiplier));

        long travelledKm =
            (long)mileage - PickupMileage.Value;

        long includedKm =
            (long)Period.Days * includedKmPerDay;

        long extraKm = Math.Max(
            0L, travelledKm - includedKm);

        int lateDays = returnedAt > Period.EndDate
            ? (int)Math.Ceiling(
                (decimal)(returnedAt - Period.EndDate).Ticks
                / TimeSpan.TicksPerDay)
            : 0;

        decimal extraCost = decimal.Round(
            extraKm * extraKmPrice,
            2,
            MidpointRounding.AwayFromZero);

        decimal lateCost = decimal.Round(
            lateDays * DailyRate * latePenaltyMultiplier,
            2,
            MidpointRounding.AwayFromZero);

        decimal roundedDamage = decimal.Round(
            damageCost,
            2,
            MidpointRounding.AwayFromZero);

        decimal total = ReservedPrice
            + extraCost
            + lateCost
            + roundedDamage;

        ReturnedAt = returnedAt;
        ReturnMileage = mileage;
        HasDamage = hasDamage;
        DamageCost = roundedDamage;
        ExtraMileageCost = extraCost;
        LateReturnCost = lateCost;
        FinalCost = total;

        Status = RentalStatus.Returned;

        return total;
    }

    public void Close(DateTimeOffset closedAt)
    {
        if (Status != RentalStatus.Returned)
            throw new InvalidOperationException(
                "Only returned rentals can be closed.");

        if (!ReturnedAt.HasValue ||
            !FinalCost.HasValue)
            throw new InvalidOperationException(
                "Return information is missing.");

        if (closedAt < ReturnedAt.Value)
            throw new ArgumentException(
                "Payment cannot precede return.");

        ClosedAt = closedAt;
        Status = RentalStatus.Closed;
    }


    internal void RestoreLifecycle(
        RentalStatus status,
        DateTimeOffset pickedUpAt,
        int pickupMileage,
        DateTimeOffset? returnedAt,
        int? returnMileage,
        DateTimeOffset? closedAt,
        bool hasDamage,
        decimal extraMileageCost,
        decimal lateReturnCost,
        decimal damageCost,
        decimal? finalCost)
    {
        if (status != RentalStatus.InProgress &&
            status != RentalStatus.Returned &&
            status != RentalStatus.Closed)
            throw new InvalidOperationException(
                "Invalid lifecycle status.");

        if (extraMileageCost < 0 ||
            lateReturnCost < 0 ||
            damageCost < 0)
            throw new ArgumentException(
                "Invalid stored costs.");

        if (!hasDamage && damageCost != 0)
            throw new ArgumentException(
                "Invalid stored damage information.");

        if (status == RentalStatus.InProgress)
        {
            if (returnedAt.HasValue ||
                returnMileage.HasValue ||
                closedAt.HasValue ||
                finalCost.HasValue ||
                hasDamage ||
                extraMileageCost != 0 ||
                lateReturnCost != 0 ||
                damageCost != 0)
                throw new ArgumentException(
                    "Invalid active rental data.");
        }
        else
        {
            if (!returnedAt.HasValue ||
                !returnMileage.HasValue ||
                !finalCost.HasValue)
                throw new ArgumentException(
                    "Missing return information.");

            if (returnedAt.Value < pickedUpAt ||
                returnMileage.Value < pickupMileage)
                throw new ArgumentException(
                    "Invalid return information.");

            if (finalCost.Value != ReservedPrice +
                extraMileageCost + lateReturnCost + damageCost)
                throw new ArgumentException(
                    "Invalid stored final cost.");

            if (status == RentalStatus.Returned &&
                closedAt.HasValue)
                throw new ArgumentException(
                    "Unexpected payment date.");

            if (status == RentalStatus.Closed &&
                (!closedAt.HasValue ||
                 closedAt.Value < returnedAt.Value))
                throw new ArgumentException(
                    "Invalid payment date.");
        }

        PickUp(pickedUpAt, pickupMileage);

        ReturnedAt = returnedAt;
        ReturnMileage = returnMileage;
        ClosedAt = closedAt;
        HasDamage = hasDamage;
        ExtraMileageCost = extraMileageCost;
        LateReturnCost = lateReturnCost;
        DamageCost = damageCost;
        FinalCost = finalCost;
        Status = status;
    }

}
