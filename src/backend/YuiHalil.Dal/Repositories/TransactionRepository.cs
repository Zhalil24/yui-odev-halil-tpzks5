using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;

namespace YuiHalil.Dal.Repositories;

public sealed class TransactionRepository(AppDbContext context) : Repository<Transaction>(context), ITransactionRepository
{
    public Task<long> GetNextTransactionSequenceAsync(CancellationToken ct)
        => Context.Database
            .SqlQuery<long>($"SELECT nextval('transaction_no_seq') AS \"Value\"")
            .SingleAsync(ct);
}
