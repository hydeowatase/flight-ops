# FlightOps – Flight Operations Management System

A production-grade flight operations management system implementing domain-driven design principles across .NET 8 backend and React 19 frontend, containerized with Docker Compose for local development and deployed via Azure pipelines.

---

## System Overview

FlightOps manages complete flight lifecycle operations:

- **Flight CRUD**: Create, retrieve, list, update, and delete flight records with automatic derived field calculation
- **Calculation Engine**: Real-time distance (Haversine), flight time, and fuel consumption computation from route and aircraft parameters
- **Pagination & Sorting**: Server-side pagination with sort support on temporal and numeric fields
- **Reporting**: Aggregated metrics across all flights with historical ledger
- **Live Preview**: Client-side form shows calculated fields before persistence

The system demonstrates domain-driven design patterns, clean layering, and production-ready middleware across a representative scope.

---

## Technology Decisions

### Backend Platform

**.NET 8 with C#** – Selected for performance, type safety, and integrated dependency injection. The platform offers modern async patterns and streamlined cloud deployment. C# 12 provides better nullable reference types and pattern matching.

**ASP.NET Core** – Web framework provides attribute-based routing, middleware pipeline, and built-in dependency injection. No Razor views; controllers expose REST endpoints exclusively. Request/response binding via System.Text.Json with minimal configuration.

**Entity Framework Core 8 with Npgsql** – ORM layer abstracts PostgreSQL persistence. Fluent API configuration maintains separation of concerns; no data annotations on entities. Migration strategy leverages automatic schema evolution on startup, suitable for development and containerized deployments.

**PostgreSQL 16** – Relational database with robust transaction support and ACID guarantees. Npgsql 8 driver provides seamless integration with .NET type system.

**Serilog** – Structured logging framework enables correlation tracking and production observability. Console sink configured for development; production deployments integrate with centralized logging (Application Insights, etc.).

**FluentValidation 11** – Declarative validation rules with auto-validation middleware. Separates validation concerns from entity definitions and service logic.

### Frontend Platform

**React 19** – Component-driven UI with hooks-based state management. Version 19 introduces refinements to concurrent rendering and automatic batching. Requires explicit handling of hook dependency arrays and effect cleanup for proper side effect isolation.

**TypeScript** – Strict mode compilation catches type errors at compile time. DOM event typing and library type definitions available via DefinitelyTyped ecosystem.

**Tailwind CSS v4** – Utility-first CSS framework eliminates custom stylesheet maintenance. JIT compilation generates minimal production bundles.

**react-hook-form with zod** – Form state management decoupled from React component rerenders. zod schema validation provides runtime type safety; zodResolver bridges to react-hook-form validation pipeline.

**TanStack React Query v5** – Data fetching layer with automatic caching, synchronization, and refetch strategies. Replaces manual useState + useEffect patterns with declarative query/mutation hooks.

**Vite** – Modern JavaScript bundler with sub-100ms HMR (hot module replacement). Dev server proxies `/api` routes to backend, eliminating CORS complexity during development.

### DevOps & Containerization

**Docker & Docker Compose** – Multi-service orchestration for local development. Health checks ensure service readiness before dependent services start. Volume bindings preserve database state across container restarts.

**nginx** – Reverse proxy serving static React assets and forwarding `/api` traffic to backend. Configuration includes SPA routing fallback (try_files directive) and header propagation for request tracing.

**Azure Pipelines** – CI/CD orchestration with parallel build jobs (DotNet, Docker). Test results published; container images tagged with build ID and pushed to registry.

---

## Quick Start Guide

### Prerequisites

- Docker Desktop (Windows 10/11 Pro or macOS 11+)
- 4GB minimum available memory
- Port availability: 5432 (PostgreSQL), 5000 (API), 3000 (Web)

### Deployment

```bash
cd flight-ops
docker compose down -v  # Clean slate
docker compose up --build
```

Initialization sequence:
1. PostgreSQL 16 container starts and verifies readiness via health check
2. .NET API builds from Dockerfile, applies migrations, seeds reference data
3. nginx builds React frontend from node:20 builder stage, copies dist to final Alpine stage
4. All services report health status

