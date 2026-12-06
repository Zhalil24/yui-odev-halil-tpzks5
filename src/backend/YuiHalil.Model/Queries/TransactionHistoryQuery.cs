using YuiHalil.Entity.Enums;
using YuiHalil.Model.Paging;

namespace YuiHalil.Model.Queries;

public sealed record TransactionHistoryQuery : PageQuery
{
    /// <summary>Inclusive lower bound of the transaction date (UTC).</summary>
    public DateTime? From { get; init; }

    /// <summary>Exclusive upper bound of the transaction date (UTC).</summary>
    public DateTime? To { get; init; }

    public TransactionType? Type { get; init; }
    public TransactionStatus? Status { get; init; }
    public decimal? MinAmount { get; init; }
    public decimal? MaxAmount { get; init; }

    public TransactionSortField SortBy { get; init; } = TransactionSortField.CreatedAt;
    public SortDirection SortDirection { get; init; } = SortDirection.Desc;
}
