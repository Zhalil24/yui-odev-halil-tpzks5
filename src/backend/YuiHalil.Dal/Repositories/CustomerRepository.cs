using Microsoft.EntityFrameworkCore;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Extensions;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;

namespace YuiHalil.Dal.Repositories;

public sealed class CustomerRepository(AppDbContext context) : GenericRepository<Customer>(context), ICustomerRepository
{
    public Task<PagedResult<Customer>> GetPagedAsync(CustomerListQuery query, CancellationToken ct)
    {
        var customers = Table.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            customers = customers.Where(x =>
                EF.Functions.ILike(x.FirstName, pattern) ||
                EF.Functions.ILike(x.LastName, pattern) ||
                EF.Functions.ILike(x.Email, pattern));
        }

        return customers.OrderBy(x => x.Id).ToPagedResultAsync(query, ct);
    }
}
