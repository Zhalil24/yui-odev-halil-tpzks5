using Mapster;
using Microsoft.Extensions.Logging;
using YuiHalil.Bll.Rules;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Dto.Transactions;
using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;
using YuiHalil.Utility.Dates;

namespace YuiHalil.Bll.Services;

public sealed class TransactionService(
    IAccountRepository accountRepository,
    ITransactionRepository transactionRepository,
    IAccessGuard accessGuard,
    IUnitOfWork unitOfWork,
    ILogger<TransactionService> logger) : ITransactionService
{
    private const string TransactionNoPrefix = "TRX";

    public async Task<TransactionResponse> DepositAsync(long accountId, CashOperationRequest request, CancellationToken ct)
    {
        await accessGuard.EnsureCanAccessAccountAsync(accountId, ct);

        return await ExecuteAsync(
            new TransactionDraft(TransactionType.Deposit, null, accountId, request.Amount, request.Description),
            async now =>
            {
                if (!await accountRepository.TryCreditAsync(accountId, request.Amount, now, ct))
                {
                    await ThrowAccountUnavailableAsync(accountId, request.Amount, requiresBalance: false, ct);
                }
            },
            ct);
    }

    public async Task<TransactionResponse> WithdrawAsync(long accountId, CashOperationRequest request, CancellationToken ct)
    {
        await accessGuard.EnsureCanAccessAccountAsync(accountId, ct);

        return await ExecuteAsync(
            new TransactionDraft(TransactionType.Withdraw, accountId, null, request.Amount, request.Description),
            async now =>
            {
                if (!await accountRepository.TryDebitAsync(accountId, request.Amount, now, ct))
                {
                    await ThrowAccountUnavailableAsync(accountId, request.Amount, requiresBalance: true, ct);
                }
            },
            ct);
    }

    public async Task<TransactionResponse> TransferAsync(TransferRequest request, CancellationToken ct)
    {
        if (request.SourceAccountId == request.TargetAccountId)
        {
            throw new BusinessRuleException(ErrorCodes.SameAccountTransfer, "Source and target accounts must be different.");
        }

        // Customers can only send money from their own account; any active account can receive it.
        await accessGuard.EnsureCanAccessAccountAsync(request.SourceAccountId, ct);

        return await ExecuteAsync(
            new TransactionDraft(TransactionType.Transfer, request.SourceAccountId, request.TargetAccountId, request.Amount, request.Description),
            async now =>
            {
                // Both rows stay locked until commit, so the balance check below cannot be invalidated
                // by a concurrent withdraw or transfer on the same accounts.
                var accounts = await accountRepository.GetForUpdateAsync([request.SourceAccountId, request.TargetAccountId], ct);
                var source = FindAccountOrThrow(accounts, request.SourceAccountId);
                var target = FindAccountOrThrow(accounts, request.TargetAccountId);

                AccountRules.EnsureActive(source);
                AccountRules.EnsureActive(target);
                AccountRules.EnsureSameCurrency(source, target);
                AccountRules.EnsureSufficientBalance(source, request.Amount);

                source.Balance -= request.Amount;
                source.UpdatedAt = now;
                target.Balance += request.Amount;
                target.UpdatedAt = now;
            },
            ct);
    }

    public async Task<TransactionResponse> GetByIdAsync(long id, CancellationToken ct)
    {
        var transaction = await transactionRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(ErrorCodes.TransactionNotFound, $"Transaction {id} was not found.");

        await accessGuard.EnsureCanAccessTransactionAsync(transaction, ct);
        return transaction.Adapt<TransactionResponse>();
    }

    public async Task<PagedResult<AccountTransactionResponse>> GetAccountHistoryAsync(
        long accountId,
        TransactionHistoryQuery query,
        CancellationToken ct)
    {
        await accessGuard.EnsureCanAccessAccountAsync(accountId, ct);
        if (!await accountRepository.AnyAsync(x => x.Id == accountId, ct))
        {
            throw new NotFoundException(ErrorCodes.AccountNotFound, $"Account {accountId} was not found.");
        }

        var normalizedQuery = query with
        {
            From = DateTimeHelper.ToUtc(query.From),
            To = DateTimeHelper.ToUtc(query.To)
        };

        var history = await transactionRepository.GetAccountHistoryAsync(accountId, normalizedQuery, ct);
        return history.Map(transaction => ToAccountTransaction(transaction, accountId));
    }

    /// <summary>
    /// Shared flow of every money movement: the balance change and the transaction record are
    /// committed atomically. When a business rule fails, the database transaction is rolled back
    /// and the attempt is stored separately as a failed transaction (for statistics and auditing).
    /// </summary>
    private async Task<TransactionResponse> ExecuteAsync(
        TransactionDraft draft,
        Func<DateTime, Task> moveMoney,
        CancellationToken ct)
    {
        try
        {
            var transaction = await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var now = DateTime.UtcNow;
                await moveMoney(now);

                var completed = await CreateTransactionAsync(draft, TransactionStatus.Completed, null, now, ct);
                completed.CompletedAt = now;
                await transactionRepository.AddAsync(completed, ct);
                return completed;
            }, ct);

            logger.LogInformation(
                "{Type} {TransactionNo} completed for {Amount}",
                transaction.Type, transaction.TransactionNo, transaction.Amount);

            return transaction.Adapt<TransactionResponse>();
        }
        catch (BusinessRuleException ex)
        {
            await RecordFailedAsync(draft, ex.ErrorCode, ct);
            throw;
        }
    }

    private async Task RecordFailedAsync(TransactionDraft draft, string failureReason, CancellationToken ct)
    {
        try
        {
            var failed = await CreateTransactionAsync(draft, TransactionStatus.Failed, failureReason, DateTime.UtcNow, ct);
            await transactionRepository.AddAsync(failed, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Never hide the original business error because the audit record could not be written.
            logger.LogError(ex, "Failed {Type} transaction could not be recorded ({Reason})", draft.Type, failureReason);
        }
    }

    private async Task<Transaction> CreateTransactionAsync(
        TransactionDraft draft,
        TransactionStatus status,
        string? failureReason,
        DateTime now,
        CancellationToken ct)
    {
        var sequence = await transactionRepository.GetNextTransactionSequenceAsync(ct);

        return new Transaction
        {
            TransactionNo = $"{TransactionNoPrefix}{now:yyyyMMdd}{sequence:D10}",
            Type = draft.Type,
            Status = status,
            SourceAccountId = draft.SourceAccountId,
            TargetAccountId = draft.TargetAccountId,
            Amount = draft.Amount,
            Description = draft.Description?.Trim(),
            FailureReason = failureReason,
            CreatedAt = now
        };
    }

    // Manual mapping: direction and counterparty depend on which account the history belongs to.
    private static AccountTransactionResponse ToAccountTransaction(Transaction transaction, long accountId)
    {
        var isOutgoing = transaction.SourceAccountId == accountId;

        return new AccountTransactionResponse(
            transaction.Id,
            transaction.TransactionNo,
            transaction.Type,
            transaction.Status,
            isOutgoing ? TransactionDirection.Out : TransactionDirection.In,
            isOutgoing ? transaction.TargetAccountId : transaction.SourceAccountId,
            transaction.Amount,
            transaction.Description,
            transaction.FailureReason,
            transaction.CreatedAt,
            transaction.CompletedAt);
    }

    private static Account FindAccountOrThrow(IReadOnlyList<Account> accounts, long accountId)
        => accounts.FirstOrDefault(x => x.Id == accountId)
           ?? throw new NotFoundException(ErrorCodes.AccountNotFound, $"Account {accountId} was not found.");

    // Called after a conditional UPDATE matched no row: find out why and throw the matching error.
    private async Task ThrowAccountUnavailableAsync(long accountId, decimal amount, bool requiresBalance, CancellationToken ct)
    {
        var account = await accountRepository.GetByIdAsync(accountId, ct)
            ?? throw new NotFoundException(ErrorCodes.AccountNotFound, $"Account {accountId} was not found.");

        AccountRules.EnsureActive(account);
        if (requiresBalance)
        {
            AccountRules.EnsureSufficientBalance(account, amount);
        }

        // The account changed between the UPDATE and this read (e.g. re-activated); ask the client to retry.
        throw new ConflictException(ErrorCodes.ConcurrentUpdate, $"Account {accountId} was modified concurrently, please retry.");
    }

    private sealed record TransactionDraft(
        TransactionType Type,
        long? SourceAccountId,
        long? TargetAccountId,
        decimal Amount,
        string? Description);
}
