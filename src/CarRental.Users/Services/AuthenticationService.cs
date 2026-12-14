using CarRental.Shared.Contracts;
using CarRental.Users.Interfaces;
using Microsoft.Extensions.Logging;

namespace CarRental.Users.Services;

public sealed class AuthenticationService
    : IAuthenticationService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly CurrentUser _currentUser;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        IUserRepository repository,
        IPasswordHasher passwordHasher,
        CurrentUser currentUser,
        ILogger<AuthenticationService> logger)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _currentUser = currentUser;
        _logger = logger;
    }

    public bool Login(string username, string password)
    {
        if (_currentUser.IsAuthenticated)
        {
            _logger.LogWarning(
                "Login rejected: session already active.");

            return false;
        }

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrEmpty(password))
        {
            _logger.LogWarning("Invalid login input.");

            return false;
        }

        var user = _repository.FindByUsername(username);

        if (user is null ||
            !_passwordHasher.Verify(
                password,
                user.PasswordHash))
        {
            _logger.LogWarning("Authentication failed.");

            return false;
        }

        _currentUser.SignIn(user);

        _logger.LogInformation(
            "User {UserId} authenticated with role {Role}.",
            user.Id,
            user.Role);

        return true;
    }

    public void Logout()
    {
        if (!_currentUser.IsAuthenticated)
            return;

        _logger.LogInformation(
            "User {UserId} logged out.",
            _currentUser.UserId);

        _currentUser.SignOut();
    }
}
