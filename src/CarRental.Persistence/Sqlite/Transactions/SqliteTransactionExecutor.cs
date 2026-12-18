using Microsoft.Data.Sqlite;

namespace CarRental.Persistence.Sqlite.Transactions;

public sealed class SqliteTransactionExecutor
{
    private readonly SqliteConnectionFactory _factory;

    public SqliteTransactionExecutor(
        SqliteConnectionFactory factory)
    {
        _factory = factory;
    }

    public TResult Execute<TResult>(
        Func<
            SqliteConnection,
            SqliteTransaction,
            TResult> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        using var connection =
            _factory.OpenConnection();

        using var transaction =
            connection.BeginTransaction();

        var result = operation(
            connection,
            transaction);

        transaction.Commit();

        return result;
    }

    public void Execute(
        Action<
            SqliteConnection,
            SqliteTransaction> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        Execute<object?>((connection, transaction) =>
        {
            operation(connection, transaction);

            return null;
        });
    }
}
