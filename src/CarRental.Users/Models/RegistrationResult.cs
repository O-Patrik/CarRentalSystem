namespace CarRental.Users.Models;

public enum RegistrationResult
{
    Success,
    InvalidUsername,
    InvalidPassword,
    UsernameAlreadyExists,
    AlreadyAuthenticated
}
