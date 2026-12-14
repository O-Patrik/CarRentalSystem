using CarRental.Shared.Enums;
using CarRental.Users.Models;
using CarRental.Users.Repositories;
using Xunit;

namespace CarRental.Users.Tests;

public class UserRepositoryTests
{
    private readonly UserRepository _repository = new();

    private static User CreateUser(string username)
    {
        return new User(
            Guid.NewGuid(),
            username,
            "test-hash",
            UserRole.Client);
    }

    [Fact]
    public void Add_ValidUser_StoresUser()
    {
        var user = CreateUser("vlad");

        _repository.Add(user);

        Assert.Equal(user, _repository.FindById(user.Id));
    }

    [Fact]
    public void FindByUsername_IgnoresCase()
    {
        var user = CreateUser("Vlad");

        _repository.Add(user);

        Assert.Equal(
            user,
            _repository.FindByUsername("VLAD"));
    }

    [Fact]
    public void Add_DuplicateUsername_ThrowsException()
    {
        _repository.Add(CreateUser("vlad"));

        Assert.Throws<InvalidOperationException>(() =>
            _repository.Add(CreateUser("VLAD")));
    }

    [Fact]
    public void FindByUsername_UnknownUser_ReturnsNull()
    {
        Assert.Null(
            _repository.FindByUsername("unknown"));
    }
}
