using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories.Interfaces;

/// <summary>
/// Common data access operations. Repositories never call SaveChanges;
/// persisting is the responsibility of <see cref="IUnitOfWork"/>.
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(long id, CancellationToken ct);
    Task AddAsync(TEntity entity, CancellationToken ct);
}
