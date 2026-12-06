using YuiHalil.Entity.Enums;

namespace YuiHalil.Model.Reports;

/// <summary>Count and total amount of transactions grouped by type and status.</summary>
public sealed class TypeStatusAggregate
{
    public TransactionType Type { get; init; }
    public TransactionStatus Status { get; init; }
    public long Count { get; init; }
    public decimal TotalAmount { get; init; }
}
