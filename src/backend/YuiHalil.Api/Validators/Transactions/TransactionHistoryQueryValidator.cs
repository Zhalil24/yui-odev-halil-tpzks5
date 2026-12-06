using FluentValidation;
using YuiHalil.Api.Validators.Common;
using YuiHalil.Model.Queries;

namespace YuiHalil.Api.Validators.Transactions;

public sealed class TransactionHistoryQueryValidator : PageQueryValidator<TransactionHistoryQuery>
{
    public TransactionHistoryQueryValidator()
    {
        RuleFor(x => x.To)
            .GreaterThan(x => x.From).WithMessage("'To' must be later than 'From'.")
            .When(x => x.From is not null && x.To is not null);

        RuleFor(x => x.MinAmount).GreaterThanOrEqualTo(0m).When(x => x.MinAmount is not null);
        RuleFor(x => x.MaxAmount)
            .GreaterThanOrEqualTo(x => x.MinAmount).WithMessage("'MaxAmount' must be greater than or equal to 'MinAmount'.")
            .When(x => x.MinAmount is not null && x.MaxAmount is not null);

        RuleFor(x => x.Type).IsInEnum().When(x => x.Type is not null);
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status is not null);
        RuleFor(x => x.SortBy).IsInEnum();
        RuleFor(x => x.SortDirection).IsInEnum();
    }
}
