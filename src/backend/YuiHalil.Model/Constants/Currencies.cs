namespace YuiHalil.Model.Constants;

public static class Currencies
{
    public const string Default = "TRY";

    /// <summary>Only TRY is supported; cross-currency transfers are out of scope.</summary>
    public static readonly IReadOnlySet<string> Supported = new HashSet<string>(StringComparer.Ordinal) { Default };
}
