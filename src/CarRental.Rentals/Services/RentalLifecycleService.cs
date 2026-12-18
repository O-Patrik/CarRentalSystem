using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Models;
using CarRental.Rentals.Repositories;
using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace CarRental.Rentals.Services;

public sealed class RentalLifecycleService
    : IRentalLifecycleService
{
    private readonly IRentalRepository _rentals;
    private readonly ICarRepository _cars;
    private readonly ICurrentUser _session;
    private readonly RentalRulesOptions _rules;
    private readonly TimeProvider _clock;
    private readonly ILogger<RentalLifecycleService> _logger;
    private readonly IRentalVehicleWriter? _atomicWriter;

    public RentalLifecycleService(
        IRentalRepository rentals,
        ICarRepository cars,
        ICurrentUser session,
        RentalRulesOptions rules,
        TimeProvider clock,
        ILogger<RentalLifecycleService> logger,
        IRentalVehicleWriter? atomicWriter = null)
    {
        _rentals = rentals;
        _cars = cars;
        _session = session;
        _rules = rules;
        _clock = clock;
        _logger = logger;
        _atomicWriter = atomicWriter;
    }

    public void PickUp(Guid rentalId, int mileage)
    {
        RequireAdministrator();

        var originalRental = FindRental(rentalId);
        var originalCar = FindCar(originalRental.CarId);

        if (originalCar.Status != CarStatus.Available)
            throw new InvalidOperationException(
                "Vehicle is not available for pickup.");

        if (mileage != originalCar.Mileage.Kilometers)
            throw new ArgumentException(
                "Pickup mileage must match recorded vehicle mileage.");

        if (_rentals.FindByCarId(originalCar.Id).Any(
            r => r.Id != rentalId &&
                 r.Status == RentalStatus.InProgress))
            throw new InvalidOperationException(
                "Vehicle already has an active rental.");

        var rental = CopyRental(originalRental);
        var car = CopyCar(originalCar);

        rental.PickUp(_clock.GetUtcNow(), mileage);
        car.MarkRented();

        SaveChanges(originalRental, rental, car);

        _logger.LogInformation(
            "Rental {RentalId} picked up successfully.",
            rentalId);
    }

    public RentalReturnResult Return(
        Guid rentalId,
        int mileage,
        bool hasDamage,
        decimal damageCost)
    {
        RequireAdministrator();

        var originalRental = FindRental(rentalId);
        var originalCar = FindCar(originalRental.CarId);

        if (originalRental.Status != RentalStatus.InProgress)
            throw new InvalidOperationException(
                "Only active rentals can be returned.");

        if (originalCar.Status != CarStatus.Rented)
            throw new InvalidOperationException(
                "Vehicle is not currently rented.");

        var rental = CopyRental(originalRental);
        var car = CopyCar(originalCar);

        var returnedAt = _clock.GetUtcNow();

        decimal total = rental.Return(
            returnedAt,
            mileage,
            hasDamage,
            damageCost,
            _rules.IncludedKmPerDay,
            _rules.ExtraKmPrice,
            _rules.LatePenaltyMultiplier);

        car.CompleteRental(
            new Mileage(mileage),
            hasDamage);

        int travelledKm =
            mileage - rental.PickupMileage!.Value;

        long includedKm =
            (long)rental.Period.Days *
            _rules.IncludedKmPerDay;

        long extraKm = Math.Max(
            0L,
            travelledKm - includedKm);

        int lateDays = returnedAt > rental.Period.EndDate
            ? (int)Math.Ceiling(
                (decimal)(returnedAt - rental.Period.EndDate).Ticks
                / TimeSpan.TicksPerDay)
            : 0;

        var result = new RentalReturnResult(
            rental.Id,
            rental.ReservedPrice,
            travelledKm,
            includedKm,
            extraKm,
            lateDays,
            rental.ExtraMileageCost,
            rental.LateReturnCost,
            rental.DamageCost,
            total,
            hasDamage);

        SaveChanges(originalRental, rental, car);

        _logger.LogInformation(
            "Rental {RentalId} returned. Final cost: {FinalCost}.",
            rentalId,
            total);

        return result;
    }

    private Rental FindRental(Guid id)
    {
        return _rentals.FindById(id)
            ?? throw new KeyNotFoundException(
                "Rental not found.");
    }

    private Car FindCar(Guid id)
    {
        return _cars.FindById(id)
            ?? throw new KeyNotFoundException(
                "Vehicle not found.");
    }

    private static Rental CopyRental(Rental rental)
    {
        return RentalStorageRecord
            .FromRental(rental)
            .ToRental();
    }

    private static Car CopyCar(Car car)
    {
        return new Car(
            car.Id,
            car.PlateNumber,
            car.Brand,
            car.Model,
            car.Year,
            car.Category,
            car.Mileage,
            car.Status);
    }

    private void SaveChanges(
        Rental originalRental,
        Rental updatedRental,
        Car updatedCar)
    {
        if (_atomicWriter is not null)
        {
            _atomicWriter.Save(updatedRental, updatedCar);
            return;
        }

        _rentals.Update(updatedRental);

        try
        {
            _cars.Update(updatedCar);
        }
        catch
        {
            try
            {
                _rentals.Update(originalRental);
            }
            catch (Exception rollbackError)
            {
                _logger.LogCritical(
                    rollbackError,
                    "Rollback failed for rental {RentalId}.",
                    originalRental.Id);

                throw new InvalidOperationException(
                    "Storage requires manual recovery.",
                    rollbackError);
            }

            throw;
        }
    }

    private void RequireAdministrator()
    {
        if (!_session.IsAuthenticated ||
            _session.Role != UserRole.Administrator ||
            !_session.UserId.HasValue ||
            _session.UserId.Value == Guid.Empty)
            throw new UnauthorizedAccessException(
                "Administrator login required.");
    }

    public RentalPaymentResult Close(
        Guid rentalId,
        decimal paidAmount)
    {
        RequireAdministrator();

        var originalRental = FindRental(rentalId);

        if (originalRental.Status != RentalStatus.Returned)
            throw new InvalidOperationException(
                "Only returned rentals can be closed.");

        if (!originalRental.FinalCost.HasValue)
            throw new InvalidOperationException(
                "Final cost is missing.");

        if (paidAmount != originalRental.FinalCost.Value)
            throw new ArgumentException(
                "Payment must match the final rental cost.");

        var rental = CopyRental(originalRental);

        var paidAt = _clock.GetUtcNow();

        rental.Close(paidAt);

        _rentals.Update(rental);

        _logger.LogInformation(
            "Rental {RentalId} closed. Payment: {Amount}.",
            rentalId,
            paidAmount);

        return new RentalPaymentResult(
            rentalId,
            paidAmount,
            paidAt);
    }

    public IReadOnlyList<RentalManagementSummary> GetRentals(
        RentalStatus? status = null)
    {
        RequireAdministrator();

        if (status.HasValue &&
            !Enum.IsDefined(status.Value))
            throw new ArgumentException(
                "Invalid rental status.");

        return _rentals.GetAll()
            .Where(r => !status.HasValue ||
                        r.Status == status.Value)
            .OrderByDescending(r => r.Period.StartDate)
            .ThenBy(r => r.Id)
            .Select(ToManagementSummary)
            .ToList()
            .AsReadOnly();
    }

    private RentalManagementSummary ToManagementSummary(
        Rental rental)
    {
        var car = _cars.FindById(rental.CarId);

        return new RentalManagementSummary(
            rental.Id,
            rental.ClientId,
            rental.CarId,
            rental.PlateNumber,
            rental.CategoryName,
            rental.Period.StartDate,
            rental.Period.EndDate,
            rental.Status,
            rental.ReservedPrice,
            rental.FinalCost,
            rental.PickedUpAt,
            rental.ReturnedAt,
            rental.ClosedAt,
            rental.PickupMileage,
            rental.ReturnMileage,
            car?.Mileage.Kilometers,
            rental.ExtraMileageCost,
            rental.LateReturnCost,
            rental.DamageCost,
            rental.HasDamage);
    }

}
