using CarRental.Shared.Contracts;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.Rentals.Views;

public sealed class RentalHistoryView : IView<IReadOnlyList<RentalHistoryEntry>>
{
    private readonly IConsoleService _console;
    public RentalHistoryView(IConsoleService console) => _console = console;

    public void Render(IReadOnlyList<RentalHistoryEntry> entries)
    {
        _console.WriteLine("MY RENTAL HISTORY");
        if (entries.Count == 0)
            _console.WriteLine("No rental history.");
        foreach (var entry in entries)
        {
            _console.WriteLine($"{entry.PlateNumber} | {entry.Status}");
            _console.WriteLine($"{entry.StartDate:yyyy-MM-dd HH:mm zzz} - {entry.EndDate:yyyy-MM-dd HH:mm zzz}");
            var cost = entry.FinalCost.HasValue ? $"{entry.FinalCost.Value:F2} RON" : "Pending";
            _console.WriteLine($"Final cost: {cost}");
        }
    }
}
