using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Reports;

namespace YuiHalil.Dal.Repositories;

/// <summary>
/// Aggregations run in PostgreSQL (GROUP BY / FILTER); only the small aggregated result is loaded.
/// Date range filters use ix_transactions_created_at.
/// </summary>
public sealed class ReportRepository(AppDbContext context) : IReportRepository
{
    public async Task<IReadOnlyList<TypeStatusAggregate>> GetTypeStatusAggregatesAsync(DateTime from, DateTime to, CancellationToken ct)
        => await context.Transactions
            .AsNoTracking()
            .Where(x => x.CreatedAt >= from && x.CreatedAt < to)
            .GroupBy(x => new { x.Type, x.Status })
            .Select(g => new TypeStatusAggregate
            {
                Type = g.Key.Type,
                Status = g.Key.Status,
                Count = g.LongCount(),
                TotalAmount = g.Sum(x => x.Amount)
            })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<FailureReasonCount>> GetFailureReasonCountsAsync(DateTime from, DateTime to, int top, CancellationToken ct)
        => await context.Transactions
            .AsNoTracking()
            .Where(x => x.Status == TransactionStatus.Failed && x.CreatedAt >= from && x.CreatedAt < to)
            .GroupBy(x => x.FailureReason)
            .Select(g => new FailureReasonCount { Reason = g.Key ?? string.Empty, Count = g.LongCount() })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<PeriodAggregate>> GetPeriodAggregatesAsync(
        ReportPeriod period,
        DateTime from,
        DateTime to,
        CancellationToken ct)
    {
        var unit = ToDateTruncUnit(period);

        // date_trunc(..., 'UTC') makes the buckets independent of the session time zone; weeks start on Monday.
        return await context.Database
            .SqlQuery<PeriodAggregate>($"""
                SELECT date_trunc({unit}, created_at, 'UTC') AS "PeriodStart",
                       type                                  AS "Type",
                       status                                AS "Status",
                       COUNT(*)                              AS "Count",
                       COALESCE(SUM(amount), 0)              AS "TotalAmount"
                FROM transactions
                WHERE created_at >= {from} AND created_at < {to}
                GROUP BY 1, 2, 3
                ORDER BY 1
                """)
            .ToListAsync(ct);
    }

    public async Task<AccountMovementTotals> GetAccountMovementTotalsAsync(
        long accountId,
        DateTime from,
        DateTime to,
        CancellationToken ct)
    {
        var completed = (short)TransactionStatus.Completed;

        // An aggregate without GROUP BY always returns exactly one row.
        var totals = await context.Database
            .SqlQuery<AccountMovementTotals>($"""
                SELECT COALESCE(SUM(amount) FILTER (WHERE target_account_id = {accountId}), 0)                        AS "InflowSinceFrom",
                       COALESCE(SUM(amount) FILTER (WHERE source_account_id = {accountId}), 0)                        AS "OutflowSinceFrom",
                       COALESCE(SUM(amount) FILTER (WHERE target_account_id = {accountId} AND created_at < {to}), 0)  AS "InflowInRange",
                       COALESCE(SUM(amount) FILTER (WHERE source_account_id = {accountId} AND created_at < {to}), 0)  AS "OutflowInRange",
                       COUNT(*) FILTER (WHERE created_at < {to})                                                      AS "TransactionCountInRange"
                FROM transactions
                WHERE status = {completed}
                  AND created_at >= {from}
                  AND (source_account_id = {accountId} OR target_account_id = {accountId})
                """)
            .ToListAsync(ct);

        return totals.Single();
    }

    private static string ToDateTruncUnit(ReportPeriod period) => period switch
    {
        ReportPeriod.Daily => "day",
        ReportPeriod.Weekly => "week",
        ReportPeriod.Monthly => "month",
        _ => throw new ArgumentOutOfRangeException(nameof(period), period, "Unknown report period.")
    };
}
