# Notes API

A RESTful notes API built with **.NET 8** and **ASP.NET Core**.

The project uses Entity Framework Core with SQL Server LocalDB, a layered
application architecture, and Swagger/OpenAPI for interactive documentation.

## Features

- Create, read, update, and delete notes
- Separate controller, service, repository, DTO, and entity layers
- Entity Framework Core database access
- SQL Server LocalDB connection for local development
- Swagger UI in the development environment
- CORS enabled for all origins
- GUID-based note identifiers

## Technology stack

- .NET 8
- ASP.NET Core Web API
- C#
- Entity Framework Core 8
- SQL Server LocalDB
- Swagger / OpenAPI

## Project structure

```text
Notes-App/
├── Notes.sln
├── .github/workflows/
│   └── ci.yml             # GitHub Actions CI workflow
└── Notes.API/
    ├── Controllers/       # HTTP endpoints
    ├── DTOs/              # API request and response models
    ├── Data/              # Entity Framework database context
    ├── Migrations/        # EF Core database migrations
    ├── Models/entities/   # Database entities
    ├── Repositories/      # Database access abstraction
    ├── Services/          # Application and business logic
    ├── Properties/        # Launch configuration
    ├── Program.cs         # Startup and dependency injection
    └── appsettings.json   # Database and application configuration
```

## Architecture

Requests move through the following layers:

```text
HTTP request
  -> NotesController
  -> NotesService
  -> NotesRepository
  -> NotesDbContext
  -> SQL Server LocalDB
```

- **Controllers** handle HTTP requests and status codes.
- **Services** map DTOs to entities and contain application logic.
- **Repositories** encapsulate Entity Framework queries and persistence operations.
- **DbContext** defines the database connection and `Notes` table.
- **DTOs** define the public request and response shapes.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB
- Visual Studio 2022 or Visual Studio Code

Verify the installed SDK:

```powershell
dotnet --version
```

## Database setup

The development connection string is configured in
`Notes.API/appsettings.json`:

```json
"NotesDbConnectionString": "Server=(localdb)\\mssqllocaldb;Database=NotesDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Apply the existing migration from the solution directory:

```powershell
dotnet ef database update --project .\Notes.API\Notes.API.csproj
```

If the Entity Framework CLI is not installed:

```powershell
dotnet tool install --global dotnet-ef --version 8.*
```

## Run the API

Restore dependencies and start the project:

```powershell
dotnet restore
dotnet run --project .\Notes.API\Notes.API.csproj
```

The default launch URLs are:

- Swagger UI: `http://localhost:5044/swagger`
- API base URL: `http://localhost:5044/api/Notes`
- HTTPS profile: `https://localhost:7287`

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/Notes` | Get all notes |
| `GET` | `/api/Notes/{id}` | Get a note by GUID |
| `POST` | `/api/Notes` | Create a note |
| `PUT` | `/api/Notes/{id}` | Update a note |
| `DELETE` | `/api/Notes/{id}` | Delete a note |

### Create or update a note

The request body contains only the editable note fields:

```json
{
  "title": "My note",
  "description": "Remember to review this note"
}
```

New notes receive a generated GUID and use `isVisible: true`. A response
contains:

```json
{
  "title": "My note",
  "description": "Remember to review this note",
  "isVisible": true,
  "id": "00000000-0000-0000-0000-000000000000"
}
```

Replace the example GUID with the GUID returned by the API or by `GET /api/Notes`.

## Build

Build the complete solution:

```powershell
dotnet build .\Notes.sln
```

## Continuous Integration

GitHub Actions runs `.github/workflows/ci.yml` on pull requests and pushes to
the `main` branch. The workflow uses .NET 8 on `ubuntu-latest` and verifies
the project in these steps:

1. Restore NuGet dependencies with `dotnet restore`
2. Check code formatting with `dotnet format --verify-no-changes`
3. Build the solution with `dotnet build --no-restore`
