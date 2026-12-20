using EquipmentRental.Demo.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace EquipmentRental.Demo.Views;

public sealed class EquipmentView :
    IView<IReadOnlyList<EquipmentSummary>>
{
    private readonly IConsoleService _console;

    public EquipmentView(IConsoleService console)
    {
        _console = console;
    }

    public void Render(
        IReadOnlyList<EquipmentSummary> equipment)
    {
        _console.WriteLine("\n=== EQUIPMENT INVENTORY ===");

        if (equipment.Count == 0)
        {
            _console.WriteLine("No equipment found.");
            return;
        }

        for (int i = 0; i < equipment.Count; i++)
        {
            var item = equipment[i];

            string status = item.IsRented
                ? "RENTED"
                : "AVAILABLE";

            _console.WriteLine(
                $"{i + 1}. {item.Name} | " +
                $"{item.Category} | " +
                $"{item.DailyRate:F2} RON/day | {status}");
        }
    }

    public Guid? Select(
        IReadOnlyList<EquipmentSummary> equipment)
    {
        Render(equipment);

        if (equipment.Count == 0)
            return null;

        _console.Write("Select equipment (0 to cancel): ");

        if (!int.TryParse(_console.ReadLine(), out int index))
            return null;

        if (index < 1 || index > equipment.Count)
            return null;

        return equipment[index - 1].Id;
    }

    public int? ReadDays()
    {
        _console.Write("Rental duration (1-30 days): ");

        if (int.TryParse(_console.ReadLine(), out int days)
            && days >= 1 && days <= 30)
        {
            return days;
        }

        _console.WriteLine("Invalid duration.");

        return null;
    }

    public void RenderReceipt(EquipmentRentalReceipt receipt)
    {
        _console.WriteLine("\n=== RENTAL RECEIPT ===");
        _console.WriteLine($"Equipment: {receipt.EquipmentName}");
        _console.WriteLine($"Days: {receipt.Days}");
        _console.WriteLine($"Total: {receipt.TotalPrice:F2} RON");
    }

    public void ShowMessage(string message)
    {
        _console.WriteLine(message);
    }
}
