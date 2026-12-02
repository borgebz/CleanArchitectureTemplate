using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.BookAggregate.ValueObjects;

namespace CleanArchitecture.Application.Common.Interfaces.Persistence.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(BookId id, CancellationToken cancellationToken);
}
