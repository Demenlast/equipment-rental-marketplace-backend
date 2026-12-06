# Equipment Rental Marketplace — Backend

REST API for an equipment rental marketplace that allows users
to browse equipment, view equipment details, register and sign in.

## Team

- Denys Poltorak — Backend
- Andrii Radilo — Frontend

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- ASP.NET Core Identity
- Entity Framework Core
- PostgreSQL 17
- Docker Compose
- Swagger / OpenAPI

## Project Structure

```text
equipment-rental-marketplace-backend/
├── src/
│   ├── EquipmentRental.Api/
│   ├── EquipmentRental.Application/
│   ├── EquipmentRental.Domain/
│   └── EquipmentRental.Infrastructure/
├── tests/
│   └── EquipmentRental.Tests/
├── docs/
│   └── seed-equipment.sql
├── .env.example
├── .gitignore
├── docker-compose.yml
├── dotnet-tools.json
├── EquipmentRental.slnx
└── README.md
```

- **Api** — controllers, API endpoints and application configuration.
- **Application** — DTOs and application logic.
- **Domain** — domain entities.
- **Infrastructure** — database context, migrations and Identity.
- **Tests** — project for automated tests.
- **Docs** — additional project resources.

## Requirements

- .NET 10 SDK
- Docker Desktop
- Git

## Getting Started

All commands should be executed from the repository root.

### 1. Clone the repository

```powershell
git clone https://github.com/Demenlast/equipment-rental-marketplace-backend.git
cd equipment-rental-marketplace-backend
```

### 2. Restore dependencies and tools

```powershell
dotnet restore
dotnet tool restore
```

### 3. Configure PostgreSQL

Create a local `.env` file:

```powershell
Copy-Item .env.example .env
```

Open `.env` and set your PostgreSQL password:

```dotenv
POSTGRES_PASSWORD=YOUR_PASSWORD
```

The `.env` file is excluded from Git.

### 4. Start PostgreSQL

Make sure Docker Desktop is running.

```powershell
docker compose up -d
```

Check the container status:

```powershell
docker compose ps
```

Check database availability:

```powershell
docker compose exec postgres pg_isready -U equipment_user -d equipment_rental
```

### 5. Configure the database connection

The database connection is configured using .NET User Secrets.

Replace `YOUR_PASSWORD` with the password from your `.env` file.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=equipment_rental;Username=equipment_user;Password=YOUR_PASSWORD" --project src/EquipmentRental.Api
```

Database credentials must not be committed to the repository.

## Database Migrations

Set the development environment in PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

Apply all pending migrations:

```powershell
dotnet ef database update --project src/EquipmentRental.Infrastructure --startup-project src/EquipmentRental.Api
```

List available migrations:

```powershell
dotnet ef migrations list --project src/EquipmentRental.Infrastructure --startup-project src/EquipmentRental.Api
```

### Migration History

| Migration | Description |
|-----------|-------------|
| InitialCreate | Creates the Equipment table |
| AddIdentity | Creates ASP.NET Core Identity tables |

### Sample Equipment Data

After applying the migrations, insert sample equipment records:

```powershell
Get-Content -Raw docs/seed-equipment.sql | docker compose exec -T postgres psql -v ON_ERROR_STOP=1 -U equipment_user -d equipment_rental
```

The script adds five sample equipment records for testing the API.
Existing sample records with the same names are not inserted again.

## Running the API

Trust the local HTTPS development certificate:

```powershell
dotnet dev-certs https --trust
```

Build the solution:

```powershell
dotnet build
```

Start the application:

```powershell
dotnet run --project src/EquipmentRental.Api --launch-profile https
```

The API is available at:

- HTTPS: https://localhost:7274
- HTTP: http://localhost:5242

## API Documentation

Swagger UI:

https://localhost:7274/swagger

Application health check:

https://localhost:7274/health

## Equipment API

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/equipment | Get all equipment |
| GET | /api/equipment/{id} | Get equipment by ID |

Both endpoints retrieve data from PostgreSQL using
Entity Framework Core.

### Equipment Response Example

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

The equipment list endpoint returns an array of equipment objects.

### Response Codes

| Status | Description |
|--------|-------------|
| 200 OK | Successful request |
| 404 Not Found | Equipment with the specified ID does not exist |

## Authentication

Authentication is implemented using ASP.NET Core Identity
with Entity Framework Core and PostgreSQL.

### Authentication Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /api/auth/register | Register a new user |
| POST | /api/auth/login | Sign in |
| POST | /api/auth/refresh | Refresh access token |

### Registration

Send a POST request to `/api/auth/register`:

```json
{
  "email": "test@example.com",
  "password": "ExamplePassword123!"
}
```

Successful registration returns `200 OK`.

Passwords are hashed by ASP.NET Core Identity before
being stored in the database.

### Login

For token-based authentication, use:

```text
POST /api/auth/login?useCookies=false&useSessionCookies=false
```

Request body:

```json
{
  "email": "test@example.com",
  "password": "ExamplePassword123!"
}
```

Example response:

```json
{
  "tokenType": "Bearer",
  "accessToken": "<access_token>",
  "expiresIn": 3600,
  "refreshToken": "<refresh_token>"
}
```

The current implementation uses standard ASP.NET Core Identity
bearer and refresh tokens. These tokens are not JWT tokens.

### Authentication Response Codes

| Status | Description |
|--------|-------------|
| 200 OK | Successful registration or login |
| 400 Bad Request | Invalid registration data |
| 401 Unauthorized | Invalid login credentials |

## Manual API Testing

The following requests were tested using Swagger UI:

| Request | Expected Result |
|---------|-----------------|
| GET /api/equipment | 200 OK |
| GET /api/equipment/1 | 200 OK |
| GET /api/equipment/999 | 404 Not Found |
| POST /api/auth/register | 200 OK |
| POST /api/auth/login | 200 OK |
| POST /api/auth/login with invalid password | 401 Unauthorized |

Equipment records and registered users were also verified
directly in PostgreSQL.

## Stopping the Application

Press `Ctrl + C` to stop the ASP.NET Core application.

To stop the database container:

```powershell
docker compose down
```

Database data is preserved in the Docker volume.

## Frontend Integration

The API allows cross-origin requests from the local Next.js
development server.

- Frontend: http://localhost:3000
- Backend: https://localhost:7274
- Swagger: https://localhost:7274/swagger

CORS is configured for the frontend origin.

Both database migrations were successfully applied to a
clean PostgreSQL database. Equipment endpoints and Identity
registration and login were verified using Swagger.

## Frontend Repository

https://github.com/Anonim722/equipment-rental-marketplace