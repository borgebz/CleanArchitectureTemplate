using CleanArchitecture.Domain.Common.Models;

using Mediator;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CleanArchitecture.Infrastructure.Persistence.Interceptors;

// Publishes the domain events of the saved entities after EF Core saves the changes.
// After the save, so a handler never reacts to a change that the database did not keep.
public sealed class DispatchDomainEventsInterceptor(IPublisher publisher) : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        await DispatchDomainEventsAsync(eventData.Context, cancellationToken);

        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    // Publishing is async. A sync SaveChanges cannot wait for it safely, so it must not have events.
    // The check runs before the save, so nothing is saved when it fails.
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        bool hasDomainEvents = eventData.Context is not null
            && eventData.Context.ChangeTracker
                .Entries<IHasDomainEvents>()
                .Any(entry => entry.Entity.DomainEvents.Count > 0);

        if (hasDomainEvents)
        {
            throw new InvalidOperationException(
                "Domain events cannot be published by a sync save. Use SaveChangesAsync.");
        }

        return base.SavingChanges(eventData, result);
    }

    private async Task DispatchDomainEventsAsync(DbContext? context, CancellationToken cancellationToken)
    {
        if (context is null)
        {
            return;
        }

        // Take and clear the events first. If a handler saves again, the same events are not published twice.
        List<IDomainEvent> domainEvents = TakeDomainEvents(context);

        foreach (IDomainEvent domainEvent in domainEvents)
        {
            await publisher.Publish(domainEvent, cancellationToken);
        }
    }

    private static List<IDomainEvent> TakeDomainEvents(DbContext context)
    {
        List<IHasDomainEvents> entities = context.ChangeTracker
            .Entries<IHasDomainEvents>()
            .Select(entry => entry.Entity)
            .Where(entity => entity.DomainEvents.Count > 0)
            .ToList();

        List<IDomainEvent> domainEvents = entities
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        foreach (IHasDomainEvents entity in entities)
        {
            entity.ClearDomainEvents();
        }

        return domainEvents;
    }
}
