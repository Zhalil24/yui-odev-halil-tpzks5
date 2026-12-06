using FluentValidation;
using YuiHalil.Api.Validators.Common;
using YuiHalil.Model.Queries;

namespace YuiHalil.Api.Validators.Customers;

public sealed class CustomerListQueryValidator : PageQueryValidator<CustomerListQuery>
{
    public CustomerListQueryValidator()
    {
        RuleFor(x => x.Search).MaximumLength(100);
    }
}
