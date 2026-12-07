# Equipment Rental Marketplace - Backend

REST API for an equipment rental marketplace that allows users to browse equipment, filter available items, view equipment details, register, sign in, confirm email addresses and reset passwords.

## Team

- Denys Poltorak - Backend
- Andrii Radilov - Frontend

## Live Deployment

The backend is deployed on SmarterASP.NET and connected to a hosted PostgreSQL database.

- Frontend: https://equipment-rental-marketplace-one.vercel.app
- API: https://demenlast-001-site1.dtempurl.com
- Swagger: https://demenlast-001-site1.dtempurl.com/swagger
- Health Check: https://demenlast-001-site1.dtempurl.com/health
- Equipment Catalog: https://demenlast-001-site1.dtempurl.com/api/equipment
- Available Equipment: https://demenlast-001-site1.dtempurl.com/api/equipment?onlyAvailable=true

## Features

- Equipment catalog
- Equipment details by ID
- Equipment availability status
- Server-side availability filtering
- Equipment photos via ImageUrl
- Email confirmation and password recovery via Brevo
- User registration
- User authentication
- Bearer token authentication
- Refresh tokens
- Protected user information endpoint
- PostgreSQL database
- Entity Framework Core migrations
- CORS for frontend integration
- Swagger API documentation
- Health check endpoint
- Automated controller tests

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- ASP.NET Core Identity
- Entity Framework Core
- PostgreSQL 17 (local development)
- Docker Compose
- Swagger / OpenAPI
- xUnit
- EF Core InMemory
- Brevo transactional email HTTPS API
- SmarterASP.NET / IIS
- Git and GitHub

## Project Structure

```text
equipment-rental-marketplace-backend/
|-- src/
|   |-- EquipmentRental.Api/
|   |   `-- Services/ (BrevoEmailSender.cs, ResendEmailSender.cs)
|   |-- EquipmentRental.Application/
|   |-- EquipmentRental.Domain/
|   `-- EquipmentRental.Infrastructure/
|-- tests/
|   `-- EquipmentRental.Tests/
|-- docs/
|   |-- seed-equipment.sql
|   |-- seed-equipment-more.sql
|   `-- set-equipment-images.sql
|-- .env.example
|-- .gitignore
|-- docker-compose.yml
|-- EquipmentRental.slnx
`-- README.md
```

- **Api** - controllers, endpoints and application configuration.
- **Application** - DTOs and application logic.
- **Domain** - domain entities.
- **Infrastructure** - database context, migrations and Identity.
- **Tests** - automated controller tests.
- **Docs** - additional project resources and sample data.

## Requirements

- .NET 10 SDK
- Docker Desktop
- Git

## Getting Started

All commands should be executed from the repository root using PowerShell.

### 1. Clone the Repository

```powershell
git clone https://github.com/Demenlast/equipment-rental-marketplace-backend.git

cd equipment-rental-marketplace-backend
```

### 2. Restore Dependencies and Tools

```powershell
dotnet restore

dotnet tool restore
```

### 3. Configure PostgreSQL

Create a local `.env` file:

```powershell
Copy-Item .env.example .env
```

Open `.env` and configure the PostgreSQL password:

```dotenv
POSTGRES_PASSWORD=YOUR_PASSWORD
```

Replace `YOUR_PASSWORD` with your own local database password.

The `.env` file is excluded from Git.

### 4. Start PostgreSQL

Make sure Docker Desktop is running.

```powershell
docker compose up -d

docker compose ps
```

Check database availability:

```powershell
docker compose exec postgres pg_isready -U equipment_user -d equipment_rental
```

### 5. Configure the Database Connection

The local database connection is configured using .NET User Secrets.

Replace `YOUR_PASSWORD` with the password configured in `.env`.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=equipment_rental;Username=equipment_user;Password=YOUR_PASSWORD" --project src/EquipmentRental.Api
```

Database credentials must never be committed to the repository.

## Database Migrations

Set the development environment:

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
|---|---|
| InitialCreate | Creates the Equipment table |
| AddIdentity | Creates ASP.NET Core Identity tables |

### Sample Equipment Data

After applying the migrations, insert sample equipment records:

```powershell
Get-Content -Raw docs/seed-equipment.sql | docker compose exec -T postgres psql -v ON_ERROR_STOP=1 -U equipment_user -d equipment_rental

Get-Content -Raw docs/seed-equipment-more.sql | docker compose exec -T postgres psql -v ON_ERROR_STOP=1 -U equipment_user -d equipment_rental
```

The first script adds five sample records and the second adds 19 additional records. Existing sample records with the same names are not inserted again.

### Original Sample Catalog