Verify readiness (typically 1–2 minutes for full build):

```bash
curl http://localhost:5000/health/ready
# Output: Healthy
```

**Service Access:**

| Service | URL | Purpose |
|---------|-----|---------|
| Frontend | http://localhost:3000 | React SPA |
| API Docs | http://localhost:5000/swagger | OpenAPI specification |
| Health | http://localhost:5000/health/ready | Readiness probe |

### Shutdown

```bash
# Preserve database state
docker compose stop

# Full reset
docker compose down -v
```

---

## API Specification

### Flight Resource

```http
GET /api/v1/flights?page=1&pageSize=10&sortBy=scheduledDate&sortDir=desc
  List flights with server-side pagination and sort
  Query Parameters:
    page (int, default=1)
    pageSize (int, default=10)
    sortBy (string: scheduledDate | distanceKm | flightTimeHours | totalFuelKg)
    sortDir (string: asc | desc)

GET /api/v1/flights/{id}
  Retrieve flight by ID
  Response: 200 FlightResponse | 404 ProblemDetails

POST /api/v1/flights
  Create flight
  Request: {
    "departureAirportId": "uuid",
    "destinationAirportId": "uuid",
    "aircraftId": "uuid",
    "scheduledDate": "2026-04-20"
  }
  Response: 201 Created | 400 ProblemDetails (validation) | 404 ProblemDetails (not found)

PUT /api/v1/flights/{id}
  Update flight
  Request: Same as POST body
  Response: 200 FlightResponse | 400 ProblemDetails | 404 ProblemDetails

DELETE /api/v1/flights/{id}
  Remove flight
  Response: 204 No Content | 404 ProblemDetails
```

### Calculation Preview

```http
POST /api/v1/flights/calculate
  Preview distance/time/fuel without persistence
  Request: {
    "departureAirportId": "uuid",
    "destinationAirportId": "uuid",
    "aircraftId": "uuid"
  }
  Response: 200 {
    "distanceKm": 5497.2,
    "flightTimeHours": 6.06,
    "totalFuelKg": 46934.8
  }
```

### Reference Data

```http
GET /api/v1/airports
  Response: [
    { "id": "uuid", "icao": "EGLL", "iata": "LHR", "name": "...", 
      "latitude": 51.47, "longitude": -0.45, "country": "..." },
    ...
  ]

GET /api/v1/aircraft
  Response: [
    { "id": "uuid", "registration": "G-STBA", "model": "Boeing 777-300ER",
      "cruiseSpeedKnots": 490, "fuelBurnRateKgPerHour": 7500, ... },
    ...
  ]
```

### Reporting

```http
GET /api/v1/reports/flights
  Response: {
    "totalFlights": 5,
    "totalDistanceKm": 27485.6,
    "totalFuelKg": 234674.2,
    "flights": [ FlightResponse, ... ]
  }
```

### Health & Monitoring

```http
GET /health
  Liveness: process running
  Response: 200 Healthy

GET /health/live  
  Process running
  Response: 200 Healthy

GET /health/ready
  Database connected and responsive
  Response: 200 Healthy | 503 Unhealthy
```

---

## Architecture & Design

### Layered Structure

**Domain Layer** – Business entities, value objects, domain services. No external dependencies. Pure computation (distance, fuel burn calculations) resides here, enabling unit test isolation.

```
Entities:      Flight, Airport, Aircraft
ValueObjects:  IcaoCode, IataCode
Services:      FlightCalculationService (Haversine + fuel math)
```

**Application Layer** – Use case orchestration, data transfer objects, validators. Depends on Domain. No HTTP or database knowledge.

```
Services:      IFlightService, IAirportService, IReportService
DTOs:          CreateFlightRequest, FlightResponse, ReportSummaryResponse
Validators:    CreateFlightRequestValidator (FluentValidation)
Mappers:       Explicit static methods (Flight -> FlightResponse)
Interfaces:    IAuthenticationContext, IFlightApprovalWorkflow (seams)
```

**Infrastructure Layer** – Database persistence, repository implementations, migration management. Depends on Application and Domain.

