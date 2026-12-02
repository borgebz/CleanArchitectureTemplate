using CleanArchitecture.Application.Books.Commands.CreateBook;
using CleanArchitecture.Application.Books.Queries.GetBook;
using CleanArchitecture.Contracts.Books;
using CleanArchitecture.Domain.BookAggregate;
using CleanArchitecture.Domain.BookAggregate.ValueObjects;
using CleanArchitecture.Domain.Common.Results;

using Mediator;

using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Web.Controllers;

[Route("books")]
public sealed class BooksController(ISender sender) : ApiController
{
    [HttpPost(Name = "CreateBook")]
    public async Task<ActionResult<BookResponse>> CreateBook(
        CreateBookRequest request,
        CancellationToken cancellationToken)
    {
        // Request DTO (Contracts) → command (Application). The Domain never sees the DTO.
        var command = new CreateBookCommand(request.Name, request.Description);

        Result<Book> result = await sender.Send(command, cancellationToken);

        // 201 with a Location header that points to GetBook.
        return result.Match<ActionResult<BookResponse>>(
            book => CreatedAtRoute("GetBook", new { id = book.Id.Value }, ToResponse(book)),
            error => Problem(error));
    }

    [HttpGet("{id:guid}", Name = "GetBook")]
    public async Task<ActionResult<BookResponse>> GetBook(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetBookQuery(BookId.Create(id));

        Result<Book> result = await sender.Send(query, cancellationToken);

        // Match gets two functions. It runs only one of them, so Value is never read on a failure.
        return result.Match<ActionResult<BookResponse>>(
            book => Ok(ToResponse(book)),
            error => Problem(error));
    }

    private static BookResponse ToResponse(Book book)
    {
        return new BookResponse(
            book.Id.Value,
            book.Name,
            book.Description,
            book.Created,
            book.LastModified);
    }
}
