using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Users.Interfaces;
using CarRental.Users.Models;

namespace CarRental.Users.Services;

public sealed class UserPreferencesService
    : IUserPreferencesService
{
    private readonly IUserPreferencesRepository _repository;
    private readonly ICurrentUser _current;

    public UserPreferencesService(
        IUserPreferencesRepository repository,
        ICurrentUser current)
    {
        _repository = repository;
        _current = current;
    }

    public UserPreferences GetCurrent()
    {
        if (!_current.IsAuthenticated ||
            (_current.Role != UserRole.Client && _current.Role != UserRole.Administrator) ||
            _current.UserId is not Guid id)
        {
            return new UserPreferences();
        }

        return _repository.Get(id);
    }

    public void SaveCurrent(UserPreferences preferences)
    {
        if (!_current.IsAuthenticated ||
            (_current.Role != UserRole.Client && _current.Role != UserRole.Administrator) ||
            _current.UserId is not Guid id ||
            id == Guid.Empty)
        {
            throw new UnauthorizedAccessException();
        }

        if (!preferences.IsValid())
            throw new ArgumentException("Invalid preferences.");

        _repository.Save(id, preferences);
    }

    public void ResetCurrent()
    {
        SaveCurrent(new UserPreferences());
    }
}
