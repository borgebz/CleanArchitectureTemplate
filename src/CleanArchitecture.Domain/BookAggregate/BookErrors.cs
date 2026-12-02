using CleanArchitecture.Domain.Common.Results;

namespace CleanArchitecture.Domain.BookAggregate;

public static class BookErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Book.NotFound",
        "Book not found.");

    public static readonly Error NameRequired = Error.Validation(
        "Book.NameRequired",
        "A book must have a name.");

    public static readonly Error NameNotUnique = Error.Conflict(
        "Book.NameNotUnique",
        "A book with this name already exists.");
}
