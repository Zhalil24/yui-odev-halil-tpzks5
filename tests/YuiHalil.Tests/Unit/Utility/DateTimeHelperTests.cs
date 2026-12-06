using YuiHalil.Utility.Dates;

namespace YuiHalil.Tests.Unit.Utility;

public sealed class DateTimeHelperTests
{
    [Fact]
    public void ToUtc_UnspecifiedKind_IsTreatedAsUtcWithoutShifting()
    {
        var value = new DateTime(2026, 12, 6, 10, 0, 0, DateTimeKind.Unspecified);

        var result = DateTimeHelper.ToUtc(value);

        Assert.Equal(DateTimeKind.Utc, result.Kind);
        Assert.Equal(value.Ticks, result.Ticks);
    }

    [Fact]
    public void ToUtc_Null_ReturnsNull()
    {
        Assert.Null(DateTimeHelper.ToUtc((DateTime?)null));
    }
}
