using CarRental.Users.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.Users.Views;

public sealed class RegisterView : IView<RegisterModel>
{
    private readonly IConsoleService _console;

    public RegisterView(IConsoleService console)
    {
        _console = console;
    }

    public (string Username, string Password,
        string Confirmation)? ReadRegistrationData()
    {
        _console.WriteLine("");
        _console.WriteLine("======== REGISTER ========");

        _console.Write("Username: ");

        string? username = _console.ReadLine();

        if (username is null)
            return null;

        _console.Write("Password: ");
        string password = _console.ReadSecret();

        _console.Write("Confirm password: ");
        string confirmation = _console.ReadSecret();

        return (username, password, confirmation);
    }

    public void Render(RegisterModel model)
    {
        _console.WriteLine(model.Message);
    }
}
