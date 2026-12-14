using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Shared.ValueObjects;
using Microsoft.Extensions.Logging;

namespace CarRental.Fleet.Services;

public sealed class CarSearchService : ICarSearchService
{
    private readonly ICarRepository _repository;
    private readonly ICarAvailabilityReader _availability;
    private readonly ICurrentUser _currentUser;
    private readonly CategoryCatalog _catalog;
    private readonly RentalRulesOptions _rules;
    private readonly TimeProvider _clock;
    private readonly ILogger<CarSearchService> _logger;

    public CarSearchService(
        ICarRepository repository,
        ICarAvailabilityReader availability,
        ICurrentUser currentUser,
        CategoryCatalog catalog,
        RentalRulesOptions rules,
        TimeProvider clock,
        ILogger<CarSearchService> logger)
    {
        _repository = repository;
        _availability = availability;
        _currentUser = currentUser;
        _catalog = catalog;
        _rules = rules;
        _clock = clock;
        _logger = logger;
    }

    public IReadOnlyList<AvailableCarSummary> Search(
        RentalPeriod period,
        string? categoryName = null)
    {
        if (!_currentUser.IsAuthenticated ||
            _currentUser.UserId is null ||
            _currentUser.Role != UserRole.Client)
        {
            _logger.LogWarning(
                "Unauthorized vehicle search attempt.");

            throw new UnauthorizedAccessException(
                "Client access required.");
        }

        ArgumentNullException.ThrowIfNull(period);

        if (period.Days < _rules.MinRentalDays ||
            period.Days > _rules.MaxRentalDays)
        {
            throw new ArgumentException(
                $"Rental duration must be between " +
                $"{_rules.MinRentalDays} and " +
                $"{_rules.MaxRentalDays} days.");
        }

        if (!_rules.AllowPastReservations &&
            period.StartDate < _clock.GetUtcNow())
        {
            throw new ArgumentException(
                "Rental cannot start in the past.");
        }

        string? category = string.IsNullOrWhiteSpace(categoryName)
            ? null
            : _catalog.GetByName(categoryName).Name;

        var results = _repository.GetAll()

            .Where(car =>
                car.Status == CarStatus.Available)

            .Where(car =>
                category is null ||
                car.Category.Name == category)

            .Where(car =>
                !_availability.HasOverlap(
                    car.Id, period))

            .Select(car => new AvailableCarSummary(
                car.Id,
                car.PlateNumber.Value,
                car.Brand,
                car.Model,
                car.Year,
                car.Category.Name,
                car.Category.DailyRate,
                period.Days,
                car.CalculatePrice(period.Days)))

            .OrderBy(car => car.TotalPrice)

            .ThenBy(car => car.PlateNumber)

            .ToList()
            .AsReadOnly();

        _logger.LogInformation(
            "Client {UserId} searched for vehicles. " +
            "Found {Count} available cars.",
            _currentUser.UserId,
            results.Count);

        return results;
    }
}
