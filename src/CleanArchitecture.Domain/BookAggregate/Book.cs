using CleanArchitecture.Domain.BookAggregate.ValueObjects;
using CleanArchitecture.Domain.Common.Models;

namespace CleanArchitecture.Domain.BookAggregate;

public sealed class Book : EntityBase<BookId>
{
    public string Name { get; private set; }

    public string Description { get; private set; }

    // EF Core uses this constructor. It sets Id through the property.
    private Book(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public static Book Create(string name, string description)
    {
        return new Book(name, description)
        {
            Id = BookId.CreateUnique(),
        };
    }
}
