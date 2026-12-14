using RentalFramework.Core.Repositories;
using Xunit;

namespace RentalFramework.Tests;

public class RepositoryUpdateTests
{
    private sealed record Item(int Id, string Name);

    [Fact]
    public void Update_ExistingEntity_ChangesValue()
    {
        var repository =
            new InMemoryRepository<Item, int>(x => x.Id);

        repository.Add(new Item(1, "Original"));
        repository.Update(new Item(1, "Updated"));

        Assert.Equal("Updated",
            repository.FindById(1)?.Name);
    }

    [Fact]
    public void Update_MissingEntity_ThrowsException()
    {
        var repository =
            new InMemoryRepository<Item, int>(x => x.Id);

        Assert.Throws<KeyNotFoundException>(() =>
            repository.Update(new Item(1, "Missing")));
    }

    [Fact]
    public void Remove_MissingEntity_ReturnsFalse()
    {
        var repository =
            new InMemoryRepository<Item, int>(x => x.Id);

        Assert.False(repository.Remove(1));
    }

    [Fact]
    public void GetAll_EmptyRepository_ReturnsEmpty()
    {
        var repository =
            new InMemoryRepository<Item, int>(x => x.Id);

        Assert.Empty(repository.GetAll());
    }
}
