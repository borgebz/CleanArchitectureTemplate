using CleanArchitecture.Application.Common.Interfaces.Persistence;
using CleanArchitecture.Domain.Common.Interfaces;
using CleanArchitecture.Domain.Common.Models;
using CleanArchitecture.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence;

public class CleanArchitectureDbContext(
    DbContextOptions<CleanArchitectureDbContext> options)
    : DbContext(options), IUnitOfWork
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CleanArchitectureDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        // DateTime conversions for SQLite DB
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();

        // Store each strongly typed ID as its Guid value, and each enum as its name
        foreach (var t in typeof(IDomainAssemblyMarker).Assembly.GetTypes())
        {
            if (IsStronglyTypedId(t))
            {
                var convertType = typeof(StronglyTypedIdConverter<>).MakeGenericType(t);
                configurationBuilder.Properties(t).HaveConversion(convertType);
            }
            else if (t.IsEnum)
            {
                configurationBuilder.Properties(t).HaveConversion<string>();
            }
        }

        // Ignore property DomainEvents
        configurationBuilder.IgnoreAny<IReadOnlyCollection<IDomainEvent>>();
    }

    private static bool IsStronglyTypedId(Type type)
    {
        if (type.IsAbstract || type.IsInterface)
        {
            return false;
        }

        foreach(var i in type.GetInterfaces())
        {
            if (i.IsGenericType
                && i.GetGenericTypeDefinition() == typeof(IStronglyTypedId<>))
            {
                return true;
            }
        }

        return false;
    }
}