using System.Linq.Expressions;
using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories.Interfaces;

/// <summary>
/// Common data access operations shared by every entity repository.
/// <list type="bullet">
/// <item>Repositories never call SaveChanges; changes are persisted by <see cref="IUnitOfWork"/>,
/// so several repository calls can be committed atomically.</item>
/// <item>There is no Delete: financial records are never removed (transactions are append-only).</item>
/// </list>
/// </summary>
public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    /// <summary>Tracked entity (changes are saved by the unit of work) or null.</summary>
    Task<TEntity?> GetByIdAsync(long id, CancellationToken ct);

    /// <summary>First entity matching the filter or null.</summary>
    /// <param name="asNoTracking">Use true for read-only access.</param>
    Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken ct, bool asNoTracking = false);

    /// <summary>Read-only (not tracked) list ordered by id. A null filter returns all rows.</summary>
    Task<IReadOnlyList<TEntity>> GetListAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken ct);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> filter, CancellationToken ct);

    Task<long> CountAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken ct);

    Task AddAsync(TEntity entity, CancellationToken ct);

    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct);

    /// <summary>Marks a detached entity as modified. Entities loaded with tracking need no call.</summary>
    void Update(TEntity entity);

    void UpdateRange(IEnumerable<TEntity> entities);
}
