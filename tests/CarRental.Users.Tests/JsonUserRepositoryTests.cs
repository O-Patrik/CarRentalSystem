using CarRental.Shared.Configuration;
using CarRental.Shared.Enums;
using CarRental.Users.Models;
using CarRental.Users.Repositories;
using CarRental.Users.Services;
using Microsoft.Extensions.Logging.Abstractions;
using RentalFramework.Core.Abstractions;
using RentalFramework.Core.Wrappers;
using Xunit;
namespace CarRental.Users.Tests;
public class JsonUserRepositoryTests
{
private sealed class MemoryFile : IFileStorage
{
public string? Data { get; set; }
public bool Fail { get; set; }
public bool Exists(string path) => Data is not null;
public string? ReadAllText(string path) => Data;
public void WriteAllText(string path, string content)
{
if (Fail) throw new IOException("Test write failure.");
Data = content;
}
}
private readonly MemoryFile _file = new();
private JsonUserRepository Open() => new(_file, new StorageOptions(),
NullLogger<JsonUserRepository>.Instance);
private static User Make(string name = "client1") => new(
Guid.NewGuid(), name, "test-hash", UserRole.Client);
[Fact]
public void MissingFile_StartsEmpty()
{
var repo = Open();
Assert.Empty(repo.GetAll());
Assert.False(repo.IsReadOnly);
}
[Fact]
public void Reload_PreservesIdentityRoleAndPasswordHash()
{
var hasher = new PasswordHasher();
string hash = hasher.Hash("TestPassword123!");
var user = new User(Guid.NewGuid(), "admin1", hash,
UserRole.Administrator);
Open().Add(user);
var saved = Open().FindByUsername("ADMIN1")!;
Assert.Equal(user.Id, saved.Id);
Assert.Equal(UserRole.Administrator, saved.Role);
Assert.Equal(hash, saved.PasswordHash);
Assert.True(hasher.Verify("TestPassword123!", saved.PasswordHash));
Assert.DoesNotContain("TestPassword123!", _file.Data!);
}
[Fact]
public void UpdateAndRemove_Persist()
{
var repo = Open();
var user = Make();
repo.Add(user);
user.ChangePasswordHash("new-test-hash");
repo.Update(user);
var next = Open();
Assert.Equal("new-test-hash", next.FindById(user.Id)!.PasswordHash);
Assert.True(next.Remove(user.Id));
Assert.Empty(Open().GetAll());
}
[Fact]
public void DuplicateUsername_DoesNotOverwrite()
{
var repo = Open();
repo.Add(Make());
string? before = _file.Data;
Assert.Throws<InvalidOperationException>(() => repo.Add(Make("CLIENT1")));
Assert.Equal(before, _file.Data);
Assert.Single(repo.GetAll());
}
[Theory]
[InlineData("{broken")]
[InlineData("null")]
[InlineData("[{}]")]
public void CorruptData_DisablesWrites(string json)
{
_file.Data = json;
var repo = Open();
Assert.True(repo.IsReadOnly);
Assert.Throws<InvalidOperationException>(() => repo.Add(Make()));
Assert.Equal(json, _file.Data);
}
[Fact]
public void FailedWrite_LeavesOldData()
{
var repo = Open();
var user = Make();
repo.Add(user);
string? before = _file.Data;
var edited = repo.FindById(user.Id)!;
edited.ChangePasswordHash("different-hash");
_file.Fail = true;
Assert.Throws<IOException>(() => repo.Update(edited));
Assert.Equal("test-hash", repo.FindById(user.Id)!.PasswordHash);
Assert.Equal(before, _file.Data);
}
[Fact]
public void ReturnedUser_IsIndependentCopy()
{
var repo = Open();
var user = Make();
repo.Add(user);
repo.FindById(user.Id)!.ChangePasswordHash("edited");
Assert.Equal("test-hash", repo.FindById(user.Id)!.PasswordHash);
}
[Fact]
public void RealFile_ReloadsAfterNewRepository()
{
var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
try
{
var options = new StorageOptions { JsonDirectory = path };
var repo = new JsonUserRepository(new FileWrapper(), options,
NullLogger<JsonUserRepository>.Instance);
var user = Make();
repo.Add(user);
var next = new JsonUserRepository(new FileWrapper(), options,
NullLogger<JsonUserRepository>.Instance);
Assert.Equal(user.Id, next.FindByUsername(user.Username)!.Id);
}
finally
{
if (Directory.Exists(path)) Directory.Delete(path, true);
}
}
}
