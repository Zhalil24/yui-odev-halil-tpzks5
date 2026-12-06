using YuiHalil.Entity.Enums;

namespace YuiHalil.Dto.Transactions;

public sealed record TransactionPartyResponse(long AccountId, string AccountNo, string CustomerName);

/// <summary>Transaction details with sender (Source) and receiver (Target); a deposit has no sender, a withdrawal no receiver.</summary>
public sealed record TransactionDetailResponse(
    long Id,
    string TransactionNo,
    TransactionType Type,
    TransactionStatus Status,
    decimal Amount,
    string Currency,
    string? Description,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    TransactionPartyResponse? Source,
    TransactionPartyResponse? Target);
