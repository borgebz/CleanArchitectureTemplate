using CleanArchitecture.Application.Common.Interfaces.Persistence;
using CleanArchitecture.Application.Common.Interfaces.Persistence.Repositories;
using CleanArchitecture.Infrastructure.Persistence;
using CleanArchitecture.Infrastructure.Persistence.Interceptors;
using CleanArchitecture.Infrastructure.Persistence.Repositories;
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
            options.UseSqlite(configuration.GetConnectionString("Database"));
            options.AddInterceptors(
                servicesProvider.GetRequiredService<AuditableEntityInterceptor>(),
                servicesProvider.GetRequiredService<DispatchDomainEventsInterceptor>());
        });

        services.AddScoped<AuditableEntityInterceptor>();

        // Scoped, because IPublisher is scoped (Mediator ServiceLifetime.Scoped in Web).
        services.AddScoped<DispatchDomainEventsInterceptor>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CleanArchitectureDbContext>());

        services.AddScoped<IBookRepository, BookRepository>();

        return services;
    }
}
