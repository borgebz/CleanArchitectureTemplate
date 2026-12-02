namespace CleanArchitecture.Contracts.Books;

public record CreateBookRequest(
    string Name,
    string Description);
