using CleanArchitecture.Application.Common.Interfaces.Persistence;
using CleanArchitecture.Infrastructure.Persistence;
using CleanArchitecture.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistence(configuration);

        services.AddSingleton(TimeProvider.System);

        return services;
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CleanArchitectureDbContext>((servicesProvider, options) =>
        {
            options.UseSqlite(configuration.GetConnectionString("Database:ConnectionString"));
            options.AddInterceptors(servicesProvider.GetRequiredService<AuditableEntityInterceptor>());
        });
        
        services.AddScoped<AuditableEntityInterceptor>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CleanArchitectureDbContext>());

        return services;
    }
}