| Equipment | Category | Price Per Day | Available |
|---|---|---:|---|
| Epson Projector | Electronics | 25.00 | Yes |
| Canon EOS R6 | Photography | 45.00 | Yes |
| DJI Mini 4 Pro | Drones | 35.00 | Yes |
| Karcher K5 | Cleaning Equipment | 20.00 | No |
| Bosch Professional Drill | Power Tools | 15.00 | Yes |

After both scripts, the sample catalog contains 24 items: 21 available and 3 unavailable.

### Equipment Images

After both seed scripts, apply the image URLs:

```powershell
Get-Content -Raw docs/set-equipment-images.sql | docker compose exec -T postgres psql -v ON_ERROR_STOP=1 -U equipment_user -d equipment_rental
```

The script matches equipment by name, so IDs may differ between databases. Images are hosted by the frontend on Vercel. The sample catalog has 23 image URLs; Metabo Circular Saw intentionally has no image (`null`). The frontend should handle missing images.

## Email Service Configuration

`BrevoEmailSender` implements `IEmailSender<ApplicationUser>` and sends transactional emails through the Brevo HTTPS API. `ResendEmailSender` is retained as an alternative implementation, but Brevo is the active provider.

To test registration and email features locally, create a Brevo API key with transactional email access and verify a sender address. Configure these values using .NET User Secrets:

```powershell
$secureKey = Read-Host "Brevo API key" -AsSecureString
$apiKey = [System.Net.NetworkCredential]::new("", $secureKey).Password.Trim()
dotnet user-secrets set "Brevo:ApiKey" "$apiKey" --project src/EquipmentRental.Api
Remove-Variable apiKey, secureKey
$sender = Read-Host "Verified Brevo sender email"
dotnet user-secrets set "Brevo:FromEmail" "$sender" --project src/EquipmentRental.Api
```

Email configuration is required for successful email delivery. Catalog endpoints and controller tests do not require a Brevo key. Use a real email address you control for manual registration tests. Brevo may rewrite a free-mail sender address to its own sending domain. Never commit API keys.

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

The local API is available at:

- HTTPS: https://localhost:7274
- HTTP: http://localhost:5242
- Swagger: https://localhost:7274/swagger
- Health Check: https://localhost:7274/health

## Equipment API

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/equipment` | Get all equipment |
| GET | `/api/equipment?onlyAvailable=true` | Get available equipment only |
| GET | `/api/equipment?onlyAvailable=false` | Get all equipment |
| GET | `/api/equipment/{id}` | Get equipment details by ID |

The endpoints retrieve data from PostgreSQL using Entity Framework Core.

### Availability Filtering

The catalog endpoint supports an optional boolean query parameter:

```text
onlyAvailable
```

The default value is `false`.

When enabled, the API returns only equipment with `isAvailable` set to `true`.

The filter is applied at the database query level using Entity Framework Core.

Example:

```csharp
var query = _context.Equipment.AsNoTracking();

