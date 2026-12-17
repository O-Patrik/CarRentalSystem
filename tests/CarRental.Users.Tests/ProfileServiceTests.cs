using CarRental.Shared.Configuration;
using CarRental.Shared.Contracts;
using CarRental.Shared.Enums;
using CarRental.Users.Models;
using CarRental.Users.Repositories;
using CarRental.Users.Services;
using Microsoft.Extensions.Logging.Abstractions;
using RentalFramework.Core.Abstractions;
using Xunit;
namespace CarRental.Users.Tests;
public class ProfileServiceTests
{
private sealed class Session : ICurrentUser
{
public Guid? UserId { get; set; }
public UserRole? Role { get; set; }
public bool IsAuthenticated => UserId.HasValue;
}
private sealed class MemoryFile : IFileStorage
{
public string? Data { get; set; }
public bool Exists(string path) => Data is not null;
public string? ReadAllText(string path) => Data;
public void WriteAllText(string path, string content) => Data = content;
}
private const string OldPassword = "TestOriginal123!";
private const string NewPassword = "TestChanged123!";
private readonly UserRepository _users = new();
private readonly Session _session = new();
private readonly PasswordHasher _hasher = new();
private readonly ProfileService _service;
private readonly User _user;
public ProfileServiceTests()
{
_user = new User(Guid.NewGuid(), "client1", _hasher.Hash(OldPassword),
UserRole.Client);
_users.Add(_user);
_session.UserId = _user.Id;
_session.Role = _user.Role;
_service = new ProfileService(_users, _hasher, _session,
NullLogger<ProfileService>.Instance);
}
[Fact]
public void GetMyProfile_UsesSessionIdentity()
{
_users.Add(new User(Guid.NewGuid(), "client2", "test-hash", UserRole.Client));
var profile = _service.GetMyProfile();
Assert.Equal(_user.Id, profile.Id);
Assert.Equal("client1", profile.Username);
Assert.Equal(UserRole.Client, profile.Role);
}
[Fact]
public void Guest_CannotReadOrModifyProfile()
{
_session.UserId = null;
_session.Role = null;
Assert.Throws<UnauthorizedAccessException>(() => _service.GetMyProfile());
Assert.Throws<UnauthorizedAccessException>(() =>
_service.ChangePassword(OldPassword, NewPassword));
}
[Fact]
public void RoleMismatch_IsRejected()
{
_session.Role = UserRole.Administrator;
Assert.Throws<UnauthorizedAccessException>(() => _service.GetMyProfile());
}
[Fact]
public void UnknownSession_IsRejected()
{
_session.UserId = Guid.NewGuid();
Assert.Throws<UnauthorizedAccessException>(() => _service.GetMyProfile());
}
[Fact]
public void IncorrectCurrentPassword_IsRejected()
{
Assert.Throws<UnauthorizedAccessException>(() =>
_service.ChangePassword("WrongPassword123!", NewPassword));
Assert.Equal(_user.PasswordHash, _users.FindById(_user.Id)!.PasswordHash);
}
[Theory]
[InlineData("short")]
[InlineData(" ")]
[InlineData(OldPassword)]
public void InvalidNewPassword_IsRejected(string password)
{
Assert.Throws<ArgumentException>(() =>
_service.ChangePassword(OldPassword, password));
Assert.Equal(_user.PasswordHash, _users.FindById(_user.Id)!.PasswordHash);
}
[Fact]
public void PasswordChange_UpdatesOnlyCurrentUser()
{
var other = new User(Guid.NewGuid(), "client2", "test-hash", UserRole.Client);
_users.Add(other);
_service.ChangePassword(OldPassword, NewPassword);
var updated = _users.FindById(_user.Id)!;
Assert.True(_hasher.Verify(NewPassword, updated.PasswordHash));
Assert.False(_hasher.Verify(OldPassword, updated.PasswordHash));
Assert.Equal(other.PasswordHash, _users.FindById(other.Id)!.PasswordHash);
Assert.Equal(_user.Role, updated.Role);
}
[Fact]
public void ChangedPassword_SurvivesJsonReload()
{
var file = new MemoryFile();
var options = new StorageOptions();
var repo = new JsonUserRepository(file, options,
NullLogger<JsonUserRepository>.Instance);
repo.Add(_user);
var profile = new ProfileService(repo, _hasher, _session,
NullLogger<ProfileService>.Instance);
profile.ChangePassword(OldPassword, NewPassword);
var reloaded = new JsonUserRepository(file, options,
NullLogger<JsonUserRepository>.Instance);
var hash = reloaded.FindById(_user.Id)!.PasswordHash;
Assert.True(_hasher.Verify(NewPassword, hash));
Assert.False(_hasher.Verify(OldPassword, hash));
}
}
