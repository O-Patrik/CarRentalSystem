using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using Microsoft.Extensions.Logging;

namespace CarRental.Users.Services;

public sealed class AdministratorBootstrapService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher _hasher;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<AdministratorBootstrapService> _logger;

    public AdministratorBootstrapService(
        IUserRepository repository,
        IPasswordHasher hasher,
        ICurrentUser currentUser,
        ILogger<AdministratorBootstrapService> logger)
    {
        _repository = repository;
        _hasher = hasher;
        _currentUser = currentUser;
        _logger = logger;
    }

    public AdministratorSetupResult CreateInitialAdministrator(
        string username,
        string password)
    {
        if (_currentUser.IsAuthenticated)
            return AdministratorSetupResult.AlreadyAuthenticated;

        if (_repository.GetAll().Any(
            user => user.Role == UserRole.Administrator))
        {
            return AdministratorSetupResult.AdministratorAlreadyExists;
        }

        username = username?.Trim() ?? "";

        if (username.Length < 3 ||
            username.Length > 32 ||
            !username.All(c =>
                char.IsAsciiLetterOrDigit(c) || c == '_'))
        {
            return AdministratorSetupResult.InvalidUsername;
        }

        if (string.IsNullOrWhiteSpace(password) ||
            password.Length < 12 ||
            password.Length > 128)
        {
            return AdministratorSetupResult.InvalidPassword;
        }

        if (_repository.FindByUsername(username) is not null)
        {
            return AdministratorSetupResult.UsernameAlreadyExists;
        }

        var administrator = new User(
            Guid.NewGuid(),
            username,
            _hasher.Hash(password),
            UserRole.Administrator);

        _repository.Add(administrator);

        _logger.LogInformation(
            "Initial administrator {UserId} created.",
            administrator.Id);

        return AdministratorSetupResult.Success;
    }
}
