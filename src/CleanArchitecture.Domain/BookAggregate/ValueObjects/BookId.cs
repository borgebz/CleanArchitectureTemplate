using CleanArchitecture.Domain.Common.Interfaces;

namespace CleanArchitecture.Domain.BookAggregate.ValueObjects;

public sealed record BookId : IStronglyTypedId<BookId>
{
    public Guid Value { get; }

    private BookId(Guid value)
    {
        Value = value;
    }

    public static BookId Create(Guid value)
    {
        return new BookId(value);
    }

    public static BookId CreateUnique()
    {
        return new BookId(Guid.NewGuid());
    }
}
