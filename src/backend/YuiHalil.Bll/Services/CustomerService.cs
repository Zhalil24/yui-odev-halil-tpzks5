using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal.Extensions;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Dto.Customers;
using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;
using YuiHalil.Model.Paging;
using YuiHalil.Model.Queries;

namespace YuiHalil.Bll.Services;

public sealed class CustomerService(
    ICustomerRepository customerRepository,
    IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher,
    IAccessGuard accessGuard,
    IUnitOfWork unitOfWork) : ICustomerService
{
    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);
        if (await customerRepository.AnyAsync(x => x.Email == email, ct) || await userRepository.AnyAsync(x => x.Email == email, ct))
        {
            throw EmailAlreadyExists(email);
        }

        var customer = new Customer
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        // The customer and its login are inserted by one SaveChanges, i.e. in one database transaction.
        var user = new User
        {
            Email = email,
            Role = UserRole.Customer,
            Customer = customer,
            CreatedAt = customer.CreatedAt
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        await customerRepository.AddAsync(customer, ct);
        await userRepository.AddAsync(user, ct);
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            // Another request registered the same email between the check and the insert.
            throw EmailAlreadyExists(email);
        }

        return customer.Adapt<CustomerResponse>();
    }

    public async Task<CustomerResponse> UpdateAsync(long id, UpdateCustomerRequest request, CancellationToken ct)
    {
        accessGuard.EnsureCanAccessCustomer(id);
        var customer = await GetCustomerOrThrowAsync(id, ct);

        customer.FirstName = request.FirstName.Trim();
        customer.LastName = request.LastName.Trim();
        customer.PhoneNumber = request.PhoneNumber?.Trim();
        customer.UpdatedAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return customer.Adapt<CustomerResponse>();
    }

    public async Task<CustomerResponse> GetByIdAsync(long id, CancellationToken ct)
    {
        accessGuard.EnsureCanAccessCustomer(id);
        var customer = await GetCustomerOrThrowAsync(id, ct);
        return customer.Adapt<CustomerResponse>();
    }

    public async Task<PagedResult<CustomerResponse>> GetListAsync(CustomerListQuery query, CancellationToken ct)
    {
        var customers = await customerRepository.GetPagedAsync(query, ct);
        return customers.Map(x => x.Adapt<CustomerResponse>());
    }

    private async Task<Customer> GetCustomerOrThrowAsync(long id, CancellationToken ct)
        => await customerRepository.GetByIdAsync(id, ct)
           ?? throw new NotFoundException(ErrorCodes.CustomerNotFound, $"Customer {id} was not found.");

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static ConflictException EmailAlreadyExists(string email)
        => new(ErrorCodes.EmailAlreadyExists, $"Email '{email}' is already registered.");
}
