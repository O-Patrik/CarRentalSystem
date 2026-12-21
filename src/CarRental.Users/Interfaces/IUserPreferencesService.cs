using CarRental.Users.Models;

namespace CarRental.Users.Interfaces;

public interface IUserPreferencesService
{
    UserPreferences GetCurrent();

    void SaveCurrent(UserPreferences preferences);

    void ResetCurrent();
}
