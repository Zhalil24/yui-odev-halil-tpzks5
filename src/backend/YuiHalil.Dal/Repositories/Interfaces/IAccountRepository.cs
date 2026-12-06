using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface IAccountRepository : IRepository<Account>
{
    Task<bool> ExistsAsync(long id, CancellationToken ct);

    /// <summary>Owner of the account, or null when the account does not exist.</summary>
    Task<long?> GetCustomerIdAsync(long accountId, CancellationToken ct);

    Task<IReadOnlyList<Account>> GetByCustomerIdAsync(long customerId, CancellationToken ct);
    Task<long> GetNextAccountSequenceAsync(CancellationToken ct);

    /// <summary>
    /// Atomically adds <paramref name="amount"/> to an active account.
    /// Returns false when the account does not exist or is not active.
    /// </summary>
    Task<bool> TryCreditAsync(long accountId, decimal amount, DateTime updatedAt, CancellationToken ct);

    /// <summary>
    /// Atomically subtracts <paramref name="amount"/> from an active account with enough balance.
    /// Returns false when the account does not exist, is not active or has insufficient balance.
    /// </summary>
    Task<bool> TryDebitAsync(long accountId, decimal amount, DateTime updatedAt, CancellationToken ct);

    /// <summary>
    /// Loads the accounts with <c>SELECT ... FOR UPDATE</c>, always in ascending id order so that two
    /// opposite transfers (A→B and B→A) lock rows in the same order and cannot deadlock.
    /// Must be called inside a database transaction; the locks are held until it ends.
    /// </summary>
    Task<IReadOnlyList<Account>> GetForUpdateAsync(IReadOnlyCollection<long> accountIds, CancellationToken ct);
}
