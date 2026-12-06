namespace YuiHalil.Model.Queries;

public record DateRangeQuery
{
    /// <summary>Inclusive lower bound (UTC). Defaults depend on the report.</summary>
    public DateTime? From { get; init; }

    /// <summary>Exclusive upper bound (UTC). Defaults to now.</summary>
    public DateTime? To { get; init; }
}
