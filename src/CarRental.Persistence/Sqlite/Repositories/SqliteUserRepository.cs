using CarRental.Users.Interfaces;
using CarRental.Users.Models;
using CarRental.Shared.Enums;
using Microsoft.Data.Sqlite;
namespace CarRental.Persistence.Sqlite.Repositories;
public sealed class SqliteUserRepository : IUserRepository
{
 private readonly SqliteConnectionFactory _factory;
 public SqliteUserRepository(SqliteConnectionFactory factory)
 => _factory = factory;
 public IReadOnlyList<User> GetAll() => Query("");
 public User? FindById(Guid id) =>
 Query("WHERE Id = $key", id.ToString("D")).SingleOrDefault();
 public User? FindByUsername(string username) =>
 string.IsNullOrWhiteSpace(username) ? null :
 Query("WHERE Username = $key", username.Trim()).SingleOrDefault();
 private IReadOnlyList<User> Query(string filter, string? key = null)
 {
 using var connection = _factory.OpenConnection();
 using var cmd = connection.CreateCommand();
 cmd.CommandText = "SELECT Id, Username, PasswordHash, Role " +
 "FROM Users " + filter;
 if (key is not null) cmd.Parameters.AddWithValue("$key", key);
 using var reader = cmd.ExecuteReader();
 var users = new List<User>();
 while (reader.Read())
 {
 var roleText = reader.GetString(3);
 if (!Enum.TryParse<UserRole>(roleText, out var role) ||
 !Enum.IsDefined(role) || role.ToString() != roleText)
 throw new InvalidOperationException("Invalid stored role.");
 users.Add(new User(Guid.ParseExact(reader.GetString(0), "D"),
 reader.GetString(1), reader.GetString(2), role));
 }
 return users.AsReadOnly();
 }
public void Add(User entity) => Write(entity, false);
 public void Update(User entity) => Write(entity, true);
 private void Write(User user, bool update)
 {
 ArgumentNullException.ThrowIfNull(user);
 using var connection = _factory.OpenConnection();
 using var cmd = connection.CreateCommand();
 cmd.CommandText = update
 ? "UPDATE Users SET Username=$name, PasswordHash=$hash, " +
 "Role=$role WHERE Id=$id"
 : "INSERT INTO Users (Id,Username,PasswordHash,Role) " +
 "VALUES ($id,$name,$hash,$role)";
 cmd.Parameters.AddWithValue("$id", user.Id.ToString("D"));
 cmd.Parameters.AddWithValue("$name", user.Username);
 cmd.Parameters.AddWithValue("$hash", user.PasswordHash);
 cmd.Parameters.AddWithValue("$role", user.Role.ToString());
 if (Execute(cmd) == 0 && update)
 throw new KeyNotFoundException("User not found.");
 }
 public bool Remove(Guid id)
 {
 using var connection = _factory.OpenConnection();
 using var cmd = connection.CreateCommand();
 cmd.CommandText = "DELETE FROM Users WHERE Id=$id";
 cmd.Parameters.AddWithValue("$id", id.ToString("D"));
 return Execute(cmd) > 0;
 }
 private static int Execute(SqliteCommand cmd)
 {
 try { return cmd.ExecuteNonQuery(); }
 catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
 { throw new InvalidOperationException("Invalid user data.", ex); }
 catch (SqliteException ex)
 { throw new IOException("User storage operation failed.", ex); }
 }
}
