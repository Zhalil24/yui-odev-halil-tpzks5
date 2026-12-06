using YuiHalil.Entity.Entities;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;
using YuiHalil.Model.Transactions;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface ITransactionRepository : IGenericRepository<Transaction>
{
    Task<long> GetNextTransactionSequenceAsync(CancellationToken ct);

    /// <summary>Transaction with both parties' account numbers and names, or null.</summary>
    Task<TransactionView?> GetViewAsync(long id, CancellationToken ct);

    /// <summary>Transactions where the account is the source or the target, filtered, sorted and paged.</summary>
    Task<PagedResult<TransactionView>> GetAccountHistoryAsync(long accountId, TransactionHistoryQuery query, CancellationToken ct);
}
