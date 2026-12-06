using YuiHalil.Model.Reports;

namespace YuiHalil.Dal.Repositories.Interfaces;

/// <summary>Read-only aggregate queries for reporting. Ranges are [from, to).</summary>
public interface IReportRepository
{
    Task<IReadOnlyList<TypeStatusAggregate>> GetTypeStatusAggregatesAsync(DateTime from, DateTime to, CancellationToken ct);
    Task<IReadOnlyList<FailureReasonCount>> GetFailureReasonCountsAsync(DateTime from, DateTime to, int top, CancellationToken ct);
    Task<IReadOnlyList<PeriodAggregate>> GetPeriodAggregatesAsync(ReportPeriod period, DateTime from, DateTime to, CancellationToken ct);
    Task<AccountMovementTotals> GetAccountMovementTotalsAsync(long accountId, DateTime from, DateTime to, CancellationToken ct);
}
