using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;

namespace YuiHalil.Bll.Rules;

/// <summary>Business rules about accounts that take part in a financial transaction.</summary>
internal static class AccountRules
{
    public static void EnsureActive(Account account)
    {
        if (account.Status != AccountStatus.Active)
        {
            throw new BusinessRuleException(ErrorCodes.AccountInactive, $"Account {account.AccountNo} is not active.");
        }
    }

    public static void EnsureSufficientBalance(Account account, decimal amount)
    {
        if (account.Balance < amount)
        {
            throw new BusinessRuleException(
                ErrorCodes.InsufficientBalance,
                $"Account {account.AccountNo} does not have enough balance for {amount:0.00}.");
        }
    }

    public static void EnsureSameCurrency(Account source, Account target)
    {
        if (!string.Equals(source.Currency, target.Currency, StringComparison.Ordinal))
        {
            throw new BusinessRuleException(
                ErrorCodes.CurrencyMismatch,
                $"Cannot transfer between {source.Currency} and {target.Currency} accounts.");
        }
    }
}
