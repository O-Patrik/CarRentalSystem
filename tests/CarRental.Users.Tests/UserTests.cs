using CarRental.Users.Models;
using CarRental.Shared.Enums;
using Xunit;

namespace CarRental.Users.Tests;

public class UserTests
{
    [Fact]
    public void Constructor_ValidData_CreatesUser()
    {
        var id = Guid.NewGuid();

        var user = new User(
            id,
            "vlad",
            "test-hash",
            UserRole.Client);

        Assert.Equal(id, user.Id);
        Assert.Equal("vlad", user.Username);
        Assert.Equal(UserRole.Client, user.Role);
    }

    [Fact]
    public void Constructor_EmptyUsername_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new User(
                Guid.NewGuid(),
                "",
                "test-hash",
                UserRole.Client));
    }

    [Fact]
    public void Constructor_EmptyId_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new User(
                Guid.Empty,
                "vlad",
                "test-hash",
                UserRole.Client));
    }

    [Fact]
    public void ChangePasswordHash_UpdatesHash()
    {
        var user = new User(
            Guid.NewGuid(),
            "vlad",
            "old-hash",
            UserRole.Client);

        user.ChangePasswordHash("new-hash");

        Assert.Equal("new-hash", user.PasswordHash);
    }
}
