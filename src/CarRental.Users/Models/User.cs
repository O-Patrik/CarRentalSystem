using CarRental.Shared.Enums;

namespace CarRental.Users.Models;

public sealed class User
{
    public Guid Id { get; }

    public string Username { get; }

    public string PasswordHash { get; private set; }

    public UserRole Role { get; }

    public User(
        Guid id,
        string username,
        string passwordHash,
        UserRole role)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid user ID.");

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.");

        if (!Enum.IsDefined(role))
            throw new ArgumentException("Invalid user role.");

        Id = id;
        Username = username.Trim();
        PasswordHash = passwordHash;
        Role = role;
    }

    public void ChangePasswordHash(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Invalid password hash.");

        PasswordHash = newPasswordHash;
    }
}
