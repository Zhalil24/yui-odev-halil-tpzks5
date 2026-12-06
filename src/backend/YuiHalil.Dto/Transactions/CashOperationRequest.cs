namespace YuiHalil.Dto.Transactions;

/// <summary>Request body for deposit and withdraw operations.</summary>
public sealed record CashOperationRequest(decimal Amount, string? Description);
