using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using YuiHalil.Bll.Security;

namespace YuiHalil.Api.Security;

public sealed class JwtTokenService(IOptions<JwtOptions> options) : ITokenService
{
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public AccessToken CreateToken(TokenSubject subject)
    {
        var jwtOptions = options.Value;
        var expiresAt = DateTime.UtcNow.AddMinutes(jwtOptions.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(AppClaimTypes.Subject, subject.UserId.ToString()),
            new(AppClaimTypes.Email, subject.Email),
            new(AppClaimTypes.Role, subject.Role)
        };

        if (subject.CustomerId is not null)
        {
            claims.Add(new Claim(AppClaimTypes.CustomerId, subject.CustomerId.Value.ToString()));
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwtOptions.Issuer,
            Audience = jwtOptions.Audience,
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(CreateSigningKey(jwtOptions.SigningKey), SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(_tokenHandler.CreateToken(descriptor), expiresAt);
    }

    public static SymmetricSecurityKey CreateSigningKey(string signingKey) => new(Encoding.UTF8.GetBytes(signingKey));
}
