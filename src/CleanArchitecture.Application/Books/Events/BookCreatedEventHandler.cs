using CleanArchitecture.Domain.BookAggregate.Events;

using Mediator;

using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Application.Books.Events;

// Runs after the book is saved. Replace the log with a real reaction, for example a notification.
public sealed class BookCreatedEventHandler(ILogger<BookCreatedEventHandler> logger)
    : INotificationHandler<BookCreatedEvent>
{
    public ValueTask Handle(BookCreatedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Book {BookId} was created with the name {Name}.",
            notification.BookId.Value,
            notification.Name);

        return ValueTask.CompletedTask;
    }
}
