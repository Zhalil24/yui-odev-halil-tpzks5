using YuiHalil.Dto.Reports;
using YuiHalil.Model.Queries;

namespace YuiHalil.Bll.Services.Interfaces;

public interface IReportService
{
    Task<TransactionSummaryResponse> GetSummaryAsync(DateRangeQuery query, CancellationToken ct);
    Task<IReadOnlyList<PeriodicReportItemResponse>> GetPeriodicAsync(PeriodicReportQuery query, CancellationToken ct);
    Task<AccountStatementResponse> GetAccountStatementAsync(long accountId, DateRangeQuery query, CancellationToken ct);
}
