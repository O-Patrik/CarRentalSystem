using CarRental.Bookings.Interfaces;
using CarRental.Bookings.Models;
using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Models;
using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging;

namespace CarRental.Bookings.Services;

public sealed class BookingService : IBookingService
{
    private readonly ICarRepository _cars;
    private readonly ICarAvailabilityReader _availability;
    private readonly IRentalRepository _rentals;
    private readonly ICurrentUser _currentUser;
    private readonly RentalRulesOptions _rules;
    private readonly TimeProvider _clock;
    private readonly ILogger<BookingService> _logger;

    public BookingService(
        ICarRepository cars,
        ICarAvailabilityReader availability,
        IRentalRepository rentals,
        ICurrentUser currentUser,
        RentalRulesOptions rules,
        TimeProvider clock,
        ILogger<BookingService> logger)
    {
        _cars = cars;
        _availability = availability;
        _rentals = rentals;
        _currentUser = currentUser;
        _rules = rules;
        _clock = clock;
        _logger = logger;
    }

    private Guid RequireClient()
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.Role != UserRole.Client ||
            !_currentUser.UserId.HasValue)
        {
            throw new UnauthorizedAccessException(
                "Client authentication required.");
        }

        return _currentUser.UserId.Value;
    }

    public BookingSummary Reserve(
        Guid carId,
        RentalPeriod period)
    {
        var clientId = RequireClient();

        ArgumentNullException.ThrowIfNull(period);

        var now = _clock.GetUtcNow();

        if (period.Days < _rules.MinRentalDays ||
            period.Days > _rules.MaxRentalDays)
        {
            throw new ArgumentException(
                $"Rental duration must be between " +
                $"{_rules.MinRentalDays} and " +
                $"{_rules.MaxRentalDays} days.");
        }

        if (!_rules.AllowPastReservations &&
            period.StartDate < now)
        {
            throw new ArgumentException(
                "Reservations cannot start in the past.");
        }

        var car = _cars.FindById(carId)
            ?? throw new KeyNotFoundException(
                "Vehicle not found.");

        if (car.Status != CarStatus.Available)
        {
            throw new InvalidOperationException(
                "Vehicle is not available.");
        }

        var activeCount = _rentals
            .FindByClientId(clientId)
            .Count(rental => rental.IsActive);

        if (activeCount >= _rules.MaxActiveReservations)
        {
            throw new InvalidOperationException(
                "Maximum active rentals reached.");
        }

        var hasOverlap = _availability.HasOverlap(carId, period);

        if (hasOverlap)
        {
            throw new InvalidOperationException(
                "Vehicle already reserved for this period.");
        }

        var price = car.CalculatePrice(period.Days);

        var rental = new Rental(
            Guid.NewGuid(),
            clientId,
            car.Id,
            car.PlateNumber.Value,
            car.Category.Name,
            period,
            car.Category.DailyRate,
            price,
            now);

        _rentals.Add(rental);

        _logger.LogInformation(
            "Client {ClientId} created rental {RentalId} " +
            "for vehicle {CarId}. Price: {Price}.",
            clientId,
            rental.Id,
            car.Id,
            price);

        return ToSummary(rental);
    }

    public CancellationResult Cancel(Guid rentalId)
    {
        var clientId = RequireClient();

        var rental = _rentals.FindById(rentalId)
            ?? throw new KeyNotFoundException(
                "Reservation not found.");

        if (rental.ClientId != clientId)
        {
            throw new UnauthorizedAccessException(
                "Cannot cancel another client's reservation.");
        }

        var fee = rental.Cancel(
            _clock.GetUtcNow(),
            _rules.FreeCancellationHours);

        _rentals.Update(rental);

        _logger.LogInformation(
            "Client {ClientId} cancelled rental {RentalId}. " +
            "Cancellation fee: {Fee}.",
            clientId,
            rental.Id,
            fee);

        return new CancellationResult(
            rental.Id,
            fee);
    }

    public IReadOnlyList<BookingSummary> GetMyReservations()
    {
        var clientId = RequireClient();

        return _rentals.FindByClientId(clientId)
            .Where(rental =>
                rental.Status == RentalStatus.Reserved)
            .OrderBy(rental => rental.Period.StartDate)
            .Select(ToSummary)
            .ToList()
            .AsReadOnly();
    }

    private static BookingSummary ToSummary(Rental rental)
    {
        return new BookingSummary(
            rental.Id,
            rental.PlateNumber,
            rental.CategoryName,
            rental.Period.StartDate,
            rental.Period.EndDate,
            rental.Period.Days,
            rental.ReservedPrice,
            rental.Status,
            rental.FinalCost);
    }
}

