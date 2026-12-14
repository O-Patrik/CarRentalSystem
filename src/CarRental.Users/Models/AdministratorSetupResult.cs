namespace CarRental.Users.Models;

public enum AdministratorSetupResult
{
    Success,
    InvalidUsername,
    InvalidPassword,
    UsernameAlreadyExists,
    AdministratorAlreadyExists,
    AlreadyAuthenticated,
    PasswordMismatch
}