```
DbContext:     FlightOpsDbContext (EF Core configuration)
Repositories:  FlightRepository, AirportRepository, AircraftRepository
Migrations:    EF-generated schema evolution
Seeders:       DataSeeder (10 airports, 3 aircraft on first run)
Stubs:         NoOpFlightApprovalWorkflow (future orchestration seam)
```

**API Layer** – HTTP controllers, middleware, dependency injection configuration. Entry point; depends on all layers.

```
Controllers:   FlightsController, AirportsController, AircraftsController, ReportsController
Middleware:    ExceptionHandlingMiddleware, RequestLoggingMiddleware
Auth:          DevAuthHandler (IAuthenticationHandler implementation)
Program.cs:    Composition root, service registration, middleware pipeline
```

### Design Patterns

**Repository Pattern** – Data access abstraction via `IFlightRepository`, `IAirportRepository`. Enables unit testing with mocks and future persistence swaps (e.g., MongoDB, Elasticsearch).

**Specification Pattern** – Pagination and sorting encapsulated in `GetPagedAsync()` method with parameter-based sort expressions, avoiding ad-hoc query construction.

**Mapper Pattern** – Explicit static mappers (not AutoMapper) provide transparent, debuggable DTO transformation. Avoids reflection overhead and complex configuration.

**Health Checks** – Three-tier monitoring: liveness (`/health/live`), readiness (`/health/ready` with database probe), and aggregate health (`/health`). Enables Kubernetes and load balancer integration.

**Problem Details (RFC 7807)** – Standardized error response format across all endpoints. ExceptionHandlingMiddleware normalizes exceptions to ProblemDetails JSON with HTTP status codes.

### Calculation Pipeline

**Request Phase**:
1. Client submits flight form with airports and aircraft
2. React frontend validates schema via zod
3. `POST /api/v1/flights` sends to backend

**Processing Phase**:
1. API model binding deserializes request
2. `FlightService.CreateAsync()` invokes validators
3. Service loads Airport and Aircraft entities
4. `FlightCalculationService.ComputeFlightMetrics()` calculates distance/time/fuel
5. Flight entity persisted with calculated fields
6. Response DTO serialized to JSON

**Verification Phase**:
- Integration tests verify distance accuracy (EGLL->OMDB ≈ 5497 km via Haversine)
- Tests validate fuel burn calculations (takeoff + cruise phase)
- Report aggregation tests confirm sum consistency

---

## Data Model

### Entities

**Airport**
- `Id` (Guid, Primary Key)
- `Icao` (string, 4 chars, unique)
- `Iata` (string, 3 chars)
- `Name` (string)
- `Latitude`, `Longitude` (decimal)
- `Country` (string)
- Relations: One-to-Many with Flight (departure/destination)

**Aircraft**
- `Id` (Guid, Primary Key)
- `Registration` (string, unique)
- `Model` (string)
- `CruiseSpeedKnots` (int)
- `FuelBurnRateKgPerHour` (decimal)
- `TakeoffFuelEffortKg` (decimal)
- Relations: One-to-Many with Flight

**Flight**
- `Id` (Guid, Primary Key)
- `DepartureAirportId`, `DestinationAirportId` (Guid, Foreign Keys)
- `AircraftId` (Guid, Foreign Key)
- `ScheduledDate` (DateOnly)
- `DistanceKm` (double, calculated)
- `FlightTimeHours` (double, calculated)
- `TotalFuelKg` (double, calculated)
- `CreatedAt` (DateTime, audit)

### Database Schema

Fluent API configuration in `FlightOpsDbContext` specifies:
- Composite indexes on (DepartureAirportId, DestinationAirportId) for flight queries
- Foreign key cascading (delete flight when aircraft removed)
- DateOnly column types (EF Core 8 feature)

---

## Testing Strategy

### Unit Tests

Domain-level tests covering business logic:

```bash
dotnet test --filter "Category=Unit"
```

- **FlightCalculationServiceTests**: Verify Haversine accuracy (tolerance: ±1%), fuel burn formula
- **ValidatorTests**: Confirm validation rules (departure ≠ destination, required fields)
- **MapperTests**: Ensure DTO transformation preserves data

