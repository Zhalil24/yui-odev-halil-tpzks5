namespace YuiHalil.Dto.Transactions;

/// <param name="SourceAccountId">The sender's own account.</param>
/// <param name="TargetAccountNo">Receiver account number, e.g. YH0000000001.</param>
public sealed record TransferRequest(long SourceAccountId, string TargetAccountNo, decimal Amount, string? Description);
