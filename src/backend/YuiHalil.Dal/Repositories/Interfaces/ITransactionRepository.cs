using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<long> GetNextTransactionSequenceAsync(CancellationToken ct);
}
