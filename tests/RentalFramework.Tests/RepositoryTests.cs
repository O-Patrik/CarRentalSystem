using RentalFramework.Core.Repositories;
using Xunit;

namespace RentalFramework.Tests;

public class RepositoryTests
{
    private record TestEntity(int Id, string Name);

    [Fact]
    public void Add_ShouldStoreEntity()
    {
        var repository =
            new InMemoryRepository<TestEntity, int>(e => e.Id);

        repository.Add(new TestEntity(1, "Test"));

        Assert.NotNull(repository.FindById(1));
        Assert.Single(repository.GetAll());
    }

    [Fact]
    public void Add_DuplicateId_ShouldThrowException()
    {
        var repository =
            new InMemoryRepository<TestEntity, int>(e => e.Id);

        repository.Add(new TestEntity(1, "First"));

        Assert.Throws<InvalidOperationException>(() =>
            repository.Add(new TestEntity(1, "Second")));
    }

    [Fact]
    public void Remove_ShouldDeleteEntity()
    {
        var repository =
            new InMemoryRepository<TestEntity, int>(e => e.Id);

        repository.Add(new TestEntity(1, "Test"));

        Assert.True(repository.Remove(1));
        Assert.Null(repository.FindById(1));
    }
}
