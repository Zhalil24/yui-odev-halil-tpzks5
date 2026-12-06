using System.Data;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);

    /// <summary>
    /// Runs <paramref name="action"/> inside a database transaction, saves the tracked changes and commits.
    /// If anything fails the transaction is rolled back and tracked changes are discarded.
    /// </summary>
    Task<T> ExecuteInTransactionAsync<T>(
        Func<Task<T>> action,
        CancellationToken ct,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);
}
