using YuiHalil.Model.Reports;

namespace YuiHalil.Bll.Reports;

/// <summary>Period calculations that match PostgreSQL date_trunc (weeks start on Monday, UTC).</summary>
internal static class ReportPeriods
{
    public static DateTime StartOf(DateTime utc, ReportPeriod period) => period switch
    {
        ReportPeriod.Daily => DateTime.SpecifyKind(utc.Date, DateTimeKind.Utc),
        ReportPeriod.Weekly => DateTime.SpecifyKind(utc.Date.AddDays(-(((int)utc.DayOfWeek + 6) % 7)), DateTimeKind.Utc),
        ReportPeriod.Monthly => new DateTime(utc.Year, utc.Month, 1, 0, 0, 0, DateTimeKind.Utc),
        _ => throw new ArgumentOutOfRangeException(nameof(period), period, "Unknown report period.")
    };

    public static DateTime Next(DateTime periodStart, ReportPeriod period) => period switch
    {
        ReportPeriod.Daily => periodStart.AddDays(1),
        ReportPeriod.Weekly => periodStart.AddDays(7),
        ReportPeriod.Monthly => periodStart.AddMonths(1),
        _ => throw new ArgumentOutOfRangeException(nameof(period), period, "Unknown report period.")
    };

    /// <summary>Default look-back: 30 days, 12 weeks or 12 months.</summary>
    public static DateTime DefaultFrom(DateTime to, ReportPeriod period) => period switch
    {
        ReportPeriod.Daily => to.AddDays(-30),
        ReportPeriod.Weekly => to.AddDays(-7 * 12),
        ReportPeriod.Monthly => to.AddMonths(-12),
        _ => throw new ArgumentOutOfRangeException(nameof(period), period, "Unknown report period.")
    };

    /// <summary>Every period start in [from, to), so periods without transactions are reported as zero.</summary>
    public static IEnumerable<DateTime> Enumerate(DateTime from, DateTime to, ReportPeriod period)
    {
        for (var start = StartOf(from, period); start < to; start = Next(start, period))
        {
            yield return start;
        }
    }
}
