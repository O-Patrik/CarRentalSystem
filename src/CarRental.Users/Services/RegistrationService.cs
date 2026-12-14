using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using Microsoft.Extensions.Logging;

namespace CarRental.Users.Services;

public sealed class RegistrationService
    : IRegistrationService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher _hasher;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<RegistrationService> _logger;

    public RegistrationService(
        IUserRepository repository,
        IPasswordHasher hasher,
        ICurrentUser currentUser,
        ILogger<RegistrationService> logger)
    {
        _repository = repository;
        _hasher = hasher;
        _currentUser = currentUser;
        _logger = logger;
    }

    public RegistrationResult Register(
        string username,
        string password)
    {
        if (_currentUser.IsAuthenticated)
            return RegistrationResult.AlreadyAuthenticated;

        username = username?.Trim() ?? "";

        if (username.Length < 3 ||
            username.Length > 32 ||
            !username.All(c =>
                char.IsAsciiLetterOrDigit(c) || c == '_'))
        {
            return RegistrationResult.InvalidUsername;
        }

        if (string.IsNullOrWhiteSpace(password) ||
            password.Length < 12 ||
            password.Length > 128)
        {
            return RegistrationResult.InvalidPassword;
        }

        if (_repository.FindByUsername(username) is not null)
        {
            return RegistrationResult.UsernameAlreadyExists;
        }

        var user = new User(
            Guid.NewGuid(),
            username,
            _hasher.Hash(password),
            UserRole.Client);

        _repository.Add(user);

        _logger.LogInformation(
            "Client account {UserId} registered.",
            user.Id);

        return RegistrationResult.Success;
    }
}
