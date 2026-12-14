using CarRental.Shared.Contracts;
using CarRental.Users.Controllers;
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

    public MainMenuController(
        ConsoleMenu menu,
        IConsoleService console,
        StartupController startup,
        LoginController login,
        RegisterController register,
        IAuthenticationService authentication,
        ICurrentUser currentUser)
    {
        _menu = menu;
        _console = console;
        _startup = startup;
        _login = login;
        _register = register;
        _authentication = authentication;
        _currentUser = currentUser;
    }

    public void Run()
    {
        _startup.Run();

        var items = new MenuItem[]
        {
            new("1", "Login", _login.Run),
            new("2", "Register", _register.Run),
            new("3", "System information", _startup.Run),
            new("4", "Current session", ShowSession),
            new("5", "Logout", Logout)
        };

        _menu.Run("CAR RENTAL - MAIN MENU", items);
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
