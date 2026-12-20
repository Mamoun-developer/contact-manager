# ContactManager.Api

A RESTful **Contact Management System** API built with **ASP.NET Core (.NET 10)**, **Entity Framework Core**, and **PostgreSQL**, following **Onion Architecture**.

## Architecture

The solution is structured into three projects:

- **`ContactManager.Core`**: Domain entities, enums (`PhoneType`, `AddressType`, `SocialPlatform`), DTOs, FluentValidation validators, repository/service interfaces, and business logic services. Zero database or web dependencies.
- **`ContactManager.Infra`**: EF Core `ApplicationDbContext`, Fluent API entity configurations (`IEntityTypeConfiguration<T>`), PostgreSQL migrations, database seeder, repositories, `UnitOfWork`, and `AddInfrastructureServices` DI registration.
- **`ContactManager.Api`**: ASP.NET Core Web API controllers (`ContactsController`, `GroupsController`), `GlobalExceptionMiddleware` (`ProblemDetails`), CORS configuration for Angular (`http://localhost:4200`), `JsonStringEnumConverter`, and Swagger/OpenAPI.

## Tech Stack

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10 + Npgsql (PostgreSQL)
- FluentValidation
- Swashbuckle (Swagger / OpenAPI)

## Getting Started

### 1. Configure Connection String
Update `ContactManager.Api/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=DBDalilAcademy;Username=postgres;Password=yourpassword"
  }
}
```

### 2. Apply Database Migrations
```powershell
dotnet ef database update --project ContactManager.Infra --startup-project ContactManager.Api
```

### 3. Run the API
```powershell
dotnet run --project ContactManager.Api
```
On startup, `DbSeeder` automatically seeds 4 groups (`Family`, `Work`, `Friends`, `VIP`) and 10 sample contacts if the database is empty.

## API Documentation

- **Swagger UI** (Development): `/swagger`
- **Frontend Endpoint & DTO Reference**: See [API_REFERENCE.md](./API_REFERENCE.md)
