using CleanArchitecture.Application.Common.Interfaces.Persistence.Repositories;
using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.BookAggregate.ValueObjects;

using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories;

// Uses Set<Book>() and not a DbSet property, so the DbContext does not name the sample.
public sealed class BookRepository(CleanArchitectureDbContext dbContext) : IBookRepository
{
    public Task<Book?> GetByIdAsync(BookId id, CancellationToken cancellationToken)
    {
        return dbContext.Set<Book>().FirstOrDefaultAsync(book => book.Id == id, cancellationToken);
    }

    public Task<bool> ExistsWithNameAsync(string name, CancellationToken cancellationToken)
    {
        return dbContext.Set<Book>().AnyAsync(book => book.Name == name, cancellationToken);
    }

    public void Add(Book book)
    {
        dbContext.Set<Book>().Add(book);
    }
}
