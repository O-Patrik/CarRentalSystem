using CarRental.Users.Models;

namespace CarRental.Users.Interfaces;

public interface IRegistrationService
{
    RegistrationResult Register(
        string username,
        string password);
}
