using YuiHalil.Entity.Entities;

namespace YuiHalil.Bll.Security;

/// <summary>Resource based authorization: admins can access everything, customers only their own data.</summary>
public interface IAccessGuard
{
    void EnsureCanAccessCustomer(long customerId);
    Task EnsureCanAccessAccountAsync(long accountId, CancellationToken ct);
    Task EnsureCanAccessTransactionAsync(Transaction transaction, CancellationToken ct);
}
