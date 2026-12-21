using CarRental.Users.Models;

namespace CarRental.Users.Interfaces;

public interface IUserPreferencesRepository
{
    UserPreferences Get(Guid userId);

    void Save(Guid userId, UserPreferences preferences);
}
