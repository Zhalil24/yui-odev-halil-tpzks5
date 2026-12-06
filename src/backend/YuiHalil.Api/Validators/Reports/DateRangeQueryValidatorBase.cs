using FluentValidation;
using YuiHalil.Model.Queries;

namespace YuiHalil.Api.Validators.Reports;

public abstract class DateRangeQueryValidatorBase<T> : AbstractValidator<T> where T : DateRangeQuery
{
    /// <summary>Upper bound for a report range, keeps aggregate queries cheap.</summary>
    public const int MaxRangeInDays = 731;

    protected DateRangeQueryValidatorBase()
    {
        RuleFor(x => x.To)
            .GreaterThan(x => x.From).WithMessage("'To' must be later than 'From'.")
            .When(x => x.From is not null && x.To is not null);

        RuleFor(x => x)
            .Must(x => (x.To!.Value - x.From!.Value).TotalDays <= MaxRangeInDays)
            .WithName("To")
            .WithMessage($"The date range cannot be longer than {MaxRangeInDays} days.")
            .When(x => x.From is not null && x.To is not null && x.To > x.From);
    }
}
