# Clean Architecture Solution template

<p align="center">
  <img src="docs/images/clean-architecture.png" alt="The Clean Architecture: Entities, Use Cases, Interface Adapters, Frameworks and Drivers" width="640">
</p>
<p align="center"><sub>The Clean Architecture, by Robert C. Martin.</sub></p>

A `dotnet new` template for a .NET Web API that uses Clean Architecture and DDD.

## Requirements

- .NET SDK 10.0.100 or later. `global.json` accepts any 10.0 feature band.

## Install

From a local folder:

```bash
dotnet new install <path-to-this-repository>
```

## Create a solution

```bash
dotnet new clean-architecture-solution -n Library -o Library
```

The template replaces the word `CleanArchitecture` in all file names, folder names and file contents.
In the example, `CleanArchitecture.Domain` becomes `Library.Domain`.
Lowercase forms change too: `cleanarchitecture` becomes `library`.

## Solution structure

<!-- Update this graph each time a ProjectReference in a .csproj changes. -->
```mermaid
%%{init: {"flowchart": {"curve": "basis", "nodeSpacing": 36, "rankSpacing": 56}}}%%
flowchart LR
    client(["HTTP client"]):::driver
    db[("SQLite")]:::driver

    web["<b>Web</b><br/>Minimal API endpoints<br/>Composition root (Program.cs)"]:::adapter
    infra["<b>Infrastructure</b><br/>EF Core DbContext<br/>Value converters, interceptors"]:::adapter
    contracts["<b>Contracts</b><br/>Request and response DTOs"]:::adapter
    app["<b>Application</b><br/>Use cases<br/>Ports (IUnitOfWork)"]:::usecase
    domain["<b>Domain</b><br/>Entities, value objects, strongly typed IDs<br/>Result, Error, domain events"]:::entity

    client -. HTTP .-> web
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
