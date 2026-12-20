using CarRental.Persistence.Sqlite;
using CarRental.Persistence.Sqlite.Repositories;
using CarRental.Shared.Configuration;
using CarRental.Shared.Enums;
using CarRental.Users.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

public sealed class SqliteStage8Tests : IDisposable
{
    private readonly string _dir = Path.Combine(
        Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly SqliteConnectionFactory _factory;
    private readonly SqliteDatabaseInitializer _initializer;
    private readonly SqliteUserRepository _repo;
    public SqliteStage8Tests()
    {
        _factory = new SqliteConnectionFactory(new StorageOptions
        { DatabasePath = Path.Combine(_dir, "test.db") });
        _initializer = new SqliteDatabaseInitializer(_factory,
            NullLogger<SqliteDatabaseInitializer>.Instance);
        _initializer.Initialize();
        _repo = new SqliteUserRepository(_factory);
    }
    private static User NewUser(string name = "client") =>
        new(Guid.NewGuid(), name, "test-hash", UserRole.Client);
    [Fact] public void RoundTrip()
    {
        var u = NewUser(); _repo.Add(u);
        var actual = new SqliteUserRepository(_factory).FindById(u.Id)!;
        Assert.Equal(u.Username, actual.Username);
        Assert.Equal(u.PasswordHash, actual.PasswordHash);
        Assert.Equal(u.Role, actual.Role);
    }
    [Fact] public void LookupIgnoresCaseAndSpaces()
    {
        var u = NewUser(); _repo.Add(u);
        Assert.Equal(u.Id, _repo.FindByUsername(" CLIENT ")!.Id);
    }
    [Fact] public void DuplicateNameRejected()
    {
        _repo.Add(NewUser());
        Assert.Throws<InvalidOperationException>(() => _repo.Add(NewUser("CLIENT")));
    }
    [Fact] public void DuplicateIdRejected()
    {
        var u = NewUser(); _repo.Add(u);
        Assert.Throws<InvalidOperationException>(() => _repo.Add(u));
    }
    [Fact] public void UpdateAndDetachedRead()
    {
        var u = NewUser(); _repo.Add(u);
        u.ChangePasswordHash("new-hash");
        Assert.Equal("test-hash", _repo.FindById(u.Id)!.PasswordHash);
        _repo.Update(u);
        Assert.Equal("new-hash", _repo.FindById(u.Id)!.PasswordHash);
    }
    [Fact] public void MissingUpdateRejected() =>
        Assert.Throws<KeyNotFoundException>(() => _repo.Update(NewUser()));
    [Fact] public void RemoveAndList()
    {
        Assert.Empty(_repo.GetAll());
        var u = NewUser(); _repo.Add(u); _repo.Add(NewUser("other"));
        Assert.Equal(2, _repo.GetAll().Count);
        Assert.True(_repo.Remove(u.Id)); Assert.False(_repo.Remove(u.Id));
        Assert.Null(_repo.FindById(u.Id));
    }
    [Fact] public void ApostropheIsData()
    {
        var u = NewUser("o'neil"); _repo.Add(u);
        Assert.Equal(u.Id, _repo.FindByUsername("o'neil")!.Id);
    }
    [Fact] public void UpgradeAndRepeatInitialization()
    {
        using (var c = _factory.OpenConnection())
        using (var cmd = c.CreateCommand())
        {
            cmd.CommandText = "DROP TABLE Users; PRAGMA user_version=1;";
            cmd.ExecuteNonQuery();
        }
        _initializer.Initialize(); _repo.Add(NewUser());
        _initializer.Initialize(); Assert.Single(_repo.GetAll());
        using var connection = _factory.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";
        Assert.Equal(2L, Convert.ToInt64(command.ExecuteScalar()));
    }
    public void Dispose() => Directory.Delete(_dir, true);
}
