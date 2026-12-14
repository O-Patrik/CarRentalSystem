namespace RentalFramework.Core.Repositories;

public sealed class InMemoryRepository<TEntity, TKey>
    : IRepository<TEntity, TKey>
    where TEntity : class
    where TKey : notnull
{
    private readonly Dictionary<TKey, TEntity> _items = new();

    private readonly Func<TEntity, TKey> _keySelector;

    public InMemoryRepository(Func<TEntity, TKey> keySelector)
    {
        _keySelector = keySelector;
    }

    public IReadOnlyList<TEntity> GetAll()
    {
        return _items.Values.ToList().AsReadOnly();
    }

    public TEntity? FindById(TKey id)
    {
        return _items.TryGetValue(id, out var entity)
            ? entity
            : null;
    }

    public void Add(TEntity entity)
    {
        if (!_items.TryAdd(_keySelector(entity), entity))
        {
            throw new InvalidOperationException(
                "Entity already exists.");
        }
    }

    public void Update(TEntity entity)
    {
        TKey id = _keySelector(entity);

        if (!_items.ContainsKey(id))
        {
            throw new KeyNotFoundException(
                "Entity not found.");
        }

        _items[id] = entity;
    }

    public bool Remove(TKey id)
    {
        return _items.Remove(id);
    }
}
