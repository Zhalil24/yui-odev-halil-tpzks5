using YuiHalil.Dto.Transactions;

namespace YuiHalil.Bll.Services.Interfaces;

public interface ITransactionService
{
    Task<TransactionResponse> DepositAsync(long accountId, CashOperationRequest request, CancellationToken ct);
    Task<TransactionResponse> WithdrawAsync(long accountId, CashOperationRequest request, CancellationToken ct);
    Task<TransactionResponse> TransferAsync(TransferRequest request, CancellationToken ct);
    Task<TransactionResponse> GetByIdAsync(long id, CancellationToken ct);
}
