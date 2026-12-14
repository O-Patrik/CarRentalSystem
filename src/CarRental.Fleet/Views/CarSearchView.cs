using System.Globalization;
using CarRental.Fleet.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.Fleet.Views;

public sealed class CarSearchView
    : IView<IReadOnlyList<AvailableCarSummary>>
{
    private readonly IConsoleService _console;

    private const string DateFormat =
        "yyyy-MM-dd HH:mm zzz";

    public CarSearchView(IConsoleService console)
    {
        _console = console;
    }

    public CarSearchForm ReadSearchForm(
        IReadOnlyList<string> categories)
    {
        _console.WriteLine("");
        _console.WriteLine("========== SEARCH VEHICLES ==========");

        _console.WriteLine(
            "Date format: yyyy-MM-dd HH:mm +02:00");

        var start = ReadDate("Start date: ");
        var end = ReadDate("End date: ");

        _console.WriteLine(
            $"Categories: {string.Join(", ", categories)}");

        _console.Write("Category (empty for all): ");

        string category = _console.ReadLine()
            ?? throw new OperationCanceledException();

        return new CarSearchForm(
            start,
            end,
            string.IsNullOrWhiteSpace(category)
                ? null
                : category.Trim());
    }

    public void Render(
        IReadOnlyList<AvailableCarSummary> cars)
    {
        _console.WriteLine("");
        _console.WriteLine("========== SEARCH RESULTS ==========");

        if (cars.Count == 0)
        {
            _console.WriteLine("No available vehicles.");
            return;
        }

        _console.WriteLine(
            $"Available vehicles: {cars.Count}");

        for (int i = 0; i < cars.Count; i++)
        {
            var car = cars[i];

            _console.WriteLine(
                $"{i + 1}. {car.Brand} {car.Model} " +
                $"| {car.PlateNumber}");

            _console.WriteLine(
                $"   Category: {car.Category} | " +
                $"Year: {car.Year}");

            _console.WriteLine(
                $"   Base daily rate: " +
                $"{car.DailyRate:F2} lei");

            _console.WriteLine(
                $"   Duration: {car.RentalDays} days | " +
                $"Estimated total: {car.TotalPrice:F2} lei");
        }
    }

    public void ShowMessage(string message)
    {
        _console.WriteLine(message);
    }

    private DateTimeOffset ReadDate(string prompt)
    {
        _console.Write(prompt);

        string input = _console.ReadLine()
            ?? throw new OperationCanceledException();

        if (!DateTimeOffset.TryParseExact(
            input.Trim(),
            DateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var result))
        {
            throw new ArgumentException(
                "Invalid date format.");
        }

        return result;
    }
}
