using CleanArchitecture.Domain.BookAggregate.ValueObjects;
using CleanArchitecture.Domain.Common.Models;

namespace CleanArchitecture.Domain.BookAggregate.Events;

// An event holds IDs and values, not the entity. A handler reads the entity again if it needs more.
public sealed class BookCreatedEvent(BookId bookId, string name) : DomainEventBase
{
    public BookId BookId { get; } = bookId;

    public string Name { get; } = name;
}
