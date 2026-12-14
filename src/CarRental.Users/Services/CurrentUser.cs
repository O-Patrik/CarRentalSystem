using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Users.Models;

namespace CarRental.Users.Services;

public sealed class CurrentUser : ICurrentUser
{
    private User? _user;

    public Guid? UserId => _user?.Id;

    public UserRole? Role => _user?.Role;

    public bool IsAuthenticated => _user is not null;

    internal void SignIn(User user)
    {
        _user = user;
    }

    internal void SignOut()
    {
        _user = null;
    }
}
