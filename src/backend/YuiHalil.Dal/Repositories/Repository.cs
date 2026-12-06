using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories;

public class Repository<TEntity>(AppDbContext context) : IRepository<TEntity> where TEntity : BaseEntity
{
    protected AppDbContext Context { get; } = context;

    public Task<TEntity?> GetByIdAsync(long id, CancellationToken ct)
        => Context.Set<TEntity>().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(TEntity entity, CancellationToken ct)
        => await Context.Set<TEntity>().AddAsync(entity, ct);
}
