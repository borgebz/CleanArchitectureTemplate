using CleanArchitecture.Application.Common.Interfaces.Persistence;
using CleanArchitecture.Application.Common.Interfaces.Persistence.Repositories;
using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.Common.Results;

using Mediator;

namespace CleanArchitecture.Application.Books.Commands.CreateBook;

public sealed class CreateBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    : ICommandHandler<CreateBookCommand, Result<Book>>
{
    public async ValueTask<Result<Book>> Handle(CreateBookCommand command, CancellationToken cancellationToken)
    {
        // Domain rule: the entity checks its own values.
        Result<Book> result = Book.Create(command.Name, command.Description);

        if (result.IsFailure)
        {
            return result;
        }

        Book book = result.Value;

        // Application rule: it needs data from other books, so the entity cannot check it alone.
        if (await bookRepository.ExistsWithNameAsync(book.Name, cancellationToken))
        {
            return Result<Book>.Failure(BookErrors.NameNotUnique);
        }

        bookRepository.Add(book);

        // One save for the use case. The interceptors set the audit values and publish BookCreatedEvent.
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }
}
