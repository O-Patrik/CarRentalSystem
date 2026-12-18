using CarRental.Bookings.Views;
using CarRental.Bookings.Models;
using CarRental.Fleet.Models;
using CarRental.Shared.Enums;
using RentalFramework.Core.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class BookingViewTests
{
    private readonly TestConsole _console = new();
    private readonly BookingView _view;

    public BookingViewTests()
    {
        _view = new BookingView(_console);
    }

    [Fact]
    public void ReadPeriod_ValidDates_ReturnsPeriod()
    {
        _console.AddInput(
            "2027-01-10 10:00 +02:00",
            "2027-01-13 10:00 +02:00");

        var period = _view.ReadPeriod();

        Assert.Equal(3, period.Days);
    }

    [Fact]
    public void ReadPeriod_InvalidFormat_Throws()
    {
        _console.AddInput("invalid");

        Assert.Throws<ArgumentException>(
            () => _view.ReadPeriod());
    }

    [Fact]
    public void ReadPeriod_EndBeforeStart_Throws()
    {
        _console.AddInput(
            "2027-01-13 10:00 +02:00",
            "2027-01-10 10:00 +02:00");

        Assert.Throws<ArgumentException>(
            () => _view.ReadPeriod());
    }

    [Fact]
    public void ReadCategory_EmptyInput_ReturnsNull()
    {
        _console.AddInput("");

        Assert.Null(_view.ReadCategory());
    }

    [Fact]
    public void ReadCategory_ValidInput_ReturnsCategory()
    {
        _console.AddInput(" Premium ");

        Assert.Equal("Premium", _view.ReadCategory());
    }

    [Fact]
    public void SelectCar_EmptyList_ReturnsNull()
    {
        Assert.Null(_view.SelectCar(
            Array.Empty<AvailableCarSummary>()));
    }

    [Fact]
    public void SelectCar_ValidSelection_ReturnsId()
    {
        var car = CreateCar();

        _console.AddInput("1");

        Assert.Equal(
            car.Id,
            _view.SelectCar(new[] { car }));
    }

    [Fact]
    public void SelectCar_Zero_ReturnsNull()
    {
        _console.AddInput("0");

        Assert.Null(_view.SelectCar(
            new[] { CreateCar() }));
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("99")]
    [InlineData("abc")]
    public void SelectCar_InvalidSelection_Throws(
        string input)
    {
        _console.AddInput(input);

        Assert.Throws<ArgumentException>(
            () => _view.SelectCar(
                new[] { CreateCar() }));
    }

    [Fact]
    public void SelectReservation_ReturnsCorrectId()
    {
        var booking = CreateBooking();

        _console.AddInput("1");

        Assert.Equal(
            booking.Id,
            _view.SelectReservation(
                new[] { booking }));
    }

    [Fact]
    public void Render_EmptyReservations_ShowsMessage()
    {
        _view.Render(
            Array.Empty<BookingSummary>());

        Assert.Contains(
            "No active reservations.",
            _console.Output);
    }

    [Fact]
    public void Render_Reservation_ShowsPlate()
    {
        _view.Render(new[] { CreateBooking() });

        Assert.Contains(
            _console.Output,
            line => line.Contains("TM88BMW"));
    }

    [Theory]
    [InlineData("y", true)]
    [InlineData("Y", true)]
    [InlineData("n", false)]
    [InlineData("", false)]
    public void Confirm_HandlesUserInput(
        string input,
        bool expected)
    {
        _console.AddInput(input);

        Assert.Equal(
            expected,
            _view.Confirm("Confirm?"));
    }

    private static AvailableCarSummary CreateCar()
    {
        return new AvailableCarSummary(
            Guid.NewGuid(),
            "TM88BMW",
            "BMW",
            "M8 Competition",
            2025,
            "Premium",
            400m,
            3,
            1350m);
    }

    private static BookingSummary CreateBooking()
    {
        var start = new DateTimeOffset(
            2027, 1, 10, 10, 0, 0,
            TimeSpan.FromHours(2));

        return new BookingSummary(
            Guid.NewGuid(),
            "TM88BMW",
            "Premium",
            start,
            start.AddDays(3),
            3,
            1350m,
            RentalStatus.Reserved,
            null);
    }

    private sealed class TestConsole : IConsoleService
    {
        private readonly Queue<string> _input = new();

        public List<string> Output { get; } = new();

        public void AddInput(params string[] values)
        {
            foreach (var value in values)
                _input.Enqueue(value);
        }

        public void Write(string message)
            => Output.Add(message);

        public void WriteLine(string message)
            => Output.Add(message);

        public string? ReadLine()
            => _input.Count > 0
                ? _input.Dequeue()
                : null;

        public string ReadSecret()
            => ReadLine() ?? string.Empty;

        public void Clear()
            => Output.Clear();
    }
}
