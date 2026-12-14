using CarRental.App.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.App.Views;

public sealed class StartupView : IView<StartupModel>
{
    private readonly IConsoleService _console;

    public StartupView(IConsoleService console)
    {
        _console = console;
    }

    public void Render(StartupModel model)
    {
        _console.WriteLine(
            "========================================");

        _console.WriteLine(
            $"       {model.ApplicationName}");

        _console.WriteLine(
            "========================================");

        _console.WriteLine($"Version: {model.Version}");

        _console.WriteLine(
            $"Storage: {model.StorageProvider}");

        _console.WriteLine(
            $"Data directory: {model.DataDirectory}");

        _console.WriteLine(
            $"Rental duration: {model.MinRentalDays}-{model.MaxRentalDays} days");

        _console.WriteLine("");

        _console.WriteLine("Architecture initialized.");

        _console.WriteLine("System ready.");
    }
}
