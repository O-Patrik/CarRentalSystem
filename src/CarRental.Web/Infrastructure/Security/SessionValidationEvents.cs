using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using CarRental.Users.Interfaces;

namespace CarRental.Web.Infrastructure.Security;

public sealed class SessionValidationEvents
    : CookieAuthenticationEvents
{
    private readonly IUserRepository _users;

    private readonly ILogger<SessionValidationEvents> _logger;

    public SessionValidationEvents(
        IUserRepository users,
        ILogger<SessionValidationEvents> logger)
    {
        _users = users;
        _logger = logger;
    }

    public override async Task ValidatePrincipal(
        CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;

        var identifier = principal?.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(identifier, out var userId) ||
            userId == Guid.Empty)
        {
            await RejectAsync(context);
            return;
        }

        var user = _users.FindById(userId);

        if (user is null)
        {
            await RejectAsync(context);
            return;
        }

        var username = principal?.FindFirstValue(
            ClaimTypes.Name);

        var role = principal?.FindFirstValue(
            ClaimTypes.Role);

        var fingerprint = principal?.FindFirstValue(
            SessionFingerprint.ClaimType);

        if (!string.Equals(
                username,
                user.Username,
                StringComparison.Ordinal) ||
            !string.Equals(
                role,
                user.Role.ToString(),
                StringComparison.Ordinal) ||
            !SessionFingerprint.Matches(
                fingerprint,
                user.PasswordHash))
        {
            await RejectAsync(context);
        }
    }

    private async Task RejectAsync(
        CookieValidatePrincipalContext context)
    {
        _logger.LogWarning(
            "Authentication session rejected during validation.");

        context.RejectPrincipal();

        await context.HttpContext.SignOutAsync(
            context.Scheme.Name);
    }
}
