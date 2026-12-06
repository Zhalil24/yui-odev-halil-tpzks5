using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;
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

    public async Task EnsureCanAccessTransactionAsync(Transaction transaction, CancellationToken ct)
    {
        if (currentUser.IsAdmin)
        {
            return;
        }

        foreach (var accountId in new[] { transaction.SourceAccountId, transaction.TargetAccountId })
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
