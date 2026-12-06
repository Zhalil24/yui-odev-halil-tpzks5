using YuiHalil.Entity.Enums;

namespace YuiHalil.Model.Reports;

/// <summary>Row of the periodic report query: one row per period, type and status.</summary>
public sealed class PeriodAggregate
{
    public DateTime PeriodStart { get; init; }
    public TransactionType Type { get; init; }
    public TransactionStatus Status { get; init; }
    public long Count { get; init; }
    public decimal TotalAmount { get; init; }
}
