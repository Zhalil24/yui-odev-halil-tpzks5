using System.Data;
using YuiHalil.Bll.Reports;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Dto.Reports;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;
using YuiHalil.Model.Queries;
using YuiHalil.Model.Reports;
using YuiHalil.Utility.Dates;

namespace YuiHalil.Bll.Services;

public sealed class ReportService(
    IReportRepository reportRepository,
    IAccountRepository accountRepository,
    IAccessGuard accessGuard,
    IUnitOfWork unitOfWork) : IReportService
{
    private const int DefaultRangeInDays = 30;
    private const int TopFailureReasonCount = 5;

    public async Task<TransactionSummaryResponse> GetSummaryAsync(DateRangeQuery query, CancellationToken ct)
    {
        var (from, to) = ResolveRange(query);

        var aggregates = await reportRepository.GetTypeStatusAggregatesAsync(from, to, ct);
        var failureReasons = await reportRepository.GetFailureReasonCountsAsync(from, to, TopFailureReasonCount, ct);

        var completedCount = aggregates.Where(x => x.Status == TransactionStatus.Completed).Sum(x => x.Count);
        var failedCount = aggregates.Where(x => x.Status == TransactionStatus.Failed).Sum(x => x.Count);
        var finishedCount = completedCount + failedCount;

        var totalInflow = CompletedAmount(aggregates, TransactionType.Deposit);
        var totalOutflow = CompletedAmount(aggregates, TransactionType.Withdraw);

        var byType = Enum.GetValues<TransactionType>()
            .Select(type => new TypeStatisticResponse(
                type,
                CountOf(aggregates, type, TransactionStatus.Completed),
                CountOf(aggregates, type, TransactionStatus.Failed),
                CompletedAmount(aggregates, type)))
            .ToList();

        return new TransactionSummaryResponse(
            from,
            to,
            totalInflow,
            totalOutflow,
            totalInflow - totalOutflow,
            CompletedAmount(aggregates, TransactionType.Transfer),
            completedCount,
            failedCount,
            finishedCount == 0 ? 0m : Math.Round(completedCount * 100m / finishedCount, 2),
            byType,
            failureReasons.Select(x => new FailureReasonResponse(x.Reason, x.Count)).ToList());
    }

    public async Task<IReadOnlyList<PeriodicReportItemResponse>> GetPeriodicAsync(PeriodicReportQuery query, CancellationToken ct)
    {
        var to = DateTimeHelper.ToUtc(query.To) ?? DateTime.UtcNow;
        var requestedFrom = DateTimeHelper.ToUtc(query.From) ?? ReportPeriods.DefaultFrom(to, query.Period);
        var from = ReportPeriods.StartOf(requestedFrom, query.Period);

        var rows = await reportRepository.GetPeriodAggregatesAsync(query.Period, from, to, ct);
        var rowsByPeriod = rows.ToLookup(x => x.PeriodStart);

        return ReportPeriods.Enumerate(from, to, query.Period)
            .Select(periodStart =>
            {
                var periodRows = rowsByPeriod[periodStart].ToList();
                return new PeriodicReportItemResponse(
                    periodStart,
                    CompletedAmount(periodRows, TransactionType.Deposit),
                    CompletedAmount(periodRows, TransactionType.Withdraw),
                    CompletedAmount(periodRows, TransactionType.Transfer),
                    periodRows.Where(x => x.Status == TransactionStatus.Completed).Sum(x => x.Count),
                    periodRows.Where(x => x.Status == TransactionStatus.Failed).Sum(x => x.Count));
            })
            .ToList();
    }

    public async Task<AccountStatementResponse> GetAccountStatementAsync(long accountId, DateRangeQuery query, CancellationToken ct)
    {
        await accessGuard.EnsureCanAccessAccountAsync(accountId, ct);
        var (from, to) = ResolveRange(query);

        // The current balance and the movement totals must come from the same snapshot; otherwise a
        // transaction committed between the two reads would make the opening balance wrong.
        return await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var account = await accountRepository.GetByIdAsync(accountId, ct)
                ?? throw new NotFoundException(ErrorCodes.AccountNotFound, $"Account {accountId} was not found.");

            var totals = await reportRepository.GetAccountMovementTotalsAsync(accountId, from, to, ct);

            // Walk back from today's balance to the balance at the start of the range.
            var openingBalance = account.Balance - (totals.InflowSinceFrom - totals.OutflowSinceFrom);
            var closingBalance = openingBalance + totals.InflowInRange - totals.OutflowInRange;

            return new AccountStatementResponse(
                account.Id,
                account.AccountNo,
                account.Currency,
                from,
                to,
                openingBalance,
                totals.InflowInRange,
                totals.OutflowInRange,
                closingBalance,
                totals.TransactionCountInRange,
                account.Balance);
        }, ct, IsolationLevel.RepeatableRead);
    }

    private static (DateTime From, DateTime To) ResolveRange(DateRangeQuery query)
    {
        var to = DateTimeHelper.ToUtc(query.To) ?? DateTime.UtcNow;
        var from = DateTimeHelper.ToUtc(query.From) ?? to.AddDays(-DefaultRangeInDays);
        return (from, to);
    }

    private static decimal CompletedAmount(IEnumerable<TypeStatusAggregate> rows, TransactionType type)
        => rows.Where(x => x.Type == type && x.Status == TransactionStatus.Completed).Sum(x => x.TotalAmount);

    private static decimal CompletedAmount(IEnumerable<PeriodAggregate> rows, TransactionType type)
        => rows.Where(x => x.Type == type && x.Status == TransactionStatus.Completed).Sum(x => x.TotalAmount);

    private static long CountOf(IEnumerable<TypeStatusAggregate> rows, TransactionType type, TransactionStatus status)
        => rows.Where(x => x.Type == type && x.Status == status).Sum(x => x.Count);
}
