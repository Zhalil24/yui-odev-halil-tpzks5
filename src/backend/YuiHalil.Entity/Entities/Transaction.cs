using YuiHalil.Entity.Enums;

namespace YuiHalil.Entity.Entities;

/// <summary>
/// A single financial movement. Deposit has only a target account, withdraw only a source account,
/// transfer has both. Rows are append-only (enforced by database triggers).
/// </summary>
public class Transaction : BaseEntity
{
    public string TransactionNo { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; }
    public long? SourceAccountId { get; set; }
    public long? TargetAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? FailureReason { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Account? SourceAccount { get; set; }
    public Account? TargetAccount { get; set; }
}
