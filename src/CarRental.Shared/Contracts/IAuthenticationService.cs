namespace CarRental.Shared.Contracts;

public interface IAuthenticationService
{
    bool Login(string username, string password);

    void Logout();
}
