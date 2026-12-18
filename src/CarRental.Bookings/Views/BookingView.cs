using CarRental.Bookings.Models;
using CarRental.Fleet.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;
using CarRental.Shared.ValueObjects;
using System.Globalization;

namespace CarRental.Bookings.Views;

public sealed class BookingView :
    IView<IReadOnlyList<BookingSummary>>
{
    private readonly IConsoleService _console;

    public BookingView(IConsoleService console)
    {
        _console = console;
    }

    public RentalPeriod ReadPeriod()
    {
        var start = ReadDate("Start date");
        var end = ReadDate("End date");

        return new RentalPeriod(start, end);
    }

    private DateTimeOffset ReadDate(string label)
    {
        _console.WriteLine(
            $"{label} (yyyy-MM-dd HH:mm zzz):");

        var input = _console.ReadLine();

        if (!DateTimeOffset.TryParseExact(
            input,
            "yyyy-MM-dd HH:mm zzz",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date))
        {
            throw new ArgumentException(
                "Invalid date format.");
        }

        return date;
    }

    public string? ReadCategory()
    {
        _console.WriteLine(
            "Category: Economic / SUV / Premium");

        _console.WriteLine(
            "Press Enter for all categories.");

        var input = _console.ReadLine();

        return string.IsNullOrWhiteSpace(input)
            ? null
            : input.Trim();
    }

    public Guid? SelectCar(
        IReadOnlyList<AvailableCarSummary> cars)
    {
        if (cars.Count == 0)
        {
            ShowMessage("No available vehicles.");
            return null;
        }

        ShowMessage("AVAILABLE VEHICLES");
        ShowMessage("--------------------------------");

        for (int i = 0; i < cars.Count; i++)
        {
            var car = cars[i];

            ShowMessage(
                $"{i + 1}. {car.Brand} {car.Model}");

            ShowMessage(
                $"   Plate: {car.PlateNumber}");

            ShowMessage(
                $"   Category: {car.Category}");

            ShowMessage(
                $"   Total: {car.TotalPrice:F2} RON");
        }

        var index = ReadSelection(cars.Count);

        return index.HasValue
            ? cars[index.Value].Id
            : null;
    }

    public void Render(
        IReadOnlyList<BookingSummary> bookings)
    {
        ShowMessage("MY RESERVATIONS");
        ShowMessage("--------------------------------");

        if (bookings.Count == 0)
        {
            ShowMessage("No active reservations.");
            return;
        }

        for (int i = 0; i < bookings.Count; i++)
        {
            var booking = bookings[i];

            ShowMessage(
                $"{i + 1}. {booking.PlateNumber}");

            ShowMessage(
                $"   Category: {booking.Category}");

            ShowMessage(
                $"   Start: {booking.StartDate:yyyy-MM-dd HH:mm zzz}");

            ShowMessage(
                $"   End: {booking.EndDate:yyyy-MM-dd HH:mm zzz}");

            ShowMessage(
                $"   Duration: {booking.Days} days");

            ShowMessage(
                $"   Price: {booking.ReservedPrice:F2} RON");

            ShowMessage(
                $"   Status: {booking.Status}");
        }
    }

    public Guid? SelectReservation(
        IReadOnlyList<BookingSummary> bookings)
    {
        Render(bookings);

        if (bookings.Count == 0)
            return null;

        var index = ReadSelection(bookings.Count);

        return index.HasValue
            ? bookings[index.Value].Id
            : null;
    }

    private int? ReadSelection(int count)
    {
        ShowMessage("Select an option or 0 to return:");

        var input = _console.ReadLine();

        if (input == null || input.Trim() == "0")
            return null;

        if (!int.TryParse(input, out int index)
            || index < 1 || index > count)
        {
            throw new ArgumentException(
                "Invalid selection.");
        }

        return index - 1;
    }

    public bool Confirm(string message)
    {
        ShowMessage($"{message} (y/n)");

        return string.Equals(
            _console.ReadLine()?.Trim(),
            "y",
            StringComparison.OrdinalIgnoreCase);
    }

    public void ShowMessage(string message)
    {
        _console.WriteLine(message);
    }
}
