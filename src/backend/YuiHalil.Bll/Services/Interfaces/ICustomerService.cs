using YuiHalil.Dto.Customers;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;

namespace YuiHalil.Bll.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct);
    Task<CustomerResponse> UpdateAsync(long id, UpdateCustomerRequest request, CancellationToken ct);
    Task<CustomerResponse> GetByIdAsync(long id, CancellationToken ct);
    Task<PagedResult<CustomerResponse>> GetListAsync(CustomerListQuery query, CancellationToken ct);
}
