using CarRental.Reports.Controllers;
using CarRental.Rentals.Controllers;
using CarRental.Bookings.Controllers;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Users.Controllers;
using CarRental.Fleet.Controllers;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;
using Microsoft.Extensions.Logging;
namespace CarRental.App.Controllers;
public sealed class MainMenuController : IController
{
private readonly ConsoleMenu _menu;
private readonly IConsoleService _console;
private readonly StartupController _startup;
private readonly LoginController _login;
private readonly RegisterController _register;
private readonly IAuthenticationService _auth;
private readonly ICurrentUser _session;
private readonly FleetController _fleet;
private readonly CarSearchController _search;
private readonly ProfileController _profile;
    private readonly RentalHistoryController _history;
    private readonly BookingController _booking;
    private readonly RentalManagementController _rentalManagement;
    private readonly ReportController _reports;
private readonly ILogger<MainMenuController> _logger;
public MainMenuController(ConsoleMenu menu, IConsoleService console,
StartupController startup, LoginController login,
RegisterController register, IAuthenticationService authentication,
ICurrentUser currentUser, FleetController fleet,
CarSearchController search, ProfileController profile, RentalHistoryController history, BookingController booking,
    RentalManagementController rentalManagement,
    ReportController reports,
ILogger<MainMenuController> logger)
{
_menu = menu;
_console = console;
_startup = startup;
_login = login;
_register = register;
_auth = authentication;
_session = currentUser;
_fleet = fleet;
_search = search;
_profile = profile;
        _history = history;
        _booking = booking;
        _rentalManagement = rentalManagement;
        _reports = reports;
_logger = logger;
}
public void Run()
{
_startup.Run();
_menu.Run("CAR RENTAL - MAIN MENU", new MenuItem[]
{
new("1", "Login", () => Safe(Login)),
new("2", "Register", () => Safe(_register.Run)),
new("3", "System information", () => Safe(_startup.Run)),
new("4", "Current session", ShowSession),
new("5", "Logout", Logout),
new("6", "Open dashboard", () => Safe(OpenDashboard))
});
if (_session.IsAuthenticated) _auth.Logout();
}
private void Login()
{
if (!_session.IsAuthenticated) _login.Run();
if (_session.IsAuthenticated) OpenDashboard();
}
private void OpenDashboard()
{
if (!_session.IsAuthenticated)
{
_console.WriteLine("Login required.");
return;
}
var role = _session.Role;
MenuItem feature;
string title;
switch (role)
{
case UserRole.Administrator:
title = "ADMINISTRATOR DASHBOARD";
feature = new("1", "Manage fleet", () =>
WithRole(UserRole.Administrator, _fleet.Run));
break;
case UserRole.Client:
title = "CLIENT DASHBOARD";
feature = new("1", "Search vehicles", () =>
WithRole(UserRole.Client, _search.Run));
break;
default:
_console.WriteLine("Unknown role.");
return;
}
var items = new List<MenuItem>
        {
            feature,
            new("2", "My profile", () => Safe(_profile.Run)),
            new("3", "Current session", ShowSession),
            new("4", "Logout (then 0 to return)", Logout)
        };

        if (role == UserRole.Client)
        {
            items.Add(new MenuItem(
                "5",
                "Manage reservations",
                () => WithRole(
                    UserRole.Client, _booking.Run)));
        }

        if (_session.Role == UserRole.Client)
            items.Add(new MenuItem("6", "My rental history",
                () => WithRole(UserRole.Client, _history.Run)));

        if (role == UserRole.Administrator)
        {
            items.Add(new MenuItem(
                "5",
                "Manage rentals",
                () => WithRole(
                    UserRole.Administrator, _rentalManagement.Run)));

            items.Add(new MenuItem(
                "6",
                "Reports and analytics",
                () => WithRole(
                    UserRole.Administrator, _reports.Run)));
        }

        _menu.Run(title, items);
}
private void WithRole(UserRole role, Action action)
{
Safe(() =>
{
if (!_session.IsAuthenticated || _session.Role != role)
throw new UnauthorizedAccessException("Login required.");
action();
});
}
private void ShowSession()
{
if (!_session.IsAuthenticated)
{
_console.WriteLine("Not authenticated.");
return;
}
_console.WriteLine($"User ID: {_session.UserId}");
_console.WriteLine($"Role: {_session.Role}");
}
private void Logout()
{
if (!_session.IsAuthenticated)
{
_console.WriteLine("No active session.");
return;
}
_auth.Logout();
_console.WriteLine("Logged out successfully.");
}
private void Safe(Action action)
{
try { action(); }
catch (Exception ex) when (ex is ArgumentException or
InvalidOperationException or UnauthorizedAccessException or
KeyNotFoundException or IOException)
{
_logger.LogWarning("Menu operation failed: {ErrorType}.",
ex.GetType().Name);
_console.WriteLine("Operation failed: " + ex.Message);
}
}
}
