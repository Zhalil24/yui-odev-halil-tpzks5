namespace YuiHalil.Dto.Auth;

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAt, string Role, long? CustomerId);
