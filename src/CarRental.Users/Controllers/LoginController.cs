using CarRental.Shared.Contracts;
using CarRental.Users.Models;
using CarRental.Users.Views;
using RentalFramework.Core.MVC;

namespace CarRental.Users.Controllers;

public sealed class LoginController : IController
{
    private readonly LoginView _view;
    private readonly IAuthenticationService _authentication;
    private readonly ICurrentUser _currentUser;

    public LoginController(
        LoginView view,
        IAuthenticationService authentication,
        ICurrentUser currentUser)
    {
        _view = view;
        _authentication = authentication;
        _currentUser = currentUser;
    }

    public void Run()
    {
        if (_currentUser.IsAuthenticated)
        {
            _view.Render(new LoginModel(
                "You are already authenticated."));

            return;
        }

        var credentials = _view.ReadCredentials();

        if (credentials is null)
            return;

        bool success = _authentication.Login(
            credentials.Value.Username,
            credentials.Value.Password);

        string message = success
            ? $"Login successful. Role: {_currentUser.Role}"
            : "Invalid username or password.";

        _view.Render(new LoginModel(message));
    }
}
