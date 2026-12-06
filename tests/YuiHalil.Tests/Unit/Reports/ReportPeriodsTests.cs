using YuiHalil.Bll.Reports;
using YuiHalil.Model.Reports;

namespace YuiHalil.Tests.Unit.Reports;

public sealed class ReportPeriodsTests
{
    [Theory]
    [InlineData("2026-12-06T15:30:00Z", ReportPeriod.Daily, "2026-12-06T00:00:00Z")]
    [InlineData("2026-12-06T15:30:00Z", ReportPeriod.Weekly, "2026-11-30T00:00:00Z")] // Sunday -> Monday
    [InlineData("2026-11-30T00:00:00Z", ReportPeriod.Weekly, "2026-11-30T00:00:00Z")] // Monday stays
    [InlineData("2026-12-06T15:30:00Z", ReportPeriod.Monthly, "2026-12-01T00:00:00Z")]
    public void StartOf_ReturnsPeriodStartLikePostgresDateTrunc(string value, ReportPeriod period, string expected)
    {
        var result = ReportPeriods.StartOf(ParseUtc(value), period);

        Assert.Equal(ParseUtc(expected), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Enumerate_DailyRange_ReturnsEveryDayIncludingEmptyOnes()
    {
        var periods = ReportPeriods.Enumerate(ParseUtc("2026-12-01T10:00:00Z"), ParseUtc("2026-12-04T00:00:00Z"), ReportPeriod.Daily).ToList();

        var expected = new[] { ParseUtc("2026-12-01T00:00:00Z"), ParseUtc("2026-12-02T00:00:00Z"), ParseUtc("2026-12-03T00:00:00Z") };
        Assert.Equal(expected, periods);
    }

    private static DateTime ParseUtc(string value)
        => DateTime.Parse(value, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal);
}
