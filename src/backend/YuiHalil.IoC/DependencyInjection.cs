using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using YuiHalil.Bll;
using YuiHalil.Bll.Services;
using YuiHalil.Bll.Services.Interfaces;
using YuiHalil.Dal;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories;
using YuiHalil.Dal.Repositories.Interfaces;

namespace YuiHalil.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddDal(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();

        return services;
    }

    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        TypeAdapterConfig.GlobalSettings.Scan(typeof(BllAssemblyMarker).Assembly);

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
