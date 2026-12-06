using YuiHalil.Entity.Entities;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<PagedResult<Customer>> GetPagedAsync(CustomerListQuery query, CancellationToken ct);
}
