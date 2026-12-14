namespace RentalFramework.Core.Repositories;

public interface IRepository<TEntity, TKey>
    where TEntity : class
    where TKey : notnull
{
    IReadOnlyList<TEntity> GetAll();

    TEntity? FindById(TKey id);

    void Add(TEntity entity);

    void Update(TEntity entity);

    bool Remove(TKey id);
}
