using FluentValidation;

namespace YuiHalil.Api.Validators.Transactions;

internal static class MoneyRules
{
    public const decimal MaxAmount = 1_000_000_000m;
    public const int DescriptionMaxLength = 250;

    /// <summary>Positive, at most 2 decimal places (kuruş) and within the single transaction limit.</summary>
    public static IRuleBuilderOptions<T, decimal> ValidAmount<T>(this IRuleBuilder<T, decimal> rule)
        => rule
            .GreaterThan(0)
            .LessThanOrEqualTo(MaxAmount)
            .PrecisionScale(19, 2, ignoreTrailingZeros: true);
}
