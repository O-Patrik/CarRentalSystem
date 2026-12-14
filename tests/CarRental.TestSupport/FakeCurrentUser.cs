using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;

namespace CarRental.TestSupport;

public sealed class FakeCurrentUser : ICurrentUser
{
    public Guid? UserId { get; private set; }

    public UserRole? Role { get; private set; }

    public bool IsAuthenticated => UserId.HasValue;

    public void SignIn(Guid userId, UserRole role)
    {
        UserId = userId;
        Role = role;
    }

    public void SignOut()
    {
        UserId = null;
        Role = null;
    }
}
