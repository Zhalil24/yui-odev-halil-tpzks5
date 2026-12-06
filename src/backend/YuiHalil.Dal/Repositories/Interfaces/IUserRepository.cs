using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories.Interfaces;

/// <summary>Users only need the generic operations (lookup by email, existence checks, add).</summary>
public interface IUserRepository : IGenericRepository<User>;
