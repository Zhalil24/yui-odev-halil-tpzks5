using YuiHalil.Entity.Enums;

namespace YuiHalil.Dto.Transactions;

/// <summary>A transaction as seen from one account (history item).</summary>
/// <param name="CounterpartyAccountNo">The other account of a transfer (sender for incoming, receiver for outgoing).</param>
/// <param name="CounterpartyName">Owner of the counterparty account.</param>
public sealed record AccountTransactionResponse(
    long Id,
    string TransactionNo,
    TransactionType Type,
    TransactionStatus Status,
    TransactionDirection Direction,
    long? CounterpartyAccountId,
    string? CounterpartyAccountNo,
    string? CounterpartyName,
    decimal Amount,
    string? Description,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? CompletedAt);
