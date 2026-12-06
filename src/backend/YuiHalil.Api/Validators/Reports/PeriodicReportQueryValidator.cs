using FluentValidation;
using YuiHalil.Model.Queries;

namespace YuiHalil.Api.Validators.Reports;

public sealed class PeriodicReportQueryValidator : DateRangeQueryValidatorBase<PeriodicReportQuery>
{
    public PeriodicReportQueryValidator()
    {
        RuleFor(x => x.Period).IsInEnum();
    }
}
