using FluentValidation;
using YuiHalil.Dto.Transactions;

namespace YuiHalil.Api.Validators.Transactions;

public sealed class TransferRequestValidator : AbstractValidator<TransferRequest>
{
    private const string AccountNoPattern = "^[Yy][Hh][0-9]{10}$";

    public TransferRequestValidator()
    {
        RuleFor(x => x.SourceAccountId).GreaterThan(0);
        RuleFor(x => x.TargetAccountNo)
            .NotEmpty()
            .Matches(AccountNoPattern).WithMessage("Account number must look like YH0000000001.");
        RuleFor(x => x.Amount).ValidAmount();
        RuleFor(x => x.Description).MaximumLength(MoneyRules.DescriptionMaxLength);
    }
}
