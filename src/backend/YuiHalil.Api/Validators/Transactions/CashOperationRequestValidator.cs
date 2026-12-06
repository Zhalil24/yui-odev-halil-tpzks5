using FluentValidation;
using YuiHalil.Dto.Transactions;

namespace YuiHalil.Api.Validators.Transactions;

public sealed class CashOperationRequestValidator : AbstractValidator<CashOperationRequest>
{
    public CashOperationRequestValidator()
    {
        RuleFor(x => x.Amount).ValidAmount();
        RuleFor(x => x.Description).MaximumLength(MoneyRules.DescriptionMaxLength);
    }
}
