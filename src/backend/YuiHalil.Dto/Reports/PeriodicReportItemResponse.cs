namespace YuiHalil.Dto.Reports;

/// <summary>Completed amounts and transaction counts of one day, week (starting Monday) or month.</summary>
public sealed record PeriodicReportItemResponse(
    DateTime PeriodStart,
    decimal DepositAmount,
    decimal WithdrawAmount,
    decimal TransferAmount,
    long CompletedCount,
    long FailedCount);
