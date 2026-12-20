using System.Security.Claims;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;

namespace CarRental.Web.Infrastructure.Security;

public sealed class WebCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public WebCurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal? Principal =>
        _accessor.HttpContext?.User;

    public bool IsAuthenticated =>
        Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId
    {
        get
        {
            if (!IsAuthenticated)
                return null;

            string? value = Principal?.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(value, out Guid id)
                && id != Guid.Empty
                ? id
                : null;
        }
    }

    public UserRole? Role
    {
        get
        {
            if (!IsAuthenticated)
                return null;

            string? value = Principal?.FindFirst(
                ClaimTypes.Role)?.Value;

            if (Enum.TryParse<UserRole>(value, out var role)
                && Enum.IsDefined(role))
            {
                return role;
            }

            return null;
        }
    }
}