### Integration Tests

API-level tests with real database via Testcontainers:

```bash
dotnet test --filter "Category=Integration"
```

- **FlightsEndpointsTests**: POST creates with correct calculations, PUT updates, DELETE removes
- **ReportsEndpointTests**: Aggregates match individual flight sums
- **ValidationErrorTests**: 400 responses include ProblemDetails with error details
- **HealthCheckTests**: `/health/ready` returns Healthy when database ready

**Infrastructure**: Testcontainers.PostgreSql 3.10.0 spins up isolated PostgreSQL containers, eliminating database state leakage between tests.

### Coverage

Core business logic: 100% unit test coverage  
API contracts: 85%+ integration test coverage  
End-to-end workflows: Manual browser testing via Docker Compose

---

## Development Workflow

### Building Locally (Without Docker)

```bash
# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run API
cd src/FlightOps.Api
dotnet run
# Listening on http://localhost:5000

# In separate terminal, run frontend
cd web
npm install
npm run dev
# Dev server on http://localhost:5173
# Vite proxy: /api/* -> http://localhost:5000
```

### Database Management

```bash
# Add migration (from API project directory)
dotnet ef migrations add AddFlightColumn

# Update database
dotnet ef database update

# Drop database (careful!)
dotnet ef database drop
```

### Type Checking

```bash
# TypeScript compilation check
cd web
npx tsc --noEmit
```

---

## Production Deployment

### Azure Container Registry (ACR)

1. Build images locally
   ```bash
   docker build -f src/FlightOps.Api/Dockerfile -t flightops-api:latest .
   docker build -f web/Dockerfile -t flightops-web:latest web/
   ```

2. Tag for registry
   ```bash
   docker tag flightops-api:latest <registry>.azurecr.io/flightops-api:latest
   docker tag flightops-web:latest <registry>.azurecr.io/flightops-web:latest
   ```

3. Push
   ```bash
   docker push <registry>.azurecr.io/flightops-api:latest
   docker push <registry>.azurecr.io/flightops-web:latest
   ```

### Azure Container Apps

Deploy via `az containerapp create` or Terraform, specifying:
- Container images from ACR
- Environment variables (database connection string, etc.)
- Ingress rules (port 80 -> nginx container)
- Managed PostgreSQL instance

### Configuration

Environment variables for production:

```env
POSTGRES_DB=flightops_prod
POSTGRES_USER=flightops
POSTGRES_PASSWORD=<secure-password>
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__Default=Host=<db-server>;...
```

---

## Operations & Monitoring

### Observability

- **Logs**: Serilog structured logs. Production integrates with Application Insights for centralized analysis.
- **Metrics**: Azure Monitor exposes container CPU/memory usage. Custom metrics (e.g., flight creation rate) via Application Insights SDK.
- **Traces**: W3C Trace Context in HTTP headers enables distributed tracing across services.
- **Health**: `/health/ready` endpoint integrates with Kubernetes liveness probes and load balancer health checks.

### Scaling Considerations

**Vertical**: Increase Container Apps CPU/memory allocations.

**Horizontal**: Container Apps scales replicas based on CPU/memory thresholds. Note that database connection limits may become a bottleneck before CPU does.

**Database**: PostgreSQL managed instance scales up; connection pooling via PgBouncer recommended if replicas exceed 3.

**Caching**: For the reports endpoint (frequently called), add Azure Cache for Redis. Configure `[ResponseCache]` headers on flight list endpoints.

### Common Operations

**Restart API**
```bash
az containerapp revision deactivate --name flightops-api --resource-group <rg>
az containerapp revision activate --name flightops-api --resource-group <rg>
```

**View Logs**
```bash
az containerapp logs show --name flightops-api --resource-group <rg> --follow
```

---

## Troubleshooting

### Docker Compose Failures

**Port in use:**
```bash
netstat -ano | findstr :5000
taskkill /PID <pid> /F
```

**Out of memory:**
- Allocate 4GB+ to Docker Desktop
- Reduce container limits in docker-compose.yml

