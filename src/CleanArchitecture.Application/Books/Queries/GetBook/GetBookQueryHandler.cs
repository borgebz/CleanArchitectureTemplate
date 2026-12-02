using CleanArchitecture.Application.Common.Interfaces.Persistence.Repositories;
using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.Common.Results;

using Mediator;

namespace CleanArchitecture.Application.Books.Queries.GetBook;

public sealed class GetBookQueryHandler(IBookRepository bookRepository)
    : IQueryHandler<GetBookQuery, Result<Book>>
{
    public async ValueTask<Result<Book>> Handle(GetBookQuery query, CancellationToken cancellationToken)
    {
        Book? book = await bookRepository.GetByIdAsync(query.BookId, cancellationToken);

        return book is null
            ? Result<Book>.Failure(BookErrors.NotFound)
            : Result<Book>.Success(book);
    }
}
