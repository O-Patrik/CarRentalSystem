using CarRental.Persistence;
using CarRental.Persistence.Sqlite;
using Microsoft.Extensions.DependencyInjection.Extensions;

using CarRental.Rentals;
using CarRental.Bookings;
using CarRental.Fleet;
using CarRental.Fleet.Services;
using CarRental.Users;
using CarRental.App.Controllers;
using CarRental.App.Models;
using CarRental.App.Views;
using CarRental.Shared.Configuration;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using RentalFramework.Core.Abstractions;
using RentalFramework.Core.Wrappers;
using RentalFramework.Core.MVC;

var builder = Host.CreateApplicationBuilder(
    new HostApplicationBuilderSettings
    {
        Args = args.Where(arg => arg != "--setup-admin").ToArray(),
        ContentRootPath = AppContext.BaseDirectory
    });

// Configuration

var storageOptions = builder.Configuration
    .GetRequiredSection("Storage")
    .Get<StorageOptions>()
    ?? throw new InvalidOperationException(
        "Storage configuration is missing.");

var rentalRules = builder.Configuration
    .GetRequiredSection("RentalRules")
    .Get<RentalRulesOptions>()
    ?? throw new InvalidOperationException(
        "Rental rules configuration is missing.");

// Dependency Injection

builder.Services.AddSingleton(storageOptions);

builder.Services.AddSingleton(rentalRules);

builder.Services.AddSingleton<IConsoleService, ConsoleWrapper>();

builder.Services.AddSingleton<IFileStorage, FileWrapper>();

// MVC

builder.Services.AddTransient<IView<StartupModel>, StartupView>();

builder.Services.AddTransient<StartupController>();

// Application lifecycle

builder.Services.AddUsersModule();

builder.Services.AddTransient<ConsoleMenu>();
builder.Services.AddTransient<MainMenuController>();
var pricingOptions = builder.Configuration
    .GetRequiredSection("Pricing")
    .Get<PricingOptions>()
    ?? throw new InvalidOperationException("Pricing configuration is missing.");

builder.Services.AddSingleton(pricingOptions);
builder.Services.AddSingleton(new CategoryCatalog(pricingOptions));

builder.Services.AddFleetPersistence();

builder.Services.AddRentalsModule();

builder.Services.AddBookingsModule();

var storageProvider =
    builder.Configuration["Storage:Provider"]?
        .Trim().ToUpperInvariant() ?? "JSON";

switch (storageProvider)
{
    case "JSON":
        break;

    case "SQLITE":
        builder.Services.AddSqliteProvider();

        // Temporary JSON user storage until Stage 8.
        builder.Services.RemoveAll<
            CarRental.Users.Interfaces.IUserRepository>();

        builder.Services.AddSingleton<
            CarRental.Users.Interfaces.IUserRepository>(provider =>
                provider.GetRequiredService<
                    CarRental.Users.Repositories.JsonUserRepository>());

        break;

    default:
        throw new InvalidOperationException(
            $"Unsupported storage provider: {storageProvider}");
}

using var host = builder.Build();

var logger = host.Services
    .GetRequiredService<ILoggerFactory>()
    .CreateLogger("CarRental.App");

try
{
    await host.StartAsync();

    if (storageProvider == "SQLITE")
    {
        host.Services
            .GetRequiredService<SqliteDatabaseInitializer>()
            .Initialize();

        logger.LogInformation(
            "SQLite provider initialized. Users remain in JSON.");
    }
    host.Services.GetRequiredService<CarRental.Rentals.Interfaces.IRentalRepository>();
var userStorage = host.Services.GetRequiredService<
CarRental.Users.Interfaces.IUserRepository>();
bool userStorageUnavailable = userStorage is
CarRental.Users.Repositories.JsonUserRepository { IsReadOnly: true };
if (userStorageUnavailable)
{
logger.LogWarning("User storage unavailable. Account writes disabled.");
}
    host.Services.GetRequiredService<CarRental.Fleet.Interfaces.ICarRepository>();

    if (args.Contains("--setup-admin", StringComparer.Ordinal)
&& !userStorageUnavailable)
    {
        var administratorSetup = host.Services
            .GetRequiredService<
                CarRental.Users.Controllers.AdministratorSetupController>();

        administratorSetup.Run();
    }

    var controller = host.Services
        .GetRequiredService<MainMenuController>();

    controller.Run();
}
catch (Exception exception)
{
    logger.LogError(exception, "Application execution failed.");

    Environment.ExitCode = 1;
}
finally
{
    await host.StopAsync();
}
