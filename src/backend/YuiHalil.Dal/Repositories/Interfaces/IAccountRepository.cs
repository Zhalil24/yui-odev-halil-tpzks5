using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface IAccountRepository : IRepository<Account>
{
    Task<IReadOnlyList<Account>> GetByCustomerIdAsync(long customerId, CancellationToken ct);
    Task<long> GetNextAccountSequenceAsync(CancellationToken ct);
}
