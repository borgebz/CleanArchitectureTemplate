namespace CleanArchitecture.Contracts.Books;

public record BookResponse(
    Guid Id,
    string Name,
    string Description,
    DateTime Created,
    DateTime LastModified);
