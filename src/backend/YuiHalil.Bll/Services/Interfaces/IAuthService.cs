using YuiHalil.Dto.Auth;

namespace YuiHalil.Bll.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct);

    /// <summary>Creates the initial admin user when no admin exists yet (development bootstrap).</summary>
    Task EnsureAdminAsync(string email, string password, CancellationToken ct);
}
