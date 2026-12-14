using CarRental.Fleet.Models;
using CarRental.Fleet.Models.ValueObjects;
using CarRental.Fleet.Repositories;
using CarRental.Fleet.Services;
using CarRental.Shared.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.Wrappers;
using Xunit;

namespace CarRental.Core.Tests;

public class JsonCarRepositoryTests
{
    private readonly FakeFileStorage _storage = new();

    private readonly CategoryCatalog _catalog = new(
        new PricingOptions
        {
            Economic = new DiscountPricingOptions
            {
                DailyRate = 150m,
                DiscountThreshold = 7,
                Discount = 0.10m
            },

            SUV = new DiscountPricingOptions
            {
                DailyRate = 250m,
                DiscountThreshold = 7,
                Discount = 0.15m
            },

            Premium = new PremiumPricingOptions
            {
                DailyRate = 400m,
                InsurancePerDay = 50m
            }
        });

    private sealed class FakeFileStorage : IFileStorage
    {
        public string? Content { get; set; }

        public bool FailWrites { get; set; }

        public bool Exists(string path)
        {
            return Content is not null;
        }

        public string? ReadAllText(string path)
        {
            return Content;
        }

        public void WriteAllText(
            string path, string content)
        {
            if (FailWrites)
                throw new IOException("Simulated write failure.");

            Content = content;
        }
    }

    private JsonCarRepository CreateRepository()
    {
        return new JsonCarRepository(
            _storage,
            _catalog,
            new StorageOptions(),
            NullLogger<JsonCarRepository>.Instance);
    }

    private Car CreateCar(string plate = "TM25ABC")
    {
        return new Car(
            Guid.NewGuid(),
            new LicensePlate(plate),
            "Volkswagen",
            "Golf",
            2022,
            _catalog.GetByName("Economic"),
            new Mileage(25000));
    }

    [Fact]
    public void Load_MissingFile_StartsEmpty()
    {
        var repository = CreateRepository();

        Assert.Empty(repository.GetAll());

        Assert.False(repository.IsReadOnly);
    }

    [Fact]
    public void Add_ThenReload_PreservesCar()
    {
        var repository = CreateRepository();

        var car = CreateCar();

        car.EnterService();

        repository.Add(car);

        var reloaded = CreateRepository();

        var saved = reloaded.FindById(car.Id)!;

        Assert.Equal(car.Id, saved.Id);
        Assert.Equal(car.PlateNumber, saved.PlateNumber);
        Assert.Equal("Volkswagen", saved.Brand);
        Assert.Equal("Golf", saved.Model);
        Assert.Equal(2022, saved.Year);
        Assert.Equal(25000, saved.Mileage.Kilometers);
        Assert.Equal("Economic", saved.Category.Name);
        Assert.Equal(CarStatus.InService, saved.Status);
        Assert.Equal(945m, saved.CalculatePrice(7));
    }

    [Fact]
    public void UpdateAndRemove_ArePersisted()
    {
        var repository = CreateRepository();

        var car = CreateCar();

        repository.Add(car);

        car.EnterService();

        repository.Update(car);

        var reloaded = CreateRepository();

        Assert.Equal(
            CarStatus.InService,
            reloaded.FindById(car.Id)!.Status);

        Assert.True(reloaded.Remove(car.Id));

        Assert.Empty(CreateRepository().GetAll());
    }

    [Fact]
    public void Add_DuplicatePlate_PreservesStorage()
    {
        var repository = CreateRepository();

        repository.Add(CreateCar());

        string? originalJson = _storage.Content;

        Assert.Throws<InvalidOperationException>(() =>
            repository.Add(CreateCar("tm-25-abc")));

        Assert.Equal(originalJson, _storage.Content);

        Assert.Single(repository.GetAll());
    }

    [Theory]
    [InlineData("{ broken json")]
    [InlineData("null")]
    [InlineData("[{}]")]
    public void Load_InvalidJson_DisablesWrites(string json)
    {
        _storage.Content = json;

        var repository = CreateRepository();

        Assert.True(repository.IsReadOnly);

        Assert.Throws<InvalidOperationException>(() =>
            repository.Add(CreateCar()));

        Assert.Equal(json, _storage.Content);
    }

    [Fact]
    public void Add_WriteFailure_PreservesPreviousState()
    {
        var repository = CreateRepository();

        repository.Add(CreateCar());

        string? originalJson = _storage.Content;

        _storage.FailWrites = true;

        Assert.Throws<IOException>(() =>
            repository.Add(CreateCar("TM26ABC")));

        Assert.Single(repository.GetAll());

        Assert.Equal(originalJson, _storage.Content);
    }

    [Fact]
    public void FindById_ReturnsIndependentCopy()
    {
        var repository = CreateRepository();

        var car = CreateCar();

        repository.Add(car);

        var loaded = repository.FindById(car.Id)!;

        loaded.EnterService();

        Assert.Equal(
            CarStatus.Available,
            repository.FindById(car.Id)!.Status);
    }

    [Fact]
    public void RealFileStorage_PersistsAcrossRepositories()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        try
        {
            var options = new StorageOptions
            {
                JsonDirectory = directory
            };

            var repository = new JsonCarRepository(
                new FileWrapper(),
                _catalog,
                options,
                NullLogger<JsonCarRepository>.Instance);

            var car = CreateCar();

            repository.Add(car);

            Assert.True(File.Exists(
                Path.Combine(directory, "cars.json")));

            var reloaded = new JsonCarRepository(
                new FileWrapper(),
                _catalog,
                options,
                NullLogger<JsonCarRepository>.Instance);

            Assert.NotNull(reloaded.FindById(car.Id));
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }
}
