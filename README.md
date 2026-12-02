# Notes API

A RESTful notes API built with **.NET 8** and **ASP.NET Core Web API**.

The application uses **Entity Framework Core 8** for database access, SQL Server LocalDB as the development database, and Swagger/OpenAPI for interactive API documentation.

## Technology stack

- **.NET 8**
- **ASP.NET Core Web API**
- **C#**
- **Entity Framework Core 8**
- **SQL Server LocalDB**
- **Swagger / OpenAPI**

## Project structure

```text
Notes-App/
├── Notes.sln
└── Notes.API/
    ├── Controllers/       # HTTP endpoints
    ├── DTOs/              # Request and response models
    ├── Data/              # Entity Framework database context
    ├── Migrations/        # EF Core database migrations
    ├── Models/entities/   # Database entities
    ├── Services/          # Business logic
    ├── Program.cs         # Application startup and dependency injection
    └── appsettings.json   # Database and application configuration
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (included with some Visual Studio installations)
- Visual Studio 2022 or Visual Studio Code

Verify the SDK:

```powershell
dotnet --version
```

## Database configuration

The default connection string in `Notes.API/appsettings.json` uses LocalDB:

```json
"NotesDbConnectionString": "Server=(localdb)\\mssqllocaldb;Database=NotesDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Apply the existing migration:

```powershell
dotnet ef database update --project .\Notes.API\Notes.API.csproj
```

If the EF Core command is unavailable, install the tool:

```powershell
dotnet tool install --global dotnet-ef --version 8.*
```

## Run the API

From the solution directory:

```powershell
dotnet restore
dotnet run --project .\Notes.API\Notes.API.csproj
```

Then open Swagger UI:

- HTTP: `http://localhost:5044/swagger`
- HTTPS: `https://localhost:7287/swagger`

## API endpoints

The API is available below the `/api/Notes` route.

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/Notes` | Get all notes |
| `GET` | `/api/Notes/{id}` | Get a note by GUID |
| `POST` | `/api/Notes` | Create a note |
| `PUT` | `/api/Notes/{id}` | Update a note |
| `DELETE` | `/api/Notes/{id}` | Delete a note |

Example request body:

```json
{
  "title": "My note",
  "description": "Remember to review this note",
  "isVisible": true
}
```

The response also includes the note's generated `id`.
