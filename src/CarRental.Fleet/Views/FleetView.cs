using CarRental.Fleet.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.Fleet.Views;

public sealed class FleetView
    : IView<IReadOnlyList<CarSummary>>
{
    private readonly IConsoleService _console;

    public FleetView(IConsoleService console)
    {
        _console = console;
    }

    public void Render(IReadOnlyList<CarSummary> cars)
    {
        _console.WriteLine("");
        _console.WriteLine("========== VEHICLE FLEET ==========");

        if (cars.Count == 0)
        {
            _console.WriteLine("No vehicles found.");
            return;
        }

        for (int i = 0; i < cars.Count; i++)
        {
            var car = cars[i];

            _console.WriteLine(
                $"{i + 1}. {car.PlateNumber} | " +
                $"{car.Brand} {car.Model} ({car.Year})");

            _console.WriteLine(
                $"   {car.Category} | " +
                $"{car.DailyRate:F2} lei/day (base) | " +
                $"{car.Kilometers} km | {car.Status}");
        }
    }

    public Guid? SelectCar(IReadOnlyList<CarSummary> cars)
    {
        Render(cars);

        if (cars.Count == 0)
            return null;

        _console.Write("Select car number (0 to cancel): ");

        string? input = _console.ReadLine();

        if (input is null || input.Trim() == "0")
            return null;

        if (!int.TryParse(input, out int index) ||
            index < 1 || index > cars.Count)
        {
            throw new ArgumentException(
                "Invalid vehicle selection.");
        }

        return cars[index - 1].Id;
    }

    public CarForm ReadCarForm(
        IReadOnlyList<string> categories,
        bool includeMileage)
    {
        string plate = ReadText("License plate: ");
        string brand = ReadText("Brand: ");
        string model = ReadText("Model: ");
        int year = ReadInteger("Manufacturing year: ");

        _console.WriteLine(
            $"Categories: {string.Join(", ", categories)}");

        string category = ReadText("Category: ");

        int? kilometers = includeMileage
            ? ReadInteger("Mileage (km): ")
            : null;

        return new CarForm(
            plate, brand, model,
            year, category, kilometers);
    }

    public bool Confirm(string message)
    {
        _console.Write($"{message} (y/n): ");

        return string.Equals(
            _console.ReadLine()?.Trim(),
            "y",
            StringComparison.OrdinalIgnoreCase);
    }

    public void ShowMessage(string message)
    {
        _console.WriteLine(message);
    }

    private string ReadText(string prompt)
    {
        _console.Write(prompt);

        return _console.ReadLine()
            ?? throw new OperationCanceledException();
    }

    private int ReadInteger(string prompt)
    {
        string input = ReadText(prompt);

        if (!int.TryParse(input, out int value))
        {
            throw new ArgumentException(
                "An integer value is required.");
        }

        return value;
    }
}
