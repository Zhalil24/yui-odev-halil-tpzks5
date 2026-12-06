using YuiHalil.Entity.Enums;

namespace YuiHalil.Dto.Accounts;

public sealed record AccountResponse(
    long Id,
    string AccountNo,
    long CustomerId,
    string Currency,
    decimal Balance,
    AccountStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
