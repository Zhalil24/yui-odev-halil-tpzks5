using YuiHalil.Dto.Accounts;

namespace YuiHalil.Bll.Services.Interfaces;

public interface IAccountService
{
    Task<AccountResponse> CreateAsync(CreateAccountRequest request, CancellationToken ct);
    Task<AccountResponse> GetByIdAsync(long id, CancellationToken ct);
    Task<IReadOnlyList<AccountResponse>> GetByCustomerIdAsync(long customerId, CancellationToken ct);
    Task<AccountResponse> UpdateStatusAsync(long id, UpdateAccountStatusRequest request, CancellationToken ct);
}
