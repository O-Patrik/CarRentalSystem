using CarRental.Fleet.Models;

namespace CarRental.Fleet.Repositories;

internal sealed record CarStorageRecord(
    Guid Id,
    string PlateNumber,
    string Brand,
    string Model,
    int Year,
    string Category,
    int Kilometers,
    CarStatus Status);
