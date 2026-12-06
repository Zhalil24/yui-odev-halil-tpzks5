using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface IAccountRepository : IRepository<Account>
{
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
}
