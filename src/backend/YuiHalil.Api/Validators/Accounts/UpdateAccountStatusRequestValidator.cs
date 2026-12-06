using FluentValidation;
using YuiHalil.Dto.Accounts;

namespace YuiHalil.Api.Validators.Accounts;

public sealed class UpdateAccountStatusRequestValidator : AbstractValidator<UpdateAccountStatusRequest>
{
    public UpdateAccountStatusRequestValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
    }
}
