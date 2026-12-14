using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using RentalFramework.Core.Repositories;

namespace CarRental.Users.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly IRepository<User, Guid> _repository =
        new InMemoryRepository<User, Guid>(user => user.Id);

    public IReadOnlyList<User> GetAll()
    {
        return _repository.GetAll();
    }

    public User? FindById(Guid id)
    {
        return _repository.FindById(id);
    }

    public User? FindByUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        return _repository.GetAll()
            .FirstOrDefault(user =>
                string.Equals(
                    user.Username,
                    username.Trim(),
                    StringComparison.OrdinalIgnoreCase));
    }

    public void Add(User user)
    {
        if (FindByUsername(user.Username) is not null)
        {
            throw new InvalidOperationException(
                "Username already exists.");
        }

        _repository.Add(user);
    }

    public void Update(User user)
    {
        var existing = FindByUsername(user.Username);

        if (existing is not null && existing.Id != user.Id)
        {
            throw new InvalidOperationException(
                "Username already exists.");
        }

        _repository.Update(user);
    }

    public bool Remove(Guid id)
    {
        return _repository.Remove(id);
    }
}
