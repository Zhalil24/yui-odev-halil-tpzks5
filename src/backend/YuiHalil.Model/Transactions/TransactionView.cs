using YuiHalil.Entity.Enums;

namespace YuiHalil.Model.Transactions;

/// <summary>
/// Read model of a transaction together with both parties (account number and owner name).
/// Built by a single query with joins; used for history, detail and receipts.
/// </summary>
public sealed class TransactionView
{
    public long Id { get; init; }
    public string TransactionNo { get; init; } = string.Empty;
    public TransactionType Type { get; init; }
    public TransactionStatus Status { get; init; }
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? FailureReason { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? CompletedAt { get; init; }

    public long? SourceAccountId { get; init; }
    public string? SourceAccountNo { get; init; }
    public string? SourceCustomerName { get; init; }

    public long? TargetAccountId { get; init; }
    public string? TargetAccountNo { get; init; }
    public string? TargetCustomerName { get; init; }
}
