using YuiHalil.Entity.Entities;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface ITransactionRepository : IGenericRepository<Transaction>
{
    Task<long> GetNextTransactionSequenceAsync(CancellationToken ct);

    /// <summary>Transactions where the account is the source or the target, filtered, sorted and paged.</summary>
    Task<PagedResult<Transaction>> GetAccountHistoryAsync(long accountId, TransactionHistoryQuery query, CancellationToken ct);
}
