# Clean Architecture Solution template

<p align="center">
  <img src="docs/images/clean-architecture.png" alt="The Clean Architecture: Entities, Use Cases, Interface Adapters, Frameworks and Drivers" width="640">
</p>
<p align="center"><sub><a href="https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html">The Clean Architecture</a>, by Robert C. Martin.</sub></p>

A `dotnet new` template for a .NET Web API that uses Clean Architecture and DDD.

## Requirements

- .NET SDK 10.0.100 or later. `global.json` accepts any 10.0 feature band.

## Install

`dotnet new install` cannot install from a GitHub URL. Clone the repository, then install the template from the folder:

```bash
git clone https://github.com/borgebz/CleanArchitectureTemplate.git
```

```bash
dotnet new install ./CleanArchitectureTemplate
```

To get a newer version, run `git pull` in the folder. The template engine reads the folder each time, so you do not install it again.

To remove the template, run `dotnet new uninstall` with no arguments. It shows the uninstall command with the full path of your folder.

## Create a solution

```bash
dotnet new clean-architecture-solution -n Library -o Library
```

The template replaces the word `CleanArchitecture` in all file names, folder names and file contents.
In the example, `CleanArchitecture.Domain` becomes `Library.Domain`.
Lowercase forms change too: `cleanarchitecture` becomes `library`.

Do not create the solution inside the template folder. The template engine reads that folder each time,
so the next solution would contain the previous one.

## First run

Run these commands in the solution folder, in this order:

```bash
dotnet tool restore
```

```bash
dotnet build
```

```bash
dotnet ef migrations add Initial --project src/Library.Infrastructure --startup-project src/Library.Web
```

```bash
dotnet ef database update --project src/Library.Infrastructure --startup-project src/Library.Web
```

```bash
dotnet run --project src/Library.Web
```

- `dotnet tool restore` installs `dotnet-ef` from `dotnet-tools.json`.
- Build before `dotnet ef`. Without a build, `dotnet ef` fails with "project.assets.json not found".
- The template has no migrations. Each solution creates its own first migration.
- The database file is `Library.db` in the Web folder. The connection string is `ConnectionStrings:Database` in `appsettings.json`.

## Solution structure

<!-- Update this graph each time a ProjectReference in a .csproj changes. -->
```mermaid
%%{init: {"flowchart": {"curve": "basis", "nodeSpacing": 36, "rankSpacing": 56}}}%%
flowchart LR
    client(["HTTP client"]):::driver
    db[("SQLite")]:::driver

    web["<b>Web</b><br/>Controllers<br/>Composition root (Program.cs)"]:::adapter
    infra["<b>Infrastructure</b><br/>EF Core DbContext, repositories<br/>Value converters, interceptors"]:::adapter
    contracts["<b>Contracts</b><br/>Request and response DTOs"]:::adapter
    app["<b>Application</b><br/>Commands, queries, event handlers<br/>Ports (IUnitOfWork, repositories)"]:::usecase
    domain["<b>Domain</b><br/>Entities, value objects, strongly typed IDs<br/>Result, Error, domain events"]:::entity

    client -. HTTP .-> web
    web --> contracts
    web --> infra
    infra --> app
    app --> domain
    infra -. EF Core .-> db

    classDef entity fill:#FFFACD,stroke:#1F1F1F,stroke-width:2px,color:#1F1F1F
    classDef usecase fill:#F9B4B0,stroke:#1F1F1F,stroke-width:2px,color:#1F1F1F
    classDef adapter fill:#B4F5C8,stroke:#1F1F1F,stroke-width:2px,color:#1F1F1F
    classDef driver fill:#B6E4FA,stroke:#1F1F1F,stroke-width:2px,color:#1F1F1F
```

A solid arrow is a project reference. A dotted arrow is a call at runtime.
The colors are the same as the rings of the diagram at the top.

The dependencies point inward. The Domain does not know EF Core or HTTP.

Build settings are at the solution root:

- `global.json`: the SDK version.
- `Directory.Build.props`: the target framework, nullable reference types, warnings as errors.
- `Directory.Packages.props`: all package versions (Central Package Management). A `.csproj` has no `Version` attribute.
- `.editorconfig`: the code style.

## The Book sample

The template contains one sample feature, `Book`. It uses each part of the template once.
Copy its pattern for a new feature. Delete it when you do not need it.