if (onlyAvailable)
{
    query = query.Where(e => e.IsAvailable);
}
```

### Equipment Response Example

```json
{
  "id": 1,
  "name": "Epson Projector",
  "description": "Full HD projector",
  "category": "Electronics",
  "pricePerDay": 25.00,
  "imageUrl": "https://equipment-rental-marketplace-one.vercel.app/equipment/epson-projector.jpg",
  "isAvailable": true
}
```

The equipment list endpoint returns an array of equipment objects.

### Unavailable Equipment Example

```json
{
  "id": 4,
  "name": "Karcher K5",
  "description": "High pressure washer",
  "category": "Cleaning Equipment",
  "pricePerDay": 20.00,
  "imageUrl": "https://equipment-rental-marketplace-one.vercel.app/equipment/karcher-k5.jpg",
  "isAvailable": false
}
```

These IDs correspond to the current hosted sample catalog.

### Response Codes

| Status | Description |
|---|---|
| 200 OK | Successful request |
| 400 Bad Request | Invalid query parameter |
| 404 Not Found | Equipment with the specified ID does not exist |

## Authentication

Authentication is implemented using ASP.NET Core Identity with Entity Framework Core and PostgreSQL.

### Authentication Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Sign in |
| POST | `/api/auth/refresh` | Refresh access token |
| GET | `/api/auth/manage/info` | Get authenticated user information |
| GET | `/api/auth/confirmEmail` | Confirm email using userId and code from the email link |
| POST | `/api/auth/resendConfirmationEmail` | Request another confirmation email |
| POST | `/api/auth/forgotPassword` | Request a password reset code |
| POST | `/api/auth/resetPassword` | Reset password using the emailed code |

### Registration

Send a POST request to:

```text
/api/auth/register
```

Example request body:

```json
{
  "email": "test@example.com",
  "password": "ExamplePassword123!"
}
```

Successful registration returns `200 OK`.

Passwords are hashed by ASP.NET Core Identity before being stored in the database.

The example credentials are for documentation only. Use a real address you control for email tests. Registration creates the user before sending the confirmation message; if delivery fails, the account may already exist. Use the resend endpoint instead of registering again.

### Login

For token-based authentication, use:

```text
POST /api/auth/login?useCookies=false&useSessionCookies=false
```

Example request body:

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

The access token is valid for 3600 seconds.

The current implementation uses ASP.NET Core Identity bearer and refresh tokens. These tokens are not JWT tokens.

### Protected Endpoint

To retrieve authenticated user information, send a GET request to:

```text
/api/auth/manage/info
```

Include the following HTTP header:

```http
Authorization: Bearer <access_token>
```

Example response:

```json
{
  "email": "test@example.com",
  "isEmailConfirmed": false
}
```

Requests without a valid access token return `401 Unauthorized`.

### Refresh Token

Send a POST request to:

```text
/api/auth/refresh
```

Request body:

```json
{
  "refreshToken": "<refresh_token>"
}
```

A successful request returns a new access token and refresh token.

### Authentication Response Codes

| Status | Description |
|---|---|
| 200 OK | Successful registration, login or authorized request |
| 400 Bad Request | Invalid registration data |
| 401 Unauthorized | Invalid credentials or missing/invalid access token |

### Email Confirmation and Password Recovery

Registration sends an HTML confirmation email. Open its link to confirm the address. The link targets the backend that processed the request (localhost in development or the public HTTPS API in production).

To resend confirmation or request a reset code, use the appropriate POST endpoint with:

```json
{
  "email": "YOUR_TEST_EMAIL"
}
```

For password recovery, the account must have a confirmed email. Copy the full reset code from the email and submit `POST /api/auth/resetPassword`:

```json
{
  "email": "YOUR_TEST_EMAIL",
  "resetCode": "CODE_FROM_EMAIL",
  "newPassword": "YOUR_NEW_TEST_PASSWORD"
}
```

Replace all placeholders with actual test values. Verify login with the new password. Invalid reset codes return 400. A 200 response from a resend or forgot-password request alone does not establish that a message was delivered; check the recipient inbox or provider logs.

Email confirmation is supported but is not mandatory for login (`RequireConfirmedEmail` is disabled). The frontend handles the recovery forms; Identity generates and validates the tokens.

## Frontend Integration

The frontend is developed using Next.js and communicates with the backend through REST API requests.

### Development Addresses

- Local Frontend: http://localhost:3000
- Hosted Frontend: https://equipment-rental-marketplace-one.vercel.app
- Local Backend: https://localhost:7274
- Hosted Backend: https://demenlast-001-site1.dtempurl.com

CORS is configured to allow requests from `http://localhost:3000` and `https://equipment-rental-marketplace-one.vercel.app`. The hosted origin must not have a trailing slash.

Additional frontend deployment origins must be explicitly configured if required.

### Axios Configuration Example

```typescript
import axios from "axios";

export const api = axios.create({
    baseURL: process.env.NEXT_PUBLIC_API_URL
});
```

Example `.env.local` configuration:

```dotenv
NEXT_PUBLIC_API_URL=https://demenlast-001-site1.dtempurl.com/api
```

The environment variable name must match the frontend configuration.

### Equipment Filtering Example

```typescript
const response = await api.get("/equipment", {
    params: {
        onlyAvailable: true
    }
});
```

The availability switch should send `onlyAvailable=true` when enabled and `onlyAvailable=false` when disabled.

### Authorized Request Example

```typescript
const response = await api.get("/auth/manage/info", {
    headers: {
        Authorization: `Bearer ${accessToken}`
    }
});
```

For token-based client logout, the frontend should remove its stored authentication tokens and reset the authentication state.

Client-side logout does not immediately revoke an already issued bearer token on the server.

## Automated Testing

The project includes six automated xUnit tests for `EquipmentController`.

The tests use EF Core InMemory with isolated test data and do not modify the development or production PostgreSQL databases.

Run all tests:

```powershell
dotnet test
```

### Test Coverage

| Test | Result |
|---|---|
| Get all equipment | Passed |
| Filter available equipment | Passed |
| Disable availability filter | Passed |
| Get available equipment details | Passed |
| Get unavailable equipment details | Passed |
| Return NotFound for a missing ID | Passed |

Latest verified test result (December 7, 2026):

```text
Total: 6
Passed: 6
Failed: 0
Skipped: 0
```

These tests verify controller logic. Real PostgreSQL queries and HTTP behavior are verified separately through manual API testing.

## Manual API Testing

The following API scenarios have been verified:

