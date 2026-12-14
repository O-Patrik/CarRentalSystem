using CarRental.Shared.Enums;
using CarRental.Users.Models;
using CarRental.Users.Repositories;
using CarRental.Users.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Users.Tests;

public class RegistrationTests
{
    private readonly UserRepository _repository = new();
    private readonly PasswordHasher _hasher = new();
    private readonly CurrentUser _session = new();
    private readonly RegistrationService _registration;

    private const string Password = "TestPassword123!";

    public RegistrationTests()
    {
        _registration = new RegistrationService(
            _repository,
            _hasher,
            _session,
            NullLogger<RegistrationService>.Instance);
    }

    [Fact]
    public void Register_ValidData_CreatesClient()
    {
        var result = _registration.Register("client", Password);

        Assert.Equal(RegistrationResult.Success, result);

        var user = Assert.Single(_repository.GetAll());

        Assert.Equal(UserRole.Client, user.Role);

        Assert.NotEqual(Password, user.PasswordHash);

        Assert.True(_hasher.Verify(
            Password, user.PasswordHash));
    }

    [Fact]
    public void Register_DuplicateUsername_IsRejected()
    {
        _registration.Register("client", Password);

        var result = _registration.Register("CLIENT", Password);

        Assert.Equal(
            RegistrationResult.UsernameAlreadyExists, result);

        Assert.Single(_repository.GetAll());
    }

    [Fact]
    public void Register_InvalidUsername_IsRejected()
    {
        var result = _registration.Register("a!", Password);

        Assert.Equal(
            RegistrationResult.InvalidUsername, result);

        Assert.Empty(_repository.GetAll());
    }

    [Fact]
    public void Register_ShortPassword_IsRejected()
    {
        var result = _registration.Register("client", "123");

        Assert.Equal(
            RegistrationResult.InvalidPassword, result);
    }

    [Fact]
    public void Register_WhitespacePassword_IsRejected()
    {
        var result = _registration.Register(
            "client", new string(' ', 12));

        Assert.Equal(
            RegistrationResult.InvalidPassword, result);
    }

    [Fact]
    public void Register_LongPassword_IsRejected()
    {
        var result = _registration.Register(
            "client", new string('a', 129));

        Assert.Equal(
            RegistrationResult.InvalidPassword, result);
    }

    [Fact]
    public void Register_ActiveSession_IsRejected()
    {
        _registration.Register("client", Password);

        var authentication = new AuthenticationService(
            _repository,
            _hasher,
            _session,
            NullLogger<AuthenticationService>.Instance);

        Assert.True(authentication.Login("client", Password));

        var result = _registration.Register("second", Password);

        Assert.Equal(
            RegistrationResult.AlreadyAuthenticated, result);

        Assert.Single(_repository.GetAll());
    }

    [Fact]
    public void Register_UsernameIsTrimmed()
    {
        var result = _registration.Register(
            "  client  ", Password);

        Assert.Equal(RegistrationResult.Success, result);

        var user = Assert.Single(_repository.GetAll());

        Assert.Equal("client", user.Username);
    }
}
