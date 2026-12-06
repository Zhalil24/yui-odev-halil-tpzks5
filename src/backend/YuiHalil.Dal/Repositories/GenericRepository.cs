using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories;

public class GenericRepository<TEntity>(AppDbContext context) : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected AppDbContext Context { get; } = context;

    /// <summary>Entry point for specific repositories that need custom queries.</summary>
    protected DbSet<TEntity> Table => Context.Set<TEntity>();

    public Task<TEntity?> GetByIdAsync(long id, CancellationToken ct)
        => Table.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken ct, bool asNoTracking = false)
        => Query(asNoTracking).FirstOrDefaultAsync(filter, ct);

    public async Task<IReadOnlyList<TEntity>> GetListAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken ct)
        => await Filter(Query(asNoTracking: true), filter)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> filter, CancellationToken ct)
        => Table.AnyAsync(filter, ct);

    public Task<long> CountAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken ct)
        => Filter(Table, filter).LongCountAsync(ct);

    public async Task AddAsync(TEntity entity, CancellationToken ct)
        => await Table.AddAsync(entity, ct);

    public Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct)
        => Table.AddRangeAsync(entities, ct);

    public void Update(TEntity entity) => Table.Update(entity);

    public void UpdateRange(IEnumerable<TEntity> entities) => Table.UpdateRange(entities);

    private IQueryable<TEntity> Query(bool asNoTracking) => asNoTracking ? Table.AsNoTracking() : Table;

    private static IQueryable<TEntity> Filter(IQueryable<TEntity> query, Expression<Func<TEntity, bool>>? filter)
        => filter is null ? query : query.Where(filter);
}
