namespace YuiHalil.Model.Reports;

/// <summary>Completed money movements of one account, used to build an account statement.</summary>
public sealed class AccountMovementTotals
{
    /// <summary>Incoming amount from the start of the range until now.</summary>
    public decimal InflowSinceFrom { get; init; }

    /// <summary>Outgoing amount from the start of the range until now.</summary>
    public decimal OutflowSinceFrom { get; init; }

    public decimal InflowInRange { get; init; }
    public decimal OutflowInRange { get; init; }
    public long TransactionCountInRange { get; init; }
}
