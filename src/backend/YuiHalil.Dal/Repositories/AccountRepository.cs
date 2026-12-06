using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories;

public sealed class AccountRepository(AppDbContext context) : Repository<Account>(context), IAccountRepository
{
    public async Task<IReadOnlyList<Account>> GetByCustomerIdAsync(long customerId, CancellationToken ct)
        => await Context.Accounts
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

    public Task<long> GetNextAccountSequenceAsync(CancellationToken ct)
        => Context.Database
            .SqlQuery<long>($"SELECT nextval('account_no_seq') AS \"Value\"")
            .SingleAsync(ct);
}
