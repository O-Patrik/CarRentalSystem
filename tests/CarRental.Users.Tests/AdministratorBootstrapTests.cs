using CarRental.Shared.Enums;
using CarRental.Users.Models;
using CarRental.Users.Repositories;
using CarRental.Users.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Users.Tests;

public class AdministratorBootstrapTests
{
    private readonly UserRepository _repository = new();

    private readonly PasswordHasher _hasher = new();

    private readonly CurrentUser _session = new();

    private readonly AdministratorBootstrapService _service;

    private const string Password = "TestPassword123!";

    public AdministratorBootstrapTests()
    {
        _service = new AdministratorBootstrapService(
            _repository,
            _hasher,
            _session,
            NullLogger<AdministratorBootstrapService>.Instance);
    }

    [Fact]
    public void Create_ValidData_CreatesAdministrator()
    {
        var result = _service.CreateInitialAdministrator(
            "admin", Password);

        Assert.Equal(
            AdministratorSetupResult.Success, result);

        var user = Assert.Single(_repository.GetAll());

        Assert.Equal(UserRole.Administrator, user.Role);

        Assert.NotEqual(Password, user.PasswordHash);

        Assert.True(
            _hasher.Verify(Password, user.PasswordHash));
    }

    [Fact]
    public void Create_SecondAdministrator_IsRejected()
    {
        _service.CreateInitialAdministrator(
            "admin", Password);

        var result = _service.CreateInitialAdministrator(
            "admin2", Password);

        Assert.Equal(
            AdministratorSetupResult.AdministratorAlreadyExists,
            result);

        Assert.Single(_repository.GetAll());
    }

    [Fact]
    public void Create_InvalidUsername_IsRejected()
    {
        var result = _service.CreateInitialAdministrator(
            "a!", Password);

        Assert.Equal(
            AdministratorSetupResult.InvalidUsername, result);

        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void Create_InvalidPassword_IsRejected()
    {
        var result = _service.CreateInitialAdministrator(
            "admin", "123");

        Assert.Equal(
            AdministratorSetupResult.InvalidPassword, result);

        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void Create_ExistingUsername_IsRejected()
    {
        _repository.Add(new User(
            Guid.NewGuid(),
            "admin",
            _hasher.Hash(Password),
            UserRole.Client));

        var result = _service.CreateInitialAdministrator(
            "ADMIN", Password);

        Assert.Equal(
            AdministratorSetupResult.UsernameAlreadyExists,
            result);

        Assert.Single(_repository.GetAll());
    }

    [Fact]
    public void Create_AuthenticatedUser_IsRejected()
    {
        _repository.Add(new User(
            Guid.NewGuid(),
            "client",
            _hasher.Hash(Password),
            UserRole.Client));

        var authentication = new AuthenticationService(
            _repository,
            _hasher,
            _session,
            NullLogger<AuthenticationService>.Instance);

        Assert.True(authentication.Login("client", Password));

        var result = _service.CreateInitialAdministrator(
            "admin", Password);

        Assert.Equal(
            AdministratorSetupResult.AlreadyAuthenticated,
            result);

        Assert.Single(_repository.GetAll());
    }
}
