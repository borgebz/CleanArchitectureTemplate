using CleanArchitecture.Domain.Common.Results;

namespace CleanArchitecture.Domain.BookAggregate;

public static class BookErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Book.NotFound",
        "Book not found.");
}
