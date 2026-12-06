namespace YuiHalil.Dto.Customers;

public sealed record CreateCustomerRequest(string FirstName, string LastName, string Email, string? PhoneNumber);
