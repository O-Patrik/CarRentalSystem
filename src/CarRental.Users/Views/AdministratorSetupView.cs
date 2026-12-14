using CarRental.Users.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.Users.Views;

public sealed class AdministratorSetupView
    : IView<AdministratorSetupResult>
{
    private readonly IConsoleService _console;

    public AdministratorSetupView(IConsoleService console)
    {
        _console = console;
    }

    public (string Username, string Password,
        string Confirmation)? ReadData()
    {
        _console.WriteLine("");
        _console.WriteLine("=== INITIAL ADMINISTRATOR SETUP ===");

        _console.Write("Administrator username: ");

        string? username = _console.ReadLine();

        if (username is null)
            return null;

        _console.Write("Password: ");
        string password = _console.ReadSecret();

        _console.Write("Confirm password: ");
        string confirmation = _console.ReadSecret();

        return (username, password, confirmation);
    }

    public void Render(AdministratorSetupResult result)
    {
        string message = result switch
        {
            AdministratorSetupResult.Success =>
                "Administrator created successfully.",

            AdministratorSetupResult.InvalidUsername =>
                "Invalid username.",

            AdministratorSetupResult.InvalidPassword =>
                "Password must contain 12-128 characters.",

            AdministratorSetupResult.UsernameAlreadyExists =>
                "Username already exists.",

            AdministratorSetupResult.AdministratorAlreadyExists =>
                "An administrator already exists.",

            AdministratorSetupResult.AlreadyAuthenticated =>
                "An active session exists.",

            AdministratorSetupResult.PasswordMismatch =>
                "Passwords do not match.",

            _ => "Administrator setup failed."
        };

        _console.WriteLine(message);
    }
}
