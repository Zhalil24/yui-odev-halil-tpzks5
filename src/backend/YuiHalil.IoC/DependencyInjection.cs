using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;
using YuiHalil.Bll;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;

namespace YuiHalil.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddDal(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }

    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        TypeAdapterConfig.GlobalSettings.Scan(typeof(BllAssemblyMarker).Assembly);

        // QuestPDF is free under the Community license for individuals and small organizations.
        QuestPDF.Settings.License = LicenseType.Community;

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IAccessGuard, AccessGuard>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IReceiptService, ReceiptService>();

        return services;
    }
}
