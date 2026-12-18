using CarRental.Rentals.Models;
using CarRental.Rentals.Views;
using CarRental.Shared.Enums;
using RentalFramework.Core.Abstractions;
using Xunit;

namespace CarRental.Core.Tests;

public sealed class RentalManagementViewTests
{
    private readonly TestConsole _console = new();
    private readonly RentalManagementView _view;

    public RentalManagementViewTests()
    {
        _view = new RentalManagementView(_console);
    }

    private static RentalManagementSummary CreateRental()
    {
        var start = new DateTimeOffset(
            2027, 1, 10, 10, 0, 0, TimeSpan.Zero);

        return new RentalManagementSummary(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "TM88BMW",
            "Premium",
            start,
            start.AddDays(3),
            RentalStatus.Reserved,
            1350m,
            null,
            null,
            null,
            null,
            null,
            null,
            10000,
            0m,
            0m,
            0m,
            false);
    }

    [Fact]
    public void Render_EmptyList_ShowsMessage()
    {
        _view.Render(
            Array.Empty<RentalManagementSummary>());

        Assert.Contains(
            "No rentals found.",
            _console.Output);
    }

    [Fact]
    public void Render_ShowsPlateAndStatus()
    {
        _view.Render(new[] { CreateRental() });

        Assert.Contains(
            _console.Output,
            line => line.Contains("TM88BMW") &&
                    line.Contains("Reserved"));
    }

    [Fact]
    public void SelectRental_ValidSelection_ReturnsRental()
    {
        var rental = CreateRental();

        _console.Input.Enqueue("1");

        var selected = _view.SelectRental(
            new[] { rental });

        Assert.Equal(rental, selected);
    }

    [Fact]
    public void SelectRental_Zero_ReturnsNull()
    {
        _console.Input.Enqueue("0");

        Assert.Null(
            _view.SelectRental(
                new[] { CreateRental() }));
    }

    [Fact]
    public void SelectRental_EmptyList_ReturnsNull()
    {
        Assert.Null(
            _view.SelectRental(
                Array.Empty<RentalManagementSummary>()));
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("2")]
    [InlineData("abc")]
    public void SelectRental_InvalidSelection_Throws(
        string input)
    {
        _console.Input.Enqueue(input);

        Assert.Throws<ArgumentException>(() =>
            _view.SelectRental(
                new[] { CreateRental() }));
    }

    [Fact]
    public void ReadMileage_ValidValue_ReturnsMileage()
    {
        _console.Input.Enqueue("12000");

        Assert.Equal(
            12000,
            _view.ReadMileage("Mileage"));
    }

    [Theory]
    [InlineData("-100")]
    [InlineData("abc")]
    public void ReadMileage_InvalidValue_Throws(
        string input)
    {
        _console.Input.Enqueue(input);

        Assert.Throws<ArgumentException>(() =>
            _view.ReadMileage("Mileage"));
    }

    [Theory]
    [InlineData("150.50")]
    [InlineData("150,50")]
    public void ReadAmount_AcceptsDecimalSeparators(
        string input)
    {
        _console.Input.Enqueue(input);

        Assert.Equal(
            150.50m,
            _view.ReadAmount("Amount"));
    }

    [Theory]
    [InlineData("-10")]
    [InlineData("abc")]
    [InlineData("1,000.50")]
    public void ReadAmount_InvalidValue_Throws(
        string input)
    {
        _console.Input.Enqueue(input);

        Assert.Throws<ArgumentException>(() =>
            _view.ReadAmount("Amount"));
    }

    [Theory]
    [InlineData("y", true)]
    [InlineData("Y", true)]
    [InlineData("n", false)]
    [InlineData("N", false)]
    public void Confirm_HandlesValidAnswers(
        string input,
        bool expected)
    {
        _console.Input.Enqueue(input);

        Assert.Equal(
            expected,
            _view.Confirm("Confirm?"));
    }

    [Fact]
    public void Confirm_InvalidAnswer_Throws()
    {
        _console.Input.Enqueue("maybe");

        Assert.Throws<ArgumentException>(() =>
            _view.Confirm("Confirm?"));
    }

    [Fact]
    public void ReadDamage_Yes_ReturnsTrue()
    {
        _console.Input.Enqueue("y");

        Assert.True(_view.ReadDamage());
    }

    [Fact]
    public void ReadDamage_No_ReturnsFalse()
    {
        _console.Input.Enqueue("n");

        Assert.False(_view.ReadDamage());
    }

    [Fact]
    public void RenderReturnResult_ShowsServiceStatus()
    {
        var result = new RentalReturnResult(
            Guid.NewGuid(),
            1350m,
            1200,
            900,
            300,
            1,
            150m,
            600m,
            500m,
            2600m,
            true);

        _view.RenderReturnResult(result);

        Assert.Contains(
            "Vehicle status: InService",
            _console.Output);

        Assert.Contains(
            "Rental status: Returned",
            _console.Output);
    }

    [Fact]
    public void RenderPaymentResult_ShowsClosedStatus()
    {
        var result = new RentalPaymentResult(
            Guid.NewGuid(),
            1350m,
            DateTimeOffset.UtcNow);

        _view.RenderPaymentResult(result);

        Assert.Contains(
            "Rental status: Closed",
            _console.Output);
    }

    private sealed class TestConsole : IConsoleService
    {
        public Queue<string?> Input { get; } = new();

        public List<string> Output { get; } = new();

        public void Write(string message)
            => Output.Add(message);

        public void WriteLine(string message)
            => Output.Add(message);

        public string? ReadLine()
            => Input.Count > 0
                ? Input.Dequeue()
                : null;

        public string ReadSecret()
            => ReadLine() ?? "";

        public void Clear()
        {
        }
    }
}
