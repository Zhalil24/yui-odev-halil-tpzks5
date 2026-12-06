using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Extensions;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;
using YuiHalil.Model.Transactions;

namespace YuiHalil.Dal.Repositories;

public sealed class TransactionRepository(AppDbContext context) : GenericRepository<Transaction>(context), ITransactionRepository
{
    public Task<long> GetNextTransactionSequenceAsync(CancellationToken ct)
        => Context.Database
            .SqlQuery<long>($"SELECT nextval('transaction_no_seq') AS \"Value\"")
            .SingleAsync(ct);

    public Task<TransactionView?> GetViewAsync(long id, CancellationToken ct)
        => ToView(Table.AsNoTracking().Where(x => x.Id == id)).FirstOrDefaultAsync(ct);

    public Task<PagedResult<TransactionView>> GetAccountHistoryAsync(long accountId, TransactionHistoryQuery query, CancellationToken ct)
    {
        // Served by the partial indexes on (source_account_id, created_at) and (target_account_id, created_at).
        var transactions = Table
            .AsNoTracking()
            .Where(x => x.SourceAccountId == accountId || x.TargetAccountId == accountId);

        if (query.From is not null)
        {
            transactions = transactions.Where(x => x.CreatedAt >= query.From);
        }

        if (query.To is not null)
        {
            transactions = transactions.Where(x => x.CreatedAt < query.To);
        }

        if (query.Type is not null)
        {
            transactions = transactions.Where(x => x.Type == query.Type);
        }

        if (query.Status is not null)
        {
            transactions = transactions.Where(x => x.Status == query.Status);
        }

        if (query.MinAmount is not null)
        {
            transactions = transactions.Where(x => x.Amount >= query.MinAmount);
        }

        if (query.MaxAmount is not null)
        {
            transactions = transactions.Where(x => x.Amount <= query.MaxAmount);
        }

        return ToView(ApplySorting(transactions, query)).ToPagedResultAsync(query, ct);
    }

    // Translated to LEFT JOINs on accounts and customers: one query, only the needed columns.
    private static IQueryable<TransactionView> ToView(IQueryable<Transaction> transactions)
        => transactions.Select(x => new TransactionView
        {
            Id = x.Id,
            TransactionNo = x.TransactionNo,
            Type = x.Type,
            Status = x.Status,
            Amount = x.Amount,
            Currency = x.SourceAccount != null ? x.SourceAccount.Currency : x.TargetAccount!.Currency,
            Description = x.Description,
            FailureReason = x.FailureReason,
            CreatedAt = x.CreatedAt,
            CompletedAt = x.CompletedAt,
            SourceAccountId = x.SourceAccountId,
            SourceAccountNo = x.SourceAccount != null ? x.SourceAccount.AccountNo : null,
            SourceCustomerName = x.SourceAccount != null
                ? x.SourceAccount.Customer.FirstName + " " + x.SourceAccount.Customer.LastName
                : null,
            TargetAccountId = x.TargetAccountId,
            TargetAccountNo = x.TargetAccount != null ? x.TargetAccount.AccountNo : null,
            TargetCustomerName = x.TargetAccount != null
                ? x.TargetAccount.Customer.FirstName + " " + x.TargetAccount.Customer.LastName
                : null
        });

    // Id is the tie breaker so that paging is stable when many rows share the same sort value.
    private static IOrderedQueryable<Transaction> ApplySorting(IQueryable<Transaction> transactions, TransactionHistoryQuery query)
        => (query.SortBy, query.SortDirection) switch
        {
            (TransactionSortField.Amount, SortDirection.Asc) => transactions.OrderBy(x => x.Amount).ThenBy(x => x.Id),
            (TransactionSortField.Amount, _) => transactions.OrderByDescending(x => x.Amount).ThenByDescending(x => x.Id),
            (_, SortDirection.Asc) => transactions.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id),
            _ => transactions.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
        };
}
