using CarRental.Users.Models;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.MVC;

namespace CarRental.Users.Views;

public sealed class LoginView : IView<LoginModel>
{
    private readonly IConsoleService _console;

    public LoginView(IConsoleService console)
    {
        _console = console;
    }

    public (string Username, string Password)? ReadCredentials()
    {
        _console.WriteLine("");
        _console.WriteLine("========== LOGIN ==========");

        _console.Write("Username: ");

        string? username = _console.ReadLine();

        if (username is null)
            return null;

        _console.Write("Password: ");
        string password = _console.ReadSecret();

        return (username, password);
    }

    public void Render(LoginModel model)
    {
        _console.WriteLine(model.Message);
    }
}
