namespace YuiHalil.Bll.Security;

public sealed record TokenSubject(long UserId, string Email, string Role, long? CustomerId);

public sealed record AccessToken(string Token, DateTime ExpiresAt);

/// <summary>Creates access tokens. Implemented by the API layer (JWT).</summary>
public interface ITokenService
{
    AccessToken CreateToken(TokenSubject subject);
}
