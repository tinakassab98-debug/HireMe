# HireMe

ASP.NET Core Web API (.NET 10) for analyzing job profiles.

## Architecture

| Project | Folder | Role |
|---|---|---|
| HireMe.Domains | ClassLibrary1 | Entities, Enums, `IRepository` |
| HireMe.Utils | ClassLibrary2 | Constants, `ClaimsProvider`, `PredicateBuilder` |
| HireMe.Application | ClassLibrary3 | Services, DTOs, Input models, FluentValidation validators |
| HireMe.MSSQL.Data | ClassLibrary4 | `AppDbContext`, `Repository<T>`, Migrations |
| HireMe.Api | WebApplication1 | Controllers, Request/Response models |

Flow: Request -> ValidationModel -> Validator -> InputModel -> Service -> DTO -> Response.

## Requirements

- .NET 10 SDK
- SQL Server LocalDB (installed with Visual Studio)

\## Requirements



\- .NET 10 SDK

\- SQL Server LocalDB (installed with Visual Studio)



\## Setup



# HireMe

ASP.NET Core Web API (.NET 10) for analyzing job profiles.

## Architecture

| Project | Folder | Role |
|---|---|---|
| HireMe.Domains | ClassLibrary1 | Entities, Enums, `IRepository` |
| HireMe.Utils | ClassLibrary2 | Constants, `ClaimsProvider`, `PredicateBuilder` |
| HireMe.Application | ClassLibrary3 | Services, DTOs, Input models, FluentValidation validators |
| HireMe.MSSQL.Data | ClassLibrary4 | `AppDbContext`, `Repository<T>`, Migrations |
| HireMe.Api | WebApplication1 | Controllers, Request/Response models |

Flow: Request -> ValidationModel -> Validator -> InputModel -> Service -> DTO -> Response.

## Requirements

- .NET 10 SDK
- SQL Server LocalDB (installed with Visual Studio)

## Setup

1. Set the JWT secret key (stored in user-secrets, not in the repository):

```
dotnet user-secrets set "Jwt:Key" "put-a-long-random-key-of-at-least-32-characters" --project WebApplication1
```

2. Run the API. The database is created and the migrations are applied automatically on startup:

```
dotnet run --project WebApplication1
```

3. Open Swagger: https://localhost:7164/swagger

## Endpoints

| Method | Route | Description |
|---|---|---|
| POST | `/api/user` | Register a user |
| POST | `/api/user/login` | Login (returns the JWT in `token`, and also sets it in a cookie named `token`) |
| GET | `/api/user/me` | Current user (requires login) |
| POST | `/api/analysis/profile` | Analyze a profile text (requires login) |

Authenticated requests can send the token as `Authorization: Bearer <token>`.

## Notes

- Password rules: at least 8 characters, with an uppercase letter, a lowercase letter, a digit and a special character.
- Phone number format: international, for example `+96170123456`.
- Roles `Admin` and `Member` are seeded by the migration. New users get `Member`.