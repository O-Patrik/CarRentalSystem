using CarRental.Users.Models;
using RentalFramework.Core.Repositories;

namespace CarRental.Users.Interfaces;

public interface IUserRepository : IRepository<User, Guid>
{
    User? FindByUsername(string username);
}
