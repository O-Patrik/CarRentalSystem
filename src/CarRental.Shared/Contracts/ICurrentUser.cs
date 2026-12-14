using CarRental.Shared.Enums;

namespace CarRental.Shared.Contracts;

public interface ICurrentUser
{
    Guid? UserId { get; }

    UserRole? Role { get; }

    bool IsAuthenticated { get; }
}
