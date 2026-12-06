namespace YuiHalil.Dto.Accounts;

/// <param name="CustomerId">Owner of the new account.</param>
/// <param name="Currency">ISO 4217 code. Defaults to TRY when omitted.</param>
public sealed record CreateAccountRequest(long CustomerId, string? Currency);
