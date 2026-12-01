using CleanArchitecture.Infrastructure.Persistence.Interceptors;

using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        // Add it to the DbContext options: options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>()).
        services.AddScoped<AuditableEntityInterceptor>();

        return services;
    }
}
