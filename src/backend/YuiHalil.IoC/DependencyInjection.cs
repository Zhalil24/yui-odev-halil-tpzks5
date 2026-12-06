using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using YuiHalil.Bll;
using YuiHalil.Dal;
using YuiHalil.Dal.Context;
using YuiHalil.Dal.Repositories.Interfaces;

namespace YuiHalil.IoC;

public static class DependencyInjection
{
    public static IServiceCollection AddDal(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        TypeAdapterConfig.GlobalSettings.Scan(typeof(BllAssemblyMarker).Assembly);

        return services;
    }
}
