using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;

namespace YuiHalil.Dal.Repositories;

public sealed class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        => Context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct)
        => Context.Users.AnyAsync(x => x.Email == email, ct);

    public Task<bool> AnyWithRoleAsync(UserRole role, CancellationToken ct)
        => Context.Users.AnyAsync(x => x.Role == role, ct);
}
