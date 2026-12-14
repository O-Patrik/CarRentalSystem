using System.Text.Json;
using System.Text.Json.Serialization;
using CarRental.Fleet.Interfaces;
using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Services;
using CarRental.Shared.Configuration;
using Microsoft.Extensions.Logging;
using RentalFramework.Core.Abstractions;

namespace CarRental.Fleet.Repositories;

public sealed class JsonCarRepository : ICarRepository
{
    private readonly IFileStorage _storage;
    private readonly CategoryCatalog _catalog;
    private readonly ILogger<JsonCarRepository> _logger;
    private readonly string _path;

    private CarRepository _repository;

    public bool IsReadOnly { get; private set; }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        RespectRequiredConstructorParameters = true,
        Converters =
        {
            new JsonStringEnumConverter(
                allowIntegerValues: false)
        }
    };

    public JsonCarRepository(
        IFileStorage storage,
        CategoryCatalog catalog,
        StorageOptions options,
        ILogger<JsonCarRepository> logger)
    {
        _storage = storage;
        _catalog = catalog;
        _logger = logger;

        _path = Path.Combine(
            options.JsonDirectory, "cars.json");

        _repository = Load();
    }

    private CarRepository Load()
    {
        try
        {
            var repository = new CarRepository();

            string? json = _storage.ReadAllText(_path);

            if (json is null)
            {
                _logger.LogInformation(
                    "Fleet storage does not exist. Starting empty.");

                return repository;
            }

            var records = JsonSerializer.Deserialize<
                List<CarStorageRecord>>(json, JsonOptions);

            if (records is null)
                throw new JsonException("Invalid fleet data.");

            foreach (var record in records)
            {
                if (record is null)
                    throw new JsonException("Invalid car record.");

                repository.Add(FromRecord(record));
            }

            _logger.LogInformation(
                "Loaded {Count} cars from JSON.",
                repository.GetAll().Count);

            return repository;
        }
        catch (Exception exception) when (
            exception is JsonException
            or IOException
            or UnauthorizedAccessException
            or ArgumentException
            or InvalidOperationException
            or KeyNotFoundException)
        {
            IsReadOnly = true;

            _logger.LogError(
                exception,
                "Cannot load fleet storage {Path}. " +
                "Fleet modifications are disabled.",
                _path);

            return new CarRepository();
        }
    }

    private Car FromRecord(CarStorageRecord record)
    {
        return new Car(
            record.Id,
            new LicensePlate(record.PlateNumber),
            record.Brand,
            record.Model,
            record.Year,
            _catalog.GetByName(record.Category),
            new Mileage(record.Kilometers),
            record.Status);
    }

    private static CarStorageRecord ToRecord(Car car)
    {
        return new CarStorageRecord(
            car.Id,
            car.PlateNumber.Value,
            car.Brand,
            car.Model,
            car.Year,
            car.Category.Name,
            car.Mileage.Kilometers,
            car.Status);
    }

    private static Car Clone(Car car)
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

    private CarRepository CreateSnapshot()
    {
        var snapshot = new CarRepository();

        foreach (var car in _repository.GetAll())
            snapshot.Add(Clone(car));

        return snapshot;
    }

    private void EnsureWritable()
    {
        if (IsReadOnly)
        {
            throw new InvalidOperationException(
                "Fleet storage requires recovery before writing.");
        }
    }

    private void Save(CarRepository snapshot)
    {
        EnsureWritable();

        var records = snapshot.GetAll()
            .Select(ToRecord)
            .ToList();

        string json = JsonSerializer.Serialize(
            records, JsonOptions);

        try
        {
            _storage.WriteAllText(_path, json);

            _repository = snapshot;

            _logger.LogInformation(
                "Saved {Count} cars to JSON.",
                records.Count);
        }
        catch (Exception exception) when (
            exception is IOException
            or UnauthorizedAccessException)
        {
            _logger.LogError(
                exception,
                "Failed to save fleet data.");

            throw;
        }
    }

    public IReadOnlyList<Car> GetAll()
    {
        return _repository.GetAll()
            .Select(Clone)
            .ToList()
            .AsReadOnly();
    }

    public Car? FindById(Guid id)
    {
        var car = _repository.FindById(id);

        return car is null ? null : Clone(car);
    }

    public Car? FindByPlateNumber(LicensePlate plateNumber)
    {
        var car = _repository.FindByPlateNumber(plateNumber);

        return car is null ? null : Clone(car);
    }

    public void Add(Car car)
    {
        EnsureWritable();

        var snapshot = CreateSnapshot();

        snapshot.Add(Clone(car));

        Save(snapshot);
    }

    public void Update(Car car)
    {
        EnsureWritable();

        var snapshot = CreateSnapshot();

        snapshot.Update(Clone(car));

        Save(snapshot);
    }

    public bool Remove(Guid id)
    {
        EnsureWritable();

        var snapshot = CreateSnapshot();

        if (!snapshot.Remove(id))
            return false;

        Save(snapshot);

        return true;
    }
}
