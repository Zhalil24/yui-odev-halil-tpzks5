using YuiHalil.Entity.Enums;

namespace YuiHalil.Dto.Transactions;

/// <summary>A transaction as seen from one account (history item).</summary>
public sealed record AccountTransactionResponse(
    long Id,
    string TransactionNo,
    TransactionType Type,
    TransactionStatus Status,
    TransactionDirection Direction,
    long? CounterpartyAccountId,
    decimal Amount,
    string? Description,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? CompletedAt);
