namespace YuiHalil.Utility.Dates;

public static class DateTimeHelper
{
    /// <summary>
    /// PostgreSQL <c>timestamptz</c> values are written as UTC. Dates coming from query strings are
    /// usually <see cref="DateTimeKind.Unspecified"/>; they are treated as UTC.
    /// </summary>
    public static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    public static DateTime? ToUtc(DateTime? value) => value is null ? null : ToUtc(value.Value);
}
