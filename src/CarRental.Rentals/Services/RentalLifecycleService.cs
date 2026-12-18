using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Rentals.Interfaces;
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
    private readonly TimeProvider _clock;
    private readonly ILogger<RentalLifecycleService> _logger;

    public RentalLifecycleService(
        IRentalRepository rentals,
        ICarRepository cars,
        ICurrentUser session,
        TimeProvider clock,
        ILogger<RentalLifecycleService> logger)
    {
        _rentals = rentals;
        _cars = cars;
        _session = session;
        _clock = clock;
        _logger = logger;
    }

    public void PickUp(Guid rentalId, int mileage)
    {
        RequireAdministrator();

        var rental = _rentals.FindById(rentalId)
            ?? throw new KeyNotFoundException(
                "Rental not found.");

        var car = _cars.FindById(rental.CarId)
            ?? throw new KeyNotFoundException(
                "Vehicle not found.");

        if (car.Status != CarStatus.Available)
            throw new InvalidOperationException(
                "Vehicle is not available for pickup.");

        if (mileage != car.Mileage.Kilometers)
            throw new ArgumentException(
                "Pickup mileage must match recorded vehicle mileage.");

        if (_rentals.FindByCarId(car.Id).Any(
            r => r.Id != rentalId &&
                 r.Status == RentalStatus.InProgress))
            throw new InvalidOperationException(
                "Vehicle already has an active rental.");

        var originalRental =
            Repositories.RentalStorageRecord
                .FromRental(rental);

        rental.PickUp(_clock.GetUtcNow(), mileage);

        car.MarkRented();

        _rentals.Update(rental);

        try
        {
            _cars.Update(car);
        }
        catch
        {
            try
            {
                _rentals.Update(originalRental.ToRental());
            }
            catch (Exception rollbackError)
            {
                _logger.LogCritical(
                    rollbackError,
                    "Pickup rollback failed for rental {RentalId}.",
                    rentalId);

                throw new InvalidOperationException(
                    "Pickup failed and storage requires recovery.",
                    rollbackError);
            }

            throw;
        }

        _logger.LogInformation(
            "Rental {RentalId} picked up successfully.",
            rentalId);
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
}
