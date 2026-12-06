namespace YuiHalil.Dto.Customers;

public sealed record CustomerResponse(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
