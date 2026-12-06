namespace YuiHalil.Dto.Transactions;

public sealed record TransferRequest(long SourceAccountId, long TargetAccountId, decimal Amount, string? Description);
