using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Model.Exceptions;

namespace YuiHalil.Bll.Security;

public sealed class AccessGuard(ICurrentUser currentUser, IAccountRepository accountRepository) : IAccessGuard
{
    public void EnsureCanAccessCustomer(long customerId)
    {
        if (!currentUser.IsAdmin && currentUser.CustomerId != customerId)
        {
            throw AccessDenied();
        }
    }

    public async Task EnsureCanAccessAccountAsync(long accountId, CancellationToken ct)
    {
        if (currentUser.IsAdmin)
        {
            return;
        }

        var ownerId = await accountRepository.GetCustomerIdAsync(accountId, ct)
            ?? throw new NotFoundException(ErrorCodes.AccountNotFound, $"Account {accountId} was not found.");

        EnsureCanAccessCustomer(ownerId);
    }

    public async Task EnsureCanAccessTransactionAsync(long? sourceAccountId, long? targetAccountId, CancellationToken ct)
    {
        if (currentUser.IsAdmin)
        {
            return;
        }

        foreach (var accountId in new[] { sourceAccountId, targetAccountId })
        {
            if (accountId is not null && await accountRepository.GetCustomerIdAsync(accountId.Value, ct) == currentUser.CustomerId)
            {
                return;
            }
        }

        throw AccessDenied();
    }

    private static ForbiddenException AccessDenied()
        => new(ErrorCodes.AccessDenied, "You are not allowed to access this resource.");
}
