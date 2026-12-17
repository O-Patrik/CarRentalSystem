using System.Text.Json;
using System.Text.Json.Serialization;
using CarRental.Shared.Configuration;
using CarRental.Shared.Enums;
using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using Microsoft.Extensions.Logging;
using RentalFramework.Core.Abstractions;
namespace CarRental.Users.Repositories;
public sealed class JsonUserRepository : IUserRepository
{
private sealed record StoredUser(
Guid Id, string Username, string PasswordHash,
UserRole Role);
private static readonly JsonSerializerOptions Options = new()
{
WriteIndented = true,
RespectRequiredConstructorParameters = true,
Converters = { new JsonStringEnumConverter(
allowIntegerValues: false) }
};
private readonly IFileStorage _storage;
private readonly ILogger<JsonUserRepository> _logger;
private readonly string _path;
private UserRepository _users;
public bool IsReadOnly { get; private set; }
public JsonUserRepository(IFileStorage storage,
StorageOptions options, ILogger<JsonUserRepository> logger)
{
_storage = storage;
_logger = logger;
_path = Path.Combine(options.JsonDirectory, "users.json");
_users = Load();
}
private UserRepository Load()
{
try
{
var users = new UserRepository();
string? json = _storage.ReadAllText(_path);
if (json is null) return users;
var rows = JsonSerializer.Deserialize<List<StoredUser>>(
json, Options) ?? throw new JsonException("Null users.");
foreach (var row in rows)
{
if (row is null)
throw new JsonException("Null user record.");
users.Add(new User(row.Id, row.Username,
row.PasswordHash, row.Role));
}
_logger.LogInformation("Loaded {Count} users.",
users.GetAll().Count);
return users;
}
catch (Exception ex) when (ex is JsonException or IOException
or UnauthorizedAccessException or ArgumentException
or InvalidOperationException or KeyNotFoundException)
{
IsReadOnly = true;
// Avoid logging JSON contents or password hashes.
_logger.LogError("User storage unavailable ({ErrorType}). " +
"Writes disabled.", ex.GetType().Name);
return new UserRepository();
}
}
private static User Copy(User user) => new(
user.Id, user.Username, user.PasswordHash, user.Role);
private UserRepository Snapshot()
{
if (IsReadOnly)
throw new InvalidOperationException(
"User storage requires recovery before writing.");
var snapshot = new UserRepository();
foreach (var user in _users.GetAll()) snapshot.Add(Copy(user));
return snapshot;
}
private void Save(UserRepository snapshot)
{
var rows = snapshot.GetAll().Select(user => new StoredUser(
user.Id, user.Username, user.PasswordHash, user.Role)).ToList();
try
{
_storage.WriteAllText(_path,
JsonSerializer.Serialize(rows, Options));
_users = snapshot;
}
catch (Exception ex) when (ex is IOException
or UnauthorizedAccessException)
{
_logger.LogError("User storage write failed ({ErrorType}).",
ex.GetType().Name);
throw;
}
}
public IReadOnlyList<User> GetAll() => _users.GetAll()
.Select(Copy).ToList().AsReadOnly();
public User? FindById(Guid id)
{
var user = _users.FindById(id);
return user is null ? null : Copy(user);
}
public User? FindByUsername(string username)
{
var user = _users.FindByUsername(username);
return user is null ? null : Copy(user);
}
public void Add(User user)
{
ArgumentNullException.ThrowIfNull(user);
var snapshot = Snapshot();
snapshot.Add(Copy(user));
Save(snapshot);
}
public void Update(User user)
{
ArgumentNullException.ThrowIfNull(user);
var snapshot = Snapshot();
snapshot.Update(Copy(user));
Save(snapshot);
}
public bool Remove(Guid id)
{
var snapshot = Snapshot();
if (!snapshot.Remove(id)) return false;
Save(snapshot);
return true;
}
}
