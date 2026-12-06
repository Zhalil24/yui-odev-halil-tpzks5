namespace YuiHalil.Dto.Customers;

/// <param name="Password">Password of the customer's login (the email is the user name).</param>
public sealed record CreateCustomerRequest(string FirstName, string LastName, string Email, string? PhoneNumber, string Password);
