using CarRental.Fleet.Models;
using CarRental.Fleet.Views;
using RentalFramework.Core.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public class FleetViewTests
{
    private sealed class FakeConsole : IConsoleService
    {
        private readonly Queue<string?> _inputs;

        public List<string> Messages { get; } = new();

        public FakeConsole(params string?[] inputs)
        {
            _inputs = new Queue<string?>(inputs);
        }

        public void Write(string message)
        {
            Messages.Add(message);
        }

        public void WriteLine(string message)
        {
            Messages.Add(message);
        }

        public string? ReadLine()
        {
            return _inputs.Count > 0
                ? _inputs.Dequeue()
                : null;
        }

        public string ReadSecret()
        {
            return ReadLine() ?? "";
        }

        public void Clear()
        {
        }
    }

    [Fact]
    public void ReadCarForm_ValidInput_ReturnsModel()
    {
        var console = new FakeConsole(
            "TM25ABC",
            "Volkswagen",
            "Golf",
            "2022",
            "Economic",
            "25000");

        var view = new FleetView(console);

        var result = view.ReadCarForm(
            new[] { "Economic", "SUV", "Premium" },
            true);

        Assert.Equal("TM25ABC", result.PlateNumber);
        Assert.Equal("Volkswagen", result.Brand);
        Assert.Equal(2022, result.Year);
        Assert.Equal<int?>(25000, result.Kilometers);
    }

    [Fact]
    public void ReadCarForm_InvalidYear_Throws()
    {
        var console = new FakeConsole(
            "TM25ABC",
            "Volkswagen",
            "Golf",
            "invalid-year");

        var view = new FleetView(console);

        Assert.Throws<ArgumentException>(() =>
            view.ReadCarForm(
                new[] { "Economic" }, true));
    }

    [Fact]
    public void SelectCar_ReturnsSelectedIdentifier()
    {
        var view = new FleetView(
            new FakeConsole("1"));

        var car = new CarSummary(
            Guid.NewGuid(),
            "TM25ABC",
            "Volkswagen",
            "Golf",
            2022,
            "Economic",
            150m,
            25000,
            CarStatus.Available);

        Assert.Equal<Guid?>(
            car.Id,
            view.SelectCar(new[] { car }));
    }

    [Fact]
    public void ReadSearchForm_ValidDates_ReturnsPeriod()
    {
        var view = new CarSearchView(
            new FakeConsole(
                "2030-01-10 10:00 +02:00",
                "2030-01-17 10:00 +02:00",
                "Economic"));

        var result = view.ReadSearchForm(
            new[] { "Economic" });

        Assert.Equal(
            TimeSpan.FromDays(7),
            result.EndDate - result.StartDate);

        Assert.Equal("Economic", result.Category);
    }

    [Fact]
    public void ReadSearchForm_InvalidDate_Throws()
    {
        var view = new CarSearchView(
            new FakeConsole("invalid-date"));

        Assert.Throws<ArgumentException>(() =>
            view.ReadSearchForm(
                new[] { "Economic" }));
    }
}
