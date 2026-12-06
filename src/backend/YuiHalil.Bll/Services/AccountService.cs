using Mapster;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Dto.Accounts;
using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Constants;
using YuiHalil.Model.Exceptions;

namespace YuiHalil.Bll.Services;

public sealed class AccountService(
    IAccountRepository accountRepository,
    ICustomerRepository customerRepository,
    IAccessGuard accessGuard,
    IUnitOfWork unitOfWork) : IAccountService
{
    private const string AccountNoPrefix = "YH";

    public async Task<AccountResponse> CreateAsync(CreateAccountRequest request, CancellationToken ct)
    {
        accessGuard.EnsureCanAccessCustomer(request.CustomerId);
        await EnsureCustomerExistsAsync(request.CustomerId, ct);

        var currency = string.IsNullOrWhiteSpace(request.Currency)
            ? Currencies.Default
            : request.Currency.Trim().ToUpperInvariant();

        if (!Currencies.Supported.Contains(currency))
        {
            throw new BusinessRuleException(ErrorCodes.UnsupportedCurrency, $"Currency '{currency}' is not supported.");
        }

        var sequence = await accountRepository.GetNextAccountSequenceAsync(ct);
        var account = new Account
        {
            AccountNo = $"{AccountNoPrefix}{sequence:D10}",
            CustomerId = request.CustomerId,
            Currency = currency,
            Balance = 0m,
            Status = AccountStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await accountRepository.AddAsync(account, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return account.Adapt<AccountResponse>();
    }

    public async Task<AccountResponse> GetByIdAsync(long id, CancellationToken ct)
    {
        await accessGuard.EnsureCanAccessAccountAsync(id, ct);
        var account = await GetAccountOrThrowAsync(id, ct);
        return account.Adapt<AccountResponse>();
    }

    public async Task<IReadOnlyList<AccountResponse>> GetByCustomerIdAsync(long customerId, CancellationToken ct)
    {
        accessGuard.EnsureCanAccessCustomer(customerId);
        await EnsureCustomerExistsAsync(customerId, ct);

        var accounts = await accountRepository.GetListAsync(x => x.CustomerId == customerId, ct);
        return accounts.Adapt<List<AccountResponse>>();
    }

    public async Task<AccountResponse> UpdateStatusAsync(long id, UpdateAccountStatusRequest request, CancellationToken ct)
    {
        var account = await GetAccountOrThrowAsync(id, ct);
        if (account.Status != request.Status)
        {
            account.Status = request.Status;
            account.UpdatedAt = DateTime.UtcNow;
            await unitOfWork.SaveChangesAsync(ct);
        }

        return account.Adapt<AccountResponse>();
    }

    private async Task<Account> GetAccountOrThrowAsync(long id, CancellationToken ct)
        => await accountRepository.GetByIdAsync(id, ct)
           ?? throw new NotFoundException(ErrorCodes.AccountNotFound, $"Account {id} was not found.");

    private async Task EnsureCustomerExistsAsync(long customerId, CancellationToken ct)
    {
        if (!await customerRepository.AnyAsync(x => x.Id == customerId, ct))
        {
            throw new NotFoundException(ErrorCodes.CustomerNotFound, $"Customer {customerId} was not found.");
        }
    }
}