| Request | Result |
| --- | --- |
| `POST /books` with `{"name": "Dune", "description": "..."}` | `201`, a `Location` header and the book |
| `POST /books` with a name that exists | `409`, code `Book.NameNotUnique` |
| `POST /books` with a blank name | `400`, code `Book.NameRequired` |
| `GET /books/{id}` | `200` and the book, or `404` with code `Book.NotFound` |

The flow of `POST /books`:

1. `BooksController` (Web) converts `CreateBookRequest` (Contracts) to `CreateBookCommand` (Application). It sends the command with Mediator.
2. `CreateBookCommandHandler` calls `Book.Create`. The domain rule "a book must have a name" returns a failed `Result`, not an exception.
3. The handler checks the rule "the name is unique". This rule needs other books, so it is in Application, not in the entity.
4. The handler adds the book with `IBookRepository` and saves once with `IUnitOfWork`.
5. `AuditableEntityInterceptor` sets `Created` and `LastModified` before the save.
6. `DispatchDomainEventsInterceptor` publishes `BookCreatedEvent` after the save. `BookCreatedEventHandler` writes a log line.
7. The controller converts the `Result` with `Match`: a success gives `201`, a failure gives `ProblemDetails`.

The sample files:

| Project | Files |
| --- | --- |
| Domain | `BookAggregate/`: `Book`, `BookId`, `BookErrors`, `Events/BookCreatedEvent` |
| Application | `Books/`: `CreateBook` command, `GetBook` query, `BookCreatedEventHandler`. `IBookRepository` in `Common/Interfaces/Persistence/Repositories/` |
| Infrastructure | `BookConfiguration`, `BookRepository`. The `IBookRepository` registration in `DependencyInjection.cs` |
| Contracts | `Books/`: `CreateBookRequest`, `BookResponse` |
| Web | `Controllers/BooksController` |

## Errors

A use case returns `Result<T>`. A failure has an `Error` with a code, a description and a type.
`ApiController.Problem(error)` converts the type to an HTTP status:

| `ErrorType` | Status |
| --- | --- |
| `Validation` | 400 |
| `NotFound` | 404 |
| `Conflict` | 409 |

The response is `ProblemDetails` (`application/problem+json`) with an extra `code` field.
An exception is for a bug only. The exception handler returns `500` for it.

## Domain events

1. An entity calls `RegisterDomainEvent` in a domain method.
2. `DispatchDomainEventsInterceptor` publishes the events with Mediator after `SaveChangesAsync`. If the save fails, no event is published.
3. A class in Application that implements `INotificationHandler<TEvent>` handles the event.

Save with `SaveChangesAsync`. A sync `SaveChanges` with domain events throws an exception before the save,
because it cannot wait for the async handlers.

An event holds IDs and values, not the entity.

## Audit

An entity that inherits `AuditableEntity<TId>` gets `Created` and `LastModified`.
`AuditableEntityInterceptor` sets them before each save, with `TimeProvider`. The setters are private.
`CreatedBy` and `LastModifiedBy` are always empty, because the template has no users.

## Database

The template uses SQLite. Some parts were made for SQLite. Other database engines do not need all of them.

### The UTC converter

Rule: all dates in the code are UTC. Use `TimeProvider.GetUtcNow()` or `DateTime.UtcNow`. Do not use `DateTime.Now`.

The problem: a `DateTime` has a `Kind` (`Utc`, `Local` or `Unspecified`). SQLite stores a date as text with no time zone. On read, EF Core returns `DateTimeKind.Unspecified`. Then JSON writes the date with no `Z`, and a client reads it as local time.

The fix: `UtcDateTimeConverter` marks each date as UTC on read. On write, it converts a `Local` value to UTC.

Other engines:

| Engine and column type                         | `Kind` on read | Converter                       |
| ---------------------------------------------- | -------------- | ------------------------------- |
| SQLite (text)                                  | `Unspecified`  | Necessary                       |
| SQL Server `datetime2`                         | `Unspecified`  | Necessary                       |
| PostgreSQL `timestamp with time zone` (Npgsql) | `Utc`          | Not necessary. It does no harm. |

## Not in the template yet

- Input validation (FluentValidation and a pipeline behavior).
- Test projects.
- A CI workflow that creates, builds and tests a solution from the template.
- A parameter to create a solution without the Book sample.
- Users, so `CreatedBy` and `LastModifiedBy` stay empty.
