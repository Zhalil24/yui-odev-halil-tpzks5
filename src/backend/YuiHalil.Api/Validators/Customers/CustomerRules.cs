using FluentValidation;

namespace YuiHalil.Api.Validators.Customers;

internal static class CustomerRules
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 200;
    private const string PhonePattern = @"^\+?[0-9 ]{7,20}$";

    public static IRuleBuilderOptions<T, string> ValidName<T>(this IRuleBuilder<T, string> rule)
        => rule.NotEmpty().MaximumLength(NameMaxLength);

    public static IRuleBuilderOptions<T, string?> ValidPhoneNumber<T>(this IRuleBuilder<T, string?> rule)
        => rule.Matches(PhonePattern).WithMessage("Phone number may contain only digits, spaces and a leading '+' (7-20 characters).");
}
