using FluentValidation;
using YuiHalil.Dto.Transactions;

namespace YuiHalil.Api.Validators.Transactions;

public sealed class TransferRequestValidator : AbstractValidator<TransferRequest>
{
    public TransferRequestValidator()
    {
        RuleFor(x => x.SourceAccountId).GreaterThan(0);
        RuleFor(x => x.TargetAccountId).GreaterThan(0)
            .NotEqual(x => x.SourceAccountId).WithMessage("Source and target accounts must be different.");
        RuleFor(x => x.Amount).ValidAmount();
        RuleFor(x => x.Description).MaximumLength(MoneyRules.DescriptionMaxLength);
    }
}
