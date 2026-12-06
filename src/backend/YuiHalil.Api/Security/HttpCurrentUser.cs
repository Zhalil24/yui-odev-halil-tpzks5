using System.Security.Claims;
using YuiHalil.Bll.Security;
using YuiHalil.Model.Security;

namespace YuiHalil.Api.Security;

public sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public long? UserId => ReadLong(AppClaimTypes.Subject);

    public long? CustomerId => ReadLong(AppClaimTypes.CustomerId);

    public bool IsAdmin => Principal?.IsInRole(Roles.Admin) == true;

    private long? ReadLong(string claimType)
        => long.TryParse(Principal?.FindFirst(claimType)?.Value, out var value) ? value : null;
}
