using YuiHalil.Entity.Entities;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;

namespace YuiHalil.Dal.Repositories.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<bool> ExistsAsync(long id, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<PagedResult<Customer>> GetPagedAsync(CustomerListQuery query, CancellationToken ct);
}
