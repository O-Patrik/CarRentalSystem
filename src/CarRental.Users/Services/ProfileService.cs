using CarRental.Shared.Contracts;
using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using Microsoft.Extensions.Logging;
namespace CarRental.Users.Services;
public sealed class ProfileService : IProfileService
{
private readonly IUserRepository _users;
private readonly IPasswordHasher _hasher;
private readonly ICurrentUser _session;
private readonly ILogger<ProfileService> _logger;
public ProfileService(IUserRepository users, IPasswordHasher hasher,
ICurrentUser session, ILogger<ProfileService> logger)
{
_users = users;
_hasher = hasher;
_session = session;
_logger = logger;
}
private User RequireUser()
{
if (_session.IsAuthenticated && _session.UserId is Guid id)
{
var user = _users.FindById(id);
if (user is not null && user.Role == _session.Role)
return user;
}
_logger.LogWarning("Unauthorized profile access.");
throw new UnauthorizedAccessException("Login required.");
}
public UserProfile GetMyProfile()
{
var user = RequireUser();
return new UserProfile(user.Id, user.Username, user.Role);
}
public void ChangePassword(string currentPassword, string newPassword)
{
var user = RequireUser();
if (string.IsNullOrEmpty(currentPassword) ||
!_hasher.Verify(currentPassword, user.PasswordHash))
{
_logger.LogWarning("Password change denied for {UserId}.", user.Id);
throw new UnauthorizedAccessException("Incorrect current password.");
}
if (string.IsNullOrWhiteSpace(newPassword) ||
newPassword.Length < 12 || newPassword.Length > 128)
throw new ArgumentException("Password must be 12-128 characters.");
if (currentPassword == newPassword)
throw new ArgumentException("Choose a different password.");
// Copy before saving, so a failed update cannot modify stored state.
var changed = new User(user.Id, user.Username, user.PasswordHash, user.Role);
changed.ChangePasswordHash(_hasher.Hash(newPassword));
_users.Update(changed);
_logger.LogInformation("Password changed for {UserId}.", user.Id);
}
}
