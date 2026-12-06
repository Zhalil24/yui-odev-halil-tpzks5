using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;

namespace YuiHalil.Dal.Repositories;

public sealed class AccountRepository(AppDbContext context) : GenericRepository<Account>(context), IAccountRepository
{
    public Task<long?> GetIdByAccountNoAsync(string accountNo, CancellationToken ct)
        => Table
            .Where(x => x.AccountNo == accountNo)
            .Select(x => (long?)x.Id)
            .FirstOrDefaultAsync(ct);

    public Task<long?> GetCustomerIdAsync(long accountId, CancellationToken ct)
        => Table
            .Where(x => x.Id == accountId)
            .Select(x => (long?)x.CustomerId)
            .FirstOrDefaultAsync(ct);

    public Task<long> GetNextAccountSequenceAsync(CancellationToken ct)
        => Context.Database
            .SqlQuery<long>($"SELECT nextval('account_no_seq') AS \"Value\"")
            .SingleAsync(ct);

    // UPDATE accounts SET balance = balance + @amount ... WHERE id = @id AND status = Active
    // A single statement: the row lock is taken and released by PostgreSQL, no read-modify-write race.
    public async Task<bool> TryCreditAsync(long accountId, decimal amount, DateTime updatedAt, CancellationToken ct)
    {
        var affectedRows = await Table
            .Where(x => x.Id == accountId && x.Status == AccountStatus.Active)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Balance, x => x.Balance + amount)
                .SetProperty(x => x.UpdatedAt, (DateTime?)updatedAt), ct);

        return affectedRows == 1;
    }

    // UPDATE accounts SET balance = balance - @amount ... WHERE id = @id AND status = Active AND balance >= @amount
    public async Task<bool> TryDebitAsync(long accountId, decimal amount, DateTime updatedAt, CancellationToken ct)
    {
        var affectedRows = await Table
            .Where(x => x.Id == accountId && x.Status == AccountStatus.Active && x.Balance >= amount)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Balance, x => x.Balance - amount)
                .SetProperty(x => x.UpdatedAt, (DateTime?)updatedAt), ct);

        return affectedRows == 1;
    }

    public async Task<IReadOnlyList<Account>> GetForUpdateAsync(IReadOnlyCollection<long> accountIds, CancellationToken ct)
    {
        var ids = accountIds.Distinct().ToArray();

        // ToListAsync keeps the SQL as written; operators like SingleOrDefault would wrap it in a sub-query.
        return await Table
            .FromSql($"SELECT * FROM accounts WHERE id = ANY({ids}) ORDER BY id FOR UPDATE")
            .ToListAsync(ct);
    }
}
