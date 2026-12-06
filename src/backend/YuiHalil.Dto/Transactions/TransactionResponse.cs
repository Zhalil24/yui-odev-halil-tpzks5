using YuiHalil.Entity.Enums;

namespace YuiHalil.Dto.Transactions;

public sealed record TransactionResponse(
    long Id,
    string TransactionNo,
    TransactionType Type,
    TransactionStatus Status,
    long? SourceAccountId,
    long? TargetAccountId,
    decimal Amount,
    string? Description,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? CompletedAt);
