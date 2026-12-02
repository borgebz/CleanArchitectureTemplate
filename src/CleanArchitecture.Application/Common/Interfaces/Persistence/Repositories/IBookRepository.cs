using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.BookAggregate.ValueObjects;

namespace CleanArchitecture.Application.Common.Interfaces.Persistence.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(BookId id, CancellationToken cancellationToken);

    Task<bool> ExistsWithNameAsync(string name, CancellationToken cancellationToken);

    // Adds the book to the unit of work. IUnitOfWork.SaveChangesAsync saves it.
    void Add(Book book);
}
