using CarRental.Fleet.Models;
using CarRental.Shared.ValueObjects;

namespace CarRental.Fleet.Interfaces;

public interface ICarSearchService
{
    IReadOnlyList<AvailableCarSummary> Search(
        RentalPeriod period,
        string? categoryName = null);
}
