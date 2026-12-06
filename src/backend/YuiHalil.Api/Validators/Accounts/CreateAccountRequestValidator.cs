using FluentValidation;
using YuiHalil.Dto.Accounts;

namespace YuiHalil.Api.Validators.Accounts;

public sealed class CreateAccountRequestValidator : AbstractValidator<CreateAccountRequest>
{
    public CreateAccountRequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.Currency)
            .Matches("^[A-Za-z]{3}$").WithMessage("Currency must be a 3-letter ISO 4217 code.")
            .When(x => !string.IsNullOrWhiteSpace(x.Currency));
    }
}
