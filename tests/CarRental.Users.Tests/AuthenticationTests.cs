using CarRental.Shared.Enums;
using CarRental.Users.Models;
using CarRental.Users.Repositories;
using CarRental.Users.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CarRental.Users.Tests;

public class AuthenticationTests
{
    private readonly UserRepository _repository = new();

    private readonly PasswordHasher _hasher = new();

    private readonly CurrentUser _session = new();

    private readonly AuthenticationService _authentication;

    public AuthenticationTests()
    {
        _authentication = new AuthenticationService(
            _repository,
            _hasher,
            _session,
            NullLogger<AuthenticationService>.Instance);
    }

    private User CreateUser(
        string username = "client",
        UserRole role = UserRole.Client)
    {
        var user = new User(
            Guid.NewGuid(),
            username,
            _hasher.Hash("TestPassword123!"),
            role);

        _repository.Add(user);

        return user;
    }

    [Fact]
    public void Login_ValidCredentials_StartsSession()
    {
        var user = CreateUser();

        bool result = _authentication.Login(
            "client", "TestPassword123!");

        Assert.True(result);
        Assert.True(_session.IsAuthenticated);
        Assert.Equal<Guid?>(user.Id, _session.UserId);
        Assert.Equal<UserRole?>(
            UserRole.Client, _session.Role);
    }

    [Fact]
    public void Login_WrongPassword_RejectsAuthentication()
    {
        CreateUser();

        bool result = _authentication.Login(
            "client", "wrong-password");

        Assert.False(result);
        Assert.False(_session.IsAuthenticated);
    }

    [Fact]
    public void Login_UnknownUser_ReturnsFalse()
    {
        Assert.False(
            _authentication.Login("unknown", "password"));

        Assert.False(_session.IsAuthenticated);
    }

    [Fact]
    public void Login_Administrator_PreservesRole()
    {
        CreateUser("admin", UserRole.Administrator);

        Assert.True(_authentication.Login(
            "admin", "TestPassword123!"));

        Assert.Equal<UserRole?>(
            UserRole.Administrator, _session.Role);
    }

    [Fact]
    public void Logout_ClearsSession()
    {
        CreateUser();

        _authentication.Login(
            "client", "TestPassword123!");

        _authentication.Logout();

        Assert.False(_session.IsAuthenticated);
        Assert.Null(_session.UserId);
        Assert.Null(_session.Role);
    }

    [Fact]
    public void Login_ExistingSession_RejectsSecondLogin()
    {
        var firstUser = CreateUser("first");

        CreateUser("second");

        Assert.True(_authentication.Login(
            "first", "TestPassword123!"));

        Assert.False(_authentication.Login(
            "second", "TestPassword123!"));

        Assert.Equal<Guid?>(
            firstUser.Id, _session.UserId);
    }
}
