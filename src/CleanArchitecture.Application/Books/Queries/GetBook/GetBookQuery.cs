using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.BookAggregate.ValueObjects;
using CleanArchitecture.Domain.Common.Results;

using Mediator;

namespace CleanArchitecture.Application.Books.Queries.GetBook;

public record GetBookQuery(BookId BookId) : IQuery<Result<Book>>;
