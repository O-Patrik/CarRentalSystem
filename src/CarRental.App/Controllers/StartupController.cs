using CarRental.App.Models;
using CarRental.Shared.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RentalFramework.Core.MVC;

namespace CarRental.App.Controllers;

public sealed class StartupController : IController
{
    private readonly IView<StartupModel> _view;
    private readonly StorageOptions _storage;
    private readonly RentalRulesOptions _rules;
    private readonly IConfiguration _configuration;
    private readonly ILogger<StartupController> _logger;

    public StartupController(
        IView<StartupModel> view,
        StorageOptions storage,
        RentalRulesOptions rules,
        IConfiguration configuration,
        ILogger<StartupController> logger)
    {
        _view = view;
        _storage = storage;
        _rules = rules;
        _configuration = configuration;
        _logger = logger;
    }

    public void Run()
    {
        _logger.LogInformation("Initializing application.");

        var model = new StartupModel(
            _configuration["Application:Name"]
                ?? "Car Rental System",
            _configuration["Application:Version"]
                ?? "0.1.0",
            _storage.Provider,
            _storage.JsonDirectory,
            _rules.MinRentalDays,
            _rules.MaxRentalDays
        );

        _view.Render(model);

        _logger.LogInformation(
            "Application initialized with {Provider} storage.",
            _storage.Provider);
    }
}
