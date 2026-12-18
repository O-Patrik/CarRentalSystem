using System.Globalization;
using CarRental.Rentals.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.Rentals.Views;

public sealed class RentalManagementView
    : IView<IReadOnlyList<RentalManagementSummary>>
{
    private readonly IConsoleService _console;

    public RentalManagementView(
        IConsoleService console)
    {
        _console = console;
    }

    public void Render(
        IReadOnlyList<RentalManagementSummary> rentals)
    {
        _console.WriteLine("");
        _console.WriteLine("=== RENTAL MANAGEMENT ===");

        if (rentals.Count == 0)
        {
            _console.WriteLine("No rentals found.");
            return;
        }

        for (int i = 0; i < rentals.Count; i++)
        {
            var rental = rentals[i];

            _console.WriteLine("");
            _console.WriteLine(
                $"{i + 1}. {rental.PlateNumber} | " +
                $"{rental.Category} | {rental.Status}");

            _console.WriteLine(
                $"Rental ID: {rental.Id}");

            _console.WriteLine(
                $"Client ID: {rental.ClientId}");

            _console.WriteLine(
                $"Period: {rental.StartDate:yyyy-MM-dd HH:mm zzz}" +
                $" - {rental.EndDate:yyyy-MM-dd HH:mm zzz}");

            _console.WriteLine(
                $"Reserved price: {rental.ReservedPrice:F2} RON");

            var finalCost = rental.FinalCost.HasValue
                ? $"{rental.FinalCost.Value:F2} RON"
                : "Pending";

            _console.WriteLine(
                $"Final cost: {finalCost}");

            if (rental.PickupMileage.HasValue)
                _console.WriteLine(
                    $"Pickup mileage: {rental.PickupMileage} km");

            if (rental.ReturnMileage.HasValue)
                _console.WriteLine(
                    $"Return mileage: {rental.ReturnMileage} km");

            if (rental.HasDamage)
                _console.WriteLine(
                    $"Damage cost: {rental.DamageCost:F2} RON");

            if (rental.ClosedAt.HasValue)
                _console.WriteLine(
                    $"Paid at: {rental.ClosedAt:yyyy-MM-dd HH:mm zzz}");
        }
    }

    public RentalManagementSummary? SelectRental(
        IReadOnlyList<RentalManagementSummary> rentals)
    {
        Render(rentals);

        if (rentals.Count == 0)
            return null;

        _console.WriteLine(
            "Select a rental or 0 to return:");

        var input = _console.ReadLine()?.Trim();

        if (input is null || input == "0")
            return null;

        if (!int.TryParse(input, out int index) ||
            index < 1 ||
            index > rentals.Count)
            throw new ArgumentException(
                "Invalid rental selection.");

        return rentals[index - 1];
    }

    public int ReadMileage(string label)
    {
        _console.WriteLine($"{label} (km):");

        var input = _console.ReadLine();

        if (input is null)
            throw new OperationCanceledException();

        if (!int.TryParse(input, out int mileage) ||
            mileage < 0)
            throw new ArgumentException(
                "Invalid mileage.");

        return mileage;
    }

    public decimal ReadAmount(string label)
    {
        _console.WriteLine(
            $"{label} (RON, e.g. 150.50):");

        var input = _console.ReadLine()?.Trim();

        if (input is null)
            throw new OperationCanceledException();

        input = input.Replace(',', '.');

        if (!decimal.TryParse(
                input,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal amount) ||
            amount < 0)
            throw new ArgumentException(
                "Invalid amount.");

        return amount;
    }

    public bool ReadDamage()
    {
        return ReadYesNo(
            "Does the vehicle have damage?");
    }

    public bool Confirm(string message)
    {
        return ReadYesNo(message);
    }

    private bool ReadYesNo(string message)
    {
        _console.WriteLine($"{message} (y/n)");

        var input = _console.ReadLine()?.Trim();

        if (input is null)
            throw new OperationCanceledException();

        if (string.Equals(
            input, "y",
            StringComparison.OrdinalIgnoreCase))
            return true;

        if (string.Equals(
            input, "n",
            StringComparison.OrdinalIgnoreCase))
            return false;

        throw new ArgumentException(
            "Please enter y or n.");
    }

    public void RenderReturnResult(
        RentalReturnResult result)
    {
        _console.WriteLine("");
        _console.WriteLine("=== RETURN SUMMARY ===");

        _console.WriteLine(
            $"Rental ID: {result.RentalId}");

        _console.WriteLine(
            $"Travelled: {result.TravelledKilometers} km");

        _console.WriteLine(
            $"Included: {result.IncludedKilometers} km");

        _console.WriteLine(
            $"Extra: {result.ExtraKilometers} km");

        _console.WriteLine(
            $"Late days: {result.LateDays}");

        _console.WriteLine("------------------------------");

        _console.WriteLine(
            $"Reserved price: {result.ReservedPrice:F2} RON");

        _console.WriteLine(
            $"Extra mileage: {result.ExtraMileageCost:F2} RON");

        _console.WriteLine(
            $"Late penalty: {result.LateReturnCost:F2} RON");

        _console.WriteLine(
            $"Damage cost: {result.DamageCost:F2} RON");

        _console.WriteLine("------------------------------");

        _console.WriteLine(
            $"TOTAL: {result.FinalCost:F2} RON");

        _console.WriteLine(
            "Rental status: Returned");

        _console.WriteLine(
            result.HasDamage
                ? "Vehicle status: InService"
                : "Vehicle status: Available");

        _console.WriteLine(
            "Payment confirmation required.");
    }

    public void RenderPaymentResult(
        RentalPaymentResult result)
    {
        _console.WriteLine("");
        _console.WriteLine("=== PAYMENT CONFIRMED ===");

        _console.WriteLine(
            $"Rental ID: {result.RentalId}");

        _console.WriteLine(
            $"Paid amount: {result.PaidAmount:F2} RON");

        _console.WriteLine(
            $"Paid at: {result.PaidAt:yyyy-MM-dd HH:mm zzz}");

        _console.WriteLine(
            "Rental status: Closed");
    }

    public void ShowMessage(string message)
    {
        _console.WriteLine(message);
    }
}
