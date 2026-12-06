using FluentValidation;
using YuiHalil.Dto.Customers;

namespace YuiHalil.Api.Validators.Customers;

public sealed class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerRequestValidator()
    {
        RuleFor(x => x.FirstName).ValidName();
        RuleFor(x => x.LastName).ValidName();
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(CustomerRules.EmailMaxLength);
        RuleFor(x => x.PhoneNumber).ValidPhoneNumber().When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
    }
}
