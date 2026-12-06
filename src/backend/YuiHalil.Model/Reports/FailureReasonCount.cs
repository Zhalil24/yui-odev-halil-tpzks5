namespace YuiHalil.Model.Reports;

public sealed class FailureReasonCount
{
    public string Reason { get; init; } = string.Empty;
    public long Count { get; init; }
}
