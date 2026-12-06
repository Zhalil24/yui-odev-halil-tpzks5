using YuiHalil.Model.Reports;

namespace YuiHalil.Model.Queries;

public sealed record PeriodicReportQuery : DateRangeQuery
{
    public ReportPeriod Period { get; init; } = ReportPeriod.Daily;
}
