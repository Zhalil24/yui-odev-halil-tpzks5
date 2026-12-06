using System.Data;
using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;

namespace YuiHalil.Dal;

public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct) => context.SaveChangesAsync(ct);

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<Task<T>> action,
        CancellationToken ct,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        // Disposing an uncommitted transaction rolls it back.
        await using var transaction = await context.Database.BeginTransactionAsync(isolationLevel, ct);
        try
        {
            var result = await action();
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return result;
        }
        catch
        {
            // Changes of the failed attempt must not leak into a later SaveChanges
            // (e.g. when a failed transaction record is written afterwards).
            context.ChangeTracker.Clear();
            throw;
        }
    }
}
