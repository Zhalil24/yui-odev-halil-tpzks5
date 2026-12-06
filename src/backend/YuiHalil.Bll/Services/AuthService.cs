using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal.Extensions;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Dto.Auth;
using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;

namespace YuiHalil.Bll.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService,
    IUnitOfWork unitOfWork,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetAsync(x => x.Email == email, ct, asNoTracking: true);

        // Same error for "unknown email" and "wrong password": do not reveal which emails exist.
        if (user is null ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            logger.LogWarning("Failed login attempt for {Email}", email);
            throw new AuthenticationFailedException(ErrorCodes.InvalidCredentials, "Email or password is incorrect.");
        }

        var role = user.Role.ToString();
        var token = tokenService.CreateToken(new TokenSubject(user.Id, user.Email, role, user.CustomerId));

        return new LoginResponse(token.Token, token.ExpiresAt, role, user.CustomerId);
    }

    public async Task EnsureAdminAsync(string email, string password, CancellationToken ct)
    {
        if (await userRepository.AnyAsync(x => x.Role == UserRole.Admin, ct))
        {
            return;
        }

        var admin = new User
        {
            Email = email.Trim().ToLowerInvariant(),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, password);

        await userRepository.AddAsync(admin, ct);
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            logger.LogInformation("Initial admin user {Email} created", admin.Email);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            // Another instance created it at the same time.
        }
    }
}
