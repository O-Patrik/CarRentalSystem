using CarRental.Shared.Contracts;
using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using CarRental.Users.Views;
using RentalFramework.Core.MVC;

namespace CarRental.Users.Controllers;

public sealed class RegisterController : IController
{
    private readonly RegisterView _view;
    private readonly IRegistrationService _registration;
    private readonly ICurrentUser _currentUser;

    public RegisterController(
        RegisterView view,
        IRegistrationService registration,
        ICurrentUser currentUser)
    {
        _view = view;
        _registration = registration;
        _currentUser = currentUser;
    }

    public void Run()
    {
        if (_currentUser.IsAuthenticated)
        {
            _view.Render(new RegisterModel(
                "Log out before registering another account."));

            return;
        }

        var data = _view.ReadRegistrationData();

        if (data is null)
            return;

        var input = data.Value;

        if (input.Password != input.Confirmation)
        {
            _view.Render(new RegisterModel(
                "Passwords do not match."));

            return;
        }

        var result = _registration.Register(
            input.Username,
            input.Password);

        string message = result switch
        {
            RegistrationResult.Success =>
                "Account created successfully.",

            RegistrationResult.InvalidUsername =>
                "Username must contain 3-32 letters, digits or underscores.",

            RegistrationResult.InvalidPassword =>
                "Password must contain 12-128 characters.",

            RegistrationResult.UsernameAlreadyExists =>
                "Username already exists.",

            RegistrationResult.AlreadyAuthenticated =>
                "Log out before registering.",

            _ => "Registration failed."
        };

        _view.Render(new RegisterModel(message));
    }
}
