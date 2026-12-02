using CleanArchitecture.Domain.BookAggregate.Events;
using CleanArchitecture.Domain.BookAggregate.ValueObjects;
using CleanArchitecture.Domain.Common.Models;
using CleanArchitecture.Domain.Common.Results;

namespace CleanArchitecture.Domain.BookAggregate;

public sealed class Book : AuditableEntity<BookId>
{
    public string Name { get; private set; }

    public string Description { get; private set; }

    // EF Core uses this constructor. It sets Id and the audit values through the properties.
    private Book(string name, string description)
    {
        Name = name;
        Description = description;
    }

    // The only way to create a book. An invalid book never exists.
    public static Result<Book> Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Book>.Failure(BookErrors.NameRequired);
        }

        var book = new Book(name.Trim(), description.Trim())
        {
            Id = BookId.CreateUnique(),
        };

        book.RegisterDomainEvent(new BookCreatedEvent(book.Id, book.Name));

        return Result<Book>.Success(book);
    }
}
