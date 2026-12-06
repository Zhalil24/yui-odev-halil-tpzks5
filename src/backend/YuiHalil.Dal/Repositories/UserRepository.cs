using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories;

public sealed class UserRepository(AppDbContext context) : GenericRepository<User>(context), IUserRepository;
