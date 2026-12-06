using YuiHalil.Dto.Transactions;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;

namespace YuiHalil.Bll.Services.Interfaces;

public interface ITransactionService
{
    Task<TransactionResponse> DepositAsync(long accountId, CashOperationRequest request, CancellationToken ct);
    Task<TransactionResponse> WithdrawAsync(long accountId, CashOperationRequest request, CancellationToken ct);
    Task<TransactionResponse> TransferAsync(TransferRequest request, CancellationToken ct);
    Task<TransactionDetailResponse> GetByIdAsync(long id, CancellationToken ct);
    Task<PagedResult<AccountTransactionResponse>> GetAccountHistoryAsync(long accountId, TransactionHistoryQuery query, CancellationToken ct);
}
