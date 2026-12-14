using CarRental.Users.Services;
using Xunit;

namespace CarRental.Users.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Hash_DoesNotStorePlainPassword()
    {
        string password = "TestPassword123!";

        string hash = _hasher.Hash(password);

        Assert.NotEqual(password, hash);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        string password = "TestPassword123!";

        string hash = _hasher.Hash(password);

        Assert.True(_hasher.Verify(password, hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        string hash = _hasher.Hash("CorrectPassword123!");

        Assert.False(
            _hasher.Verify("WrongPassword", hash));
    }

    [Fact]
    public void Hash_SamePassword_ProducesDifferentHashes()
    {
        string first = _hasher.Hash("TestPassword123!");
        string second = _hasher.Hash("TestPassword123!");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Verify_InvalidHash_ReturnsFalse()
    {
        Assert.False(
            _hasher.Verify("password", "invalid-hash"));
    }
}
