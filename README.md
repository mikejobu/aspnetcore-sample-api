# Property Maintenance Ticket API

A clean, modern **ASP.NET Core 8 Web API** sample: property maintenance
tickets with EF Core + SQL Server, JWT bearer authentication, DTO validation,
Swagger/OpenAPI, health checks, xUnit tests, Docker, and GitHub Actions CI.

## Architecture

```
src/MaintenanceApi/
  Program.cs            Minimal hosting: DI, JWT auth, Swagger, health checks
  Controllers/          TicketsController (authorized), AuthController (demo login)
  Services/             TicketService (business logic), TokenService (JWT issuing)
  Data/AppDbContext.cs  EF Core context + fluent model configuration
  Models/Entities.cs    Property, Unit, MaintenanceTicket, TicketComment
  Dtos/Dtos.cs          Request/response DTOs with DataAnnotations validation
tests/MaintenanceApi.Tests/   xUnit tests (EF Core InMemory)
Dockerfile / docker-compose.yml   API + SQL Server 2022
.github/workflows/ci.yml          Restore, build, test on push/PR
```

Design choices: controllers stay thin, business rules live in services,
entities never leak over the wire (DTOs only), enums persist as strings,
money/dates follow UTC conventions, and **no secrets are committed** — the
JWT signing key, connection string, and demo credentials all come from
environment variables or user-secrets.

## Endpoints

| Method | Route | Auth | Purpose |
|---|---|---|---|
| POST | `/api/auth/login` | — | Demo login, returns JWT |
| GET | `/api/tickets?status=Open` | Bearer | List tickets (optional status filter) |
| GET | `/api/tickets/{id}` | Bearer | Get one ticket |
| POST | `/api/tickets` | Bearer | Create ticket (validated) |
| PATCH | `/api/tickets/{id}/status` | Bearer | Update status / assignee |
| POST | `/api/tickets/{id}/comments` | Bearer | Add a comment |
| GET | `/health` | — | Health check (includes database) |
| GET | `/swagger` | — | Swagger UI (Development) |

## Run locally

Prerequisites: .NET 8 SDK and SQL Server (or Docker, below).

```bash
export Jwt__Key="replace-with-a-long-random-secret-at-least-32-chars"
export DemoUser__Email="manager@example.com"
export DemoUser__Password="choose-a-demo-password"
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=MaintenanceDb;User Id=sa;Password=<your-sa-password>;TrustServerCertificate=True"

dotnet restore
dotnet ef database update --project src/MaintenanceApi   # create schema (needs dotnet-ef)
dotnet run --project src/MaintenanceApi
# Swagger UI: https://localhost:<port>/swagger
```

## Run with Docker

```bash
export MSSQL_SA_PASSWORD="YourStrong!Passw0rd"
export JWT_KEY="replace-with-a-long-random-secret-at-least-32-chars"
export DEMO_PASSWORD="choose-a-demo-password"
docker compose up --build
# API: http://localhost:8080/swagger   Health: http://localhost:8080/health
```

## Tests

```bash
dotnet test
```

xUnit tests cover ticket creation (including unknown-unit rejection), status
transitions and completion timestamps, status filtering, comments, and JWT
issuing (including short-key rejection). CI runs restore/build/test on every
push and pull request.

## Production notes

The demo login checks configured credentials only — swap in ASP.NET Core
Identity or an external identity provider (e.g. Microsoft Entra ID) for real
deployments, terminate TLS at your host/reverse proxy, and store secrets in
Azure Key Vault or your platform's secret store.

## License

MIT — see [LICENSE](LICENSE).
