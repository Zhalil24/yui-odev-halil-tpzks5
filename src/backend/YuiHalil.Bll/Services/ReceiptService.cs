using YuiHalil.Bll.Receipts;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;

namespace YuiHalil.Bll.Services;

public sealed class ReceiptService(
    ITransactionRepository transactionRepository,
    IAccessGuard accessGuard) : IReceiptService
{
    public async Task<ReceiptFile> GetReceiptAsync(long transactionId, CancellationToken ct)
    {
        var transaction = await transactionRepository.GetViewAsync(transactionId, ct)
            ?? throw new NotFoundException(ErrorCodes.TransactionNotFound, $"Transaction {transactionId} was not found.");

        await accessGuard.EnsureCanAccessTransactionAsync(transaction.SourceAccountId, transaction.TargetAccountId, ct);

        if (transaction.Status != TransactionStatus.Completed)
        {
            throw new BusinessRuleException(ErrorCodes.ReceiptNotAvailable, "A receipt is only available for completed transactions.");
        }

        return new ReceiptFile(ReceiptDocument.Generate(transaction), $"dekont-{transaction.TransactionNo}.pdf");
    }
}