| Request | Expected Result |
|---|---|
| GET /health | 200 OK |
| GET /api/equipment | 200 OK, 24 items |
| GET /api/equipment?onlyAvailable=true | 200 OK, 21 items |
| GET /api/equipment?onlyAvailable=false | 200 OK, 24 items |
| GET /api/equipment/1 | 200 OK |
| GET /api/equipment/4 | 200 OK, unavailable item |
| GET /api/equipment/999 | 404 Not Found |
| POST /api/auth/register | 200 OK |
| POST /api/auth/login | 200 OK |
| POST /api/auth/login with invalid credentials | 401 Unauthorized |
| GET /api/auth/manage/info without token | 401 Unauthorized |
| GET /api/auth/manage/info with valid token | 200 OK |
| POST /api/auth/resendConfirmationEmail (local, Brevo) | 200 OK, email received |
| GET /api/auth/confirmEmail (hosted) | Email confirmed |
| POST /api/auth/forgotPassword (hosted, Brevo) | 200 OK, reset code received |

The item counts and specific equipment IDs refer to the current hosted sample catalog.

### Quick API Verification

To verify the hosted API:

```powershell
$baseUrl = "https://demenlast-001-site1.dtempurl.com"

curl.exe -i "$baseUrl/health"

curl.exe -i "$baseUrl/api/equipment"

curl.exe -i "$baseUrl/api/equipment?onlyAvailable=true"

curl.exe -i "$baseUrl/api/equipment?onlyAvailable=false"

curl.exe -i "$baseUrl/api/equipment/1"

curl.exe -i "$baseUrl/api/equipment/4"

curl.exe -i "$baseUrl/api/equipment/999"
```

For local verification, change `$baseUrl` to `https://localhost:7274`. Equipment IDs may differ between databases; select the appropriate IDs from the catalog.

## Production Deployment

The backend is deployed to SmarterASP.NET using IIS and ASP.NET Core.

Create a Release build:

```powershell
dotnet publish src/EquipmentRental.Api -c Release -o ./publish
```

Production configuration is provided through hosting environment variables.

| Variable | Description |
|---|---|
| ASPNETCORE_ENVIRONMENT | Production |
| ConnectionStrings__DefaultConnection | Hosted PostgreSQL connection string |
| Swagger__Enabled | Enables Swagger in production when set to true |
| Brevo__ApiKey | Secret Brevo API key |
| Brevo__FromEmail | Verified Brevo sender address |

Production database credentials are not stored in the repository.

Swagger is enabled automatically in Development and can be enabled explicitly in Production.

Apply database migrations to the target database before starting the API. Apply the three catalog SQL scripts as needed. Back up the current deployment, preserve the hosting configuration, and restart the IIS application pool after updating the application. Verify health, catalog counts, email delivery and the public confirmation URL.

## Security

- HTTPS communication
- Password hashing through ASP.NET Core Identity
- Bearer token authentication
- Protected user information endpoint
- Restricted CORS origins
- Local credentials stored using .NET User Secrets
- Production credentials stored in hosting configuration

Never commit database passwords, email API keys, access tokens, refresh tokens, password reset codes or private configuration files to GitHub. For a public production service, add rate limiting for email/authentication endpoints and review email failure handling and token persistence.

## Clean Setup Verification

To verify the project from a clean clone:

1. Clone the repository into a new directory.
2. Restore NuGet packages and local .NET tools.
3. Create and configure `.env`.
4. Start PostgreSQL using Docker Compose.
5. Configure the database connection using User Secrets.
6. Apply all migrations to a fresh local database.
7. Insert the sample equipment data using both seed scripts and apply set-equipment-images.sql. Configure Brevo User Secrets before testing email features.
8. Build the solution and run all automated tests.
9. Start the API and open Swagger.
10. Verify the catalog, availability filter and equipment details.
11. Register a test user, confirm email, request and use a reset code, and verify login and bearer authentication.
12. Connect the frontend and verify the complete user flow.

## Stopping the Application

Press `Ctrl + C` to stop the ASP.NET Core application.

To stop the database container:

```powershell
docker compose down
```

Database data is preserved in the Docker volume.

## Repositories

- Backend: https://github.com/Demenlast/equipment-rental-marketplace-backend
- Frontend: https://github.com/Anonim722/equipment-rental-marketplace

## Project Status

The backend is implemented, deployed and connected to PostgreSQL.

Equipment endpoints, availability filtering, registration, login and bearer authentication have been successfully verified on the hosted API.

All six automated controller tests passed on December 7, 2026.

The hosted API and local database contain 24 sample items (21 available and 3 unavailable). CORS preflight for the hosted Vercel frontend has been verified. The final project defense includes frontend integration verification and a clean-clone setup demonstration.

Email confirmation and password recovery email delivery through Brevo were verified on the hosted API on December 7, 2026. A complete password reset and subsequent login were verified locally with Resend; the final hosted reset/login and full frontend regression test remain to be completed. The latest clean-clone build and six tests passed before the email and image changes; a full clean setup of the final revision remains to be verified.
