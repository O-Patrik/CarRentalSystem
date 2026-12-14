using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Users.Controllers;
using CarRental.Fleet.Controllers;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.App.Controllers;

public sealed class MainMenuController : IController
{
    private readonly ConsoleMenu _menu;
    private readonly IConsoleService _console;
    private readonly StartupController _startup;
    private readonly LoginController _login;
    private readonly RegisterController _register;
    private readonly IAuthenticationService _authentication;
    private readonly ICurrentUser _currentUser;

    private readonly FleetController _fleet;
    private readonly CarSearchController _search;

    public MainMenuController(
        ConsoleMenu menu,
        IConsoleService console,
        StartupController startup,
        LoginController login,
        RegisterController register,
        IAuthenticationService authentication,
        ICurrentUser currentUser,
        FleetController fleet,
        CarSearchController search)
    {
        _menu = menu;
        _console = console;
        _startup = startup;
        _login = login;
        _register = register;
        _authentication = authentication;
        _currentUser = currentUser;
        _fleet = fleet;
        _search = search;
    }

    public void Run()
    {
        _startup.Run();

        var items = new MenuItem[]
        {
            new("1", "Login", Login),
            new("2", "Register", _register.Run),
            new("3", "System information", _startup.Run),
            new("4", "Current session", ShowSession),
            new("5", "Logout", Logout),
            new("6", "Vehicle features", OpenVehicleFeatures)
        };

        _menu.Run("CAR RENTAL - MAIN MENU", items);
    }

    private void Login()
    {
        if (_currentUser.IsAuthenticated)
        {
            _console.WriteLine(
                "You are already authenticated.");

            return;
        }

        _login.Run();

        if (_currentUser.IsAuthenticated)
            OpenVehicleFeatures();
    }

    private void OpenVehicleFeatures()
    {
        if (!_currentUser.IsAuthenticated)
        {
            _console.WriteLine("Login required.");
            return;
        }

        switch (_currentUser.Role)
        {
            case UserRole.Administrator:
                _fleet.Run();
                break;

            case UserRole.Client:
                _search.Run();
                break;

            default:
                _console.WriteLine("Unknown user role.");
                break;
        }
    }

    private void ShowSession()
    {
        if (!_currentUser.IsAuthenticated)
        {
            _console.WriteLine("Not authenticated.");
            return;
        }

        _console.WriteLine(
            $"User ID: {_currentUser.UserId}");

        _console.WriteLine(
            $"Role: {_currentUser.Role}");
    }

    private void Logout()
    {
        if (!_currentUser.IsAuthenticated)
        {
            _console.WriteLine("No active session.");
            return;
        }

        _authentication.Logout();

        _console.WriteLine("Logged out successfully.");
    }
}
