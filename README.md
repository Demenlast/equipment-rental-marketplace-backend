# Equipment Rental Marketplace — Backend

REST API for an equipment rental marketplace.

## Team

- Denys Poltorak — Backend
- Andrii Radilo — Frontend

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Docker Compose
- Swagger / OpenAPI

## Requirements

- .NET 10 SDK
- Docker Desktop
- Git

## Getting Started

Clone the repository:

```bash
git clone https://github.com/Demenlast/equipment-rental-marketplace-backend.git
cd equipment-rental-marketplace-backend
```

Restore dependencies and local tools:

```bash
dotnet restore
dotnet tool restore
```

Create a `.env` file based on `.env.example` and set
the PostgreSQL password.

Start PostgreSQL:

```bash
docker compose up -d
```

Configure the database connection using .NET User Secrets.
Replace YOUR_PASSWORD with the password from `.env`.

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=equipment_rental;Username=equipment_user;Password=YOUR_PASSWORD" --project src/EquipmentRental.Api
```

## Database Migrations

Set the development environment in PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

Apply migrations:

```bash
dotnet ef database update --project src/EquipmentRental.Infrastructure --startup-project src/EquipmentRental.Api
```

## Running the API

Trust the local HTTPS certificate:

```bash
dotnet dev-certs https --trust
```

Start the application:

```bash
dotnet run --project src/EquipmentRental.Api --launch-profile https
```

## API Documentation

- Swagger: https://localhost:7274/swagger
- Health check: https://localhost:7274/health

## Frontend Repository

https://github.com/Anonim722/equipment-rental-marketplace


## Equipment API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/equipment | Get all equipment |
| GET | /api/equipment/{id} | Get equipment by ID |

Both endpoints retrieve data from PostgreSQL using
Entity Framework Core.

### Response codes

- 200 OK — successful request.
- 404 Not Found — equipment with the specified ID does not exist.

### Equipment response example

```json
{
  "id": 1,
  "name": "Bosch Professional Drill",
  "description": "Cordless professional drill",
  "category": "Power Tools",
  "pricePerDay": 15.00,
  "imageUrl": null,
  "isAvailable": true
}
```