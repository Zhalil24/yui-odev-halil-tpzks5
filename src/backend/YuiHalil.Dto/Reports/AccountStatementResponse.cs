namespace YuiHalil.Dto.Reports;

/// <summary>Financial movement report of an account for a date range.</summary>
public sealed record AccountStatementResponse(
    long AccountId,
    string AccountNo,
    string Currency,
    DateTime From,
    DateTime To,
    decimal OpeningBalance,
    decimal TotalInflow,
    decimal TotalOutflow,
    decimal ClosingBalance,
    long TransactionCount,
    decimal CurrentBalance);
