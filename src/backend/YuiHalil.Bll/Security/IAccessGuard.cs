namespace YuiHalil.Bll.Security;

/// <summary>Resource based authorization: admins can access everything, customers only their own data.</summary>
public interface IAccessGuard
{
    void EnsureCanAccessCustomer(long customerId);
    Task EnsureCanAccessAccountAsync(long accountId, CancellationToken ct);
    /// <summary>A customer can access a transaction when one of its accounts is the sender or the receiver.</summary>
    Task EnsureCanAccessTransactionAsync(long? sourceAccountId, long? targetAccountId, CancellationToken ct);
}