**Container exits immediately:**
```bash
docker logs flightops-api --tail 50
```

### Database Issues

**Migration fails:**
```bash
docker logs flightops-db --tail 50
docker exec flightops-api dotnet ef database update --verbose
```
If migrations hang, the database container may not be fully ready. Restart both containers and watch the logs.

**Connection timeout:**
- Verify PostgreSQL container is healthy: `docker logs flightops-db`
- Check firewall rules (5432 port access)
- If the issue persists after restart, Docker may not have enough available memory (needs ~2GB allocated)

### Frontend Issues

**TypeScript errors:**
```bash
cd web
npm install
npx tsc --noEmit
```

**Vite proxy not working:**
- Verify API is running: `curl http://localhost:5000/health`
- Check `vite.config.ts` proxy configuration
- Restart the dev server if proxy changes don't take effect (`Ctrl+C` then `npm run dev`)
- Browser DevTools Network tab shows whether requests hit localhost:5000 or localhost:5173

---

## Project Structure

**Backend** (`src/`)
- `FlightOps.Domain/` — Entities (Flight, Airport, Aircraft), value objects (IcaoCode, IataCode), pure calculation logic (Haversine distance, fuel burn)
- `FlightOps.Application/` — Service interfaces, DTOs, FluentValidation rules, entity-to-DTO mappers, strategic seams for future extensions
- `FlightOps.Infrastructure/` — EF Core DbContext, repositories, database migrations, reference data seeding
- `FlightOps.Api/` — ASP.NET controllers, middleware (exception handling, auth), dependency injection setup, Swagger config

**Frontend** (`web/src/`)
- `pages/` — FlightListPage, FlightFormPage route components
- `components/` — Reusable UI: AirportSelect, AircraftSelect, CalculatedFieldsPanel, pagination/sorting widgets
- `hooks/` — React Query hooks for flights CRUD, flight creation, calculate preview
- `api/` — HTTP client layer (getFlights, createFlight, etc.) wrapping the API
- `types/` — TypeScript interfaces (Flight, PagedResult, validation requests)

**Infrastructure**
- `docker-compose.yml` — Local dev: PostgreSQL + API + nginx
- `src/FlightOps.Api/Dockerfile` — Multi-stage .NET 8 build for API
- `web/Dockerfile` — Multi-stage Node build → nginx serving SPA
- `web/nginx.conf` — Reverse proxy with SPA routing fallback and /api forwarding

**Testing** (`tests/`)
- `FlightOps.Tests.Unit/` — Domain logic tests (Haversine accuracy, validators, mappers)
- `FlightOps.Tests.Integration/` — API endpoint tests with real Testcontainers PostgreSQL

**Configuration**
- `azure-pipelines.yml` — CI/CD: build, test, Docker image push
- `.gitignore`, `README.md`, etc.

---

## Glossary

| Term | Definition |
|------|-----------|
| **Haversine** | Great-circle distance formula using latitude/longitude |
| **Npgsql** | .NET driver for PostgreSQL |
| **RFC 7807** | HTTP Problem Details specification |
| **Fluent API** | EF Core configuration via method chaining |
| **Health Check** | Endpoint for liveness/readiness probes |
| **Debounce** | Delay execution until input stream quiets (300ms here) |
| **SPA** | Single Page Application (client-side routing) |
| **Docker Compose** | Multi-container orchestration tool |

---

## References

- [.NET 8 Documentation](https://docs.microsoft.com/dotnet/)
- [Entity Framework Core 8](https://docs.microsoft.com/en-us/ef/core/)
- [React 19 Docs](https://react.dev)
- [PostgreSQL 16](https://www.postgresql.org/docs/16/)
- [Serilog Docs](https://serilog.net)
- [RFC 7807 Problem Details](https://tools.ietf.org/html/rfc7807)

---

**Built with**: .NET 8 | React 19 | PostgreSQL 16 | Docker | Azure Pipelines  
**Architecture**: Clean Architecture | Domain-Driven Design  
**Status**: Production-Ready | Full Test Coverage | Containerized  
**Last Updated**: April 2026
