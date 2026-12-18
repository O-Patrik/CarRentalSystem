using System.Text.Json;
using System.Text.Json.Serialization;
using CarRental.Rentals.Interfaces;
using CarRental.Rentals.Models;
using CarRental.Shared.Configuration;
using Microsoft.Extensions.Logging;
using RentalFramework.Core.Abstractions;

namespace CarRental.Rentals.Repositories;

public sealed class JsonRentalRepository : IRentalRepository
{
    private readonly IFileStorage _storage;

    private readonly ILogger<JsonRentalRepository> _logger;

    private readonly string _path;

    private RentalRepository _repository = new();

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        RespectRequiredConstructorParameters = true,
        Converters =
        {
            new JsonStringEnumConverter(
                allowIntegerValues: false)
        }
    };

    public bool IsReadOnly { get; private set; }

    public JsonRentalRepository(
        IFileStorage storage,
        StorageOptions options,
        ILogger<JsonRentalRepository> logger)
    {
        _storage = storage;
        _logger = logger;
        _path = Path.Combine(
            options.JsonDirectory, "rentals.json");

        Load();
    }

    private void Load()
    {
        try
        {
            var json = _storage.ReadAllText(_path);

            if (json is null)
            {
                _logger.LogInformation(
                    "Rental storage does not exist. Starting empty.");

                return;
            }

            var records = JsonSerializer.Deserialize<
                List<RentalStorageRecord>>(json, _jsonOptions)
                ?? throw new JsonException(
                    "Invalid rental storage.");

            var loaded = new RentalRepository();

            foreach (var record in records)
            {
                if (record is null)
                    throw new JsonException("Invalid rental record.");

                loaded.Add(record.ToRental());
            }

            _repository = loaded;

            _logger.LogInformation(
                "Loaded {Count} rentals.",
                records.Count);
        }
        catch (Exception ex) when (
            ex is JsonException or
            IOException or
            UnauthorizedAccessException or
            ArgumentException or
            InvalidOperationException)
        {
            IsReadOnly = true;

            _logger.LogError(
                ex,
                "Rental storage unavailable. Access disabled.");
        }
    }

    private void EnsureAvailable()
    {
        if (IsReadOnly)
            throw new InvalidOperationException(
                "Rental storage is unavailable.");
    }

    private static Rental Clone(Rental rental)
    {
        return RentalStorageRecord
            .FromRental(rental)
            .ToRental();
    }

    private RentalRepository CreateSnapshot()
    {
        var snapshot = new RentalRepository();

        foreach (var rental in _repository.GetAll())
            snapshot.Add(Clone(rental));

        return snapshot;
    }

    private void Save(RentalRepository snapshot)
    {
        var records = snapshot.GetAll()
            .Select(RentalStorageRecord.FromRental)
            .ToList();

        var json = JsonSerializer.Serialize(
            records, _jsonOptions);

        _storage.WriteAllText(_path, json);

        _repository = snapshot;
    }

    public IReadOnlyList<Rental> GetAll()
    {
        EnsureAvailable();

        return _repository.GetAll()
            .Select(Clone)
            .ToList()
            .AsReadOnly();
    }

    public Rental? FindById(Guid id)
    {
        EnsureAvailable();

        var rental = _repository.FindById(id);

        return rental is null ? null : Clone(rental);
    }

    public void Add(Rental rental)
    {
        EnsureAvailable();

        var snapshot = CreateSnapshot();

        snapshot.Add(Clone(rental));

        Save(snapshot);
    }

    public void Update(Rental rental)
    {
        EnsureAvailable();

        var snapshot = CreateSnapshot();

        snapshot.Update(Clone(rental));

        Save(snapshot);
    }

    public bool Remove(Guid id)
    {
        EnsureAvailable();

        var snapshot = CreateSnapshot();

        if (!snapshot.Remove(id))
            return false;

        Save(snapshot);

        return true;
    }

    public IReadOnlyList<Rental> FindByClientId(Guid clientId)
    {
        return GetAll()
            .Where(rental => rental.ClientId == clientId)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Rental> FindByCarId(Guid carId)
    {
        return GetAll()
            .Where(rental => rental.CarId == carId)
            .ToList()
            .AsReadOnly();
    }
}
