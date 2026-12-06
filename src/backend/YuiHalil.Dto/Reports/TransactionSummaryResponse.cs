namespace YuiHalil.Dto.Reports;

/// <param name="TotalInflow">Money that entered the system (completed deposits).</param>
/// <param name="TotalOutflow">Money that left the system (completed withdrawals).</param>
/// <param name="TotalTransferVolume">Money moved between accounts (completed transfers).</param>
/// <param name="SuccessRate">Completed / (completed + failed) as a percentage.</param>
public sealed record TransactionSummaryResponse(
    DateTime From,
    DateTime To,
    decimal TotalInflow,
    decimal TotalOutflow,
    decimal NetFlow,
    decimal TotalTransferVolume,
    long CompletedCount,
    long FailedCount,
    decimal SuccessRate,
    IReadOnlyList<TypeStatisticResponse> ByType,
    IReadOnlyList<FailureReasonResponse> TopFailureReasons);
