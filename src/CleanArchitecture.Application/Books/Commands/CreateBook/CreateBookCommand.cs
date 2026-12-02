using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.Common.Results;

using Mediator;

namespace CleanArchitecture.Application.Books.Commands.CreateBook;

public record CreateBookCommand(string Name, string Description) : ICommand<Result<Book>>;
