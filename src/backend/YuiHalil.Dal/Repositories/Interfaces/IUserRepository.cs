using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<bool> AnyWithRoleAsync(UserRole role, CancellationToken ct);
}
