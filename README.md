# Driving License Management Center — Backend API

ASP.NET Core 10 Web API powering a government-grade driving license management platform. Implements Clean Architecture with CQRS, enforcing domain rules across license issuance, test scheduling, detention, and international permits through a layered, testable design.

> **Frontend →** [DrivingLicenseManagementCenterFr](../DrivingLicenseManagementCenterFr/README.md) — React 19 SPA with bilingual RTL/LTR support, real-time dashboard, and role-based UI

---

## Architecture

Four-layer Clean Architecture with strict dependency inversion — each layer only references the layer below it.

```
┌─────────────────────────────────────────────────────────┐
│  API Layer                                              │
│  Controllers → MediatR dispatch → Result<T> → Response  │
│  ExceptionHandlingMiddleware (global error mapping)     │
├─────────────────────────────────────────────────────────┤
│  Application Layer                                      │
│  Commands / Queries (CQRS via MediatR)                  │
│  FluentValidation validators (auto-pipeline)            │
│  Result pattern (Success / NotFound / Conflict / ...)   │
│  Service interfaces, Repository interfaces              │
├─────────────────────────────────────────────────────────┤
│  Infrastructure Layer                                   │
│  EF Core DbContext + Migrations + SQL Views             │
│  16 Repository implementations + Unit of Work           │
│  JWT TokenService, SMTP EmailService, AzureBlobService  │
│  ASP.NET Identity configuration                         │
├─────────────────────────────────────────────────────────┤
│  Domain Layer                                           │
│  Entities, Enums (zero dependencies)                    │
└─────────────────────────────────────────────────────────┘
```

### Project Structure

```
src/
├── DrivingLicenseManagementCenter.API/
│   ├── Controllers/          12 controllers (Auth, Users, People, Drivers, etc.)
│   ├── Middleware/            ExceptionHandlingMiddleware
│   └── Program.cs            Startup, DI, middleware pipeline
├── DrivingLicenseManagementCenter.Application/
│   ├── Abstractions/         Interfaces (DTOs, Repositories, Services, Identity)
│   ├── Common/               ApiResponse, Result pattern, Error codes, Behaviours
│   └── Features/             CQRS handlers organized by domain feature
├── DrivingLicenseManagementCenter.Infrastructure/
│   ├── Data/                 AppDbContext, repository implementations
│   ├── Identity/             TokenService, CurrentUserService
│   ├── Services/             SmtpEmailService, AzureBlobService
│   └── Migrations/           EF Core migrations
└── DrivingLicenseManagementCenter.Domain/
    └── Entities/             Domain models, enums
```

---

## Tech Stack

| Technology            | Version | Purpose                                                                     |
| --------------------- | ------- | --------------------------------------------------------------------------- |
| .NET / ASP.NET Core   | 10      | Web API framework with high throughput and mature identity ecosystem        |
| Entity Framework Core | 10      | ORM — migrations, SQL Server views as keyless entities                      |
| SQL Server            | —       | Relational store — integrity is critical for license/test/application state |
| MediatR               | 12.5    | CQRS dispatcher — decouples controllers from business logic                 |
| FluentValidation      | 11.11   | Declarative validation with automatic pipeline integration                  |
| ASP.NET Identity      | 10      | User/role management with configurable password policies                    |
| JWT Bearer            | 10      | Stateless auth with HMAC-SHA256 signing                                     |
| Azure Blob Storage    | 12.27   | Person image storage                                                        |
| Scalar                | 2.12    | Interactive OpenAPI documentation                                           |

---

## API Endpoints

### Authentication (`/api/auth`)

| Method | Endpoint           | Auth | Description                                        |
| ------ | ------------------ | ---- | -------------------------------------------------- |
| POST   | `/register`        | —    | Self-registration (creates Person + User)          |
| POST   | `/login`           | —    | Returns JWT access token + HttpOnly refresh cookie |
| POST   | `/logout`          | Yes  | Revokes refresh token                              |
| POST   | `/refresh-token`   | —    | Extends session via refresh cookie                 |
| GET    | `/me`              | Yes  | Current authenticated user profile                 |
| POST   | `/set-password`    | —    | Set password for invited users                     |
| POST   | `/forgot-password` | —    | Initiate password reset via email                  |

### Users (`/api/users`) — Admin only

| Method | Endpoint                      | Description                         |
| ------ | ----------------------------- | ----------------------------------- |
| GET    | `/`                           | List all users                      |
| POST   | `/`                           | Create user + send email invitation |
| POST   | `/{userId}/resend-invitation` | Resend invitation email             |
| POST   | `/{userId}/send-email`        | Send custom email to user           |
| PUT    | `/{userId}/set-active`        | Activate or deactivate user account |

### People (`/api/people`)

| Method | Endpoint                       | Description                               |
| ------ | ------------------------------ | ----------------------------------------- |
| GET    | `/`                            | List all persons                          |
| GET    | `/{id}`                        | Get person by ID                          |
| GET    | `/by-national-no/{nationalNo}` | Lookup by national ID                     |
| POST   | `/`                            | Create person record                      |
| PUT    | `/{id}`                        | Update person                             |
| DELETE | `/{id}`                        | Delete person                             |
| PATCH  | `/{id}/image`                  | Upload person image (multipart/form-data) |

### Local Driving License Applications (`/api/localdrivinglic`)

| Method | Endpoint           | Description                                       |
| ------ | ------------------ | ------------------------------------------------- |
| GET    | `/`                | List all applications with passed-tests count     |
| POST   | `/`                | Create application (person + license class)       |
| PUT    | `/{id}/cancel`     | Cancel a new application                          |
| GET    | `/{appId}/details` | Application summary with status and test progress |

### Tests (`/api/tests`)

| Method | Endpoint                               | Description                                  |
| ------ | -------------------------------------- | -------------------------------------------- |
| GET    | `/types`                               | List test types (vision, written, practical) |
| PUT    | `/types/{id}`                          | Update test type fees                        |
| GET    | `/{ldlaId}/appointments/{testTypeId}`  | Get appointments for application + test type |
| POST   | `/{ldlaId}/appointments`               | Schedule test appointment                    |
| PUT    | `/appointments/{appointmentId}/result` | Record test result (pass/fail)               |

### Drivers & Licenses (`/api/drivers`)

| Method | Endpoint                                    | Description                                      |
| ------ | ------------------------------------------- | ------------------------------------------------ |
| GET    | `/`                                         | List all drivers                                 |
| GET    | `/{id}/licenses`                            | Get all licenses for a driver                    |
| GET    | `/licenses/{licenseId}`                     | License details                                  |
| POST   | `/{ldlaId}/issue-license`                   | Issue first-time license after passing all tests |
| GET    | `/licenses/{licenseId}/renewal-preview`     | Preview renewal eligibility and fees             |
| POST   | `/licenses/{licenseId}/renew`               | Renew license                                    |
| GET    | `/licenses/{licenseId}/replacement-preview` | Preview replacement eligibility                  |
| POST   | `/licenses/{licenseId}/replace`             | Replace lost/damaged license                     |
| GET    | `/licenses/{licenseId}/detain-preview`      | Preview detention eligibility                    |
| POST   | `/licenses/{licenseId}/detain`              | Detain license with fine                         |

### Detained Licenses (`/api/detainedlicenses`)

| Method | Endpoint              | Description                |
| ------ | --------------------- | -------------------------- |
| GET    | `/`                   | List all detained licenses |
| POST   | `/{detainId}/release` | Release detained license   |

### International Licenses (`/api/internationallicenses`)

| Method | Endpoint                             | Description                                       |
| ------ | ------------------------------------ | ------------------------------------------------- |
| GET    | `/`                                  | List all international licenses                   |
| GET    | `/license/{localLicenseId}/validate` | Validate local license for international issuance |
| POST   | `/license/{localLicenseId}/issue`    | Issue international license                       |
| GET    | `/driver/{driverId}`                 | Get international licenses for a driver           |

### Dashboard (`/api/dashboard`)

| Method | Endpoint | Description                                         |
| ------ | -------- | --------------------------------------------------- |
| GET    | `/`      | Aggregated statistics (KPIs, trends, distributions) |

### Application Types & License Classes

| Method | Endpoint                       | Description                        |
| ------ | ------------------------------ | ---------------------------------- |
| GET    | `/api/applications/types`      | List application types with fees   |
| PUT    | `/api/applications/types/{id}` | Update application type fees       |
| GET    | `/api/licenseclasses`          | List all license classes with fees |

---

## Domain Model

### Entity Relationships

```
Person ─────┬──── ApplicationUser (1:1, extends Identity)
            │         └── RefreshToken (1:N)
            ├──── Driver (1:1)
            │         └── License (1:N)
            │               ├── DetainedLicense (1:N)
            │               └── InternationalLicense (1:N)
            └──── Application (1:N)
                      ├── ApplicationType (N:1)
                      └── LocalDrivingLicenseApplication (1:1)
                                ├── LicenseClass (N:1)
                                └── TestAppointment (1:N)
                                          └── Test (1:1)

Country ──── Person (1:N, nationality)
TestType ──── TestAppointment (1:N)
```

### Key Enums

- `ApplicationStatus`: New, Cancelled, Completed
- `Gender`: Male, Female
- `IssueReason`: FirstTime, Renew, ReplacementForDamaged, ReplacementForLost

### Database Views (Keyless Entities)

Five SQL views provide denormalized read models, eliminating expensive multi-join queries:

| View                                                | Joins                                                            | Purpose                             |
| --------------------------------------------------- | ---------------------------------------------------------------- | ----------------------------------- |
| `vw_LocalDrivingLicenseApplicationsWithPassedTests` | LDLA + Application + Person + LicenseClass                       | Application list with test progress |
| `vw_DriverDetails`                                  | Driver + Person + Country                                        | Driver list with full profile       |
| `vw_LicenseDetails`                                 | License + Driver + Person + Country + LicenseClass + Application | License detail view                 |
| `vw_DetainedLicenseDetails`                         | DetainedLicense + License + Driver + Person                      | Detained license management         |
| `vw_InternationalLicenseDetails`                    | InternationalLicense + LocalLicense + Driver + Person            | International license list          |

---

## Design Patterns & Decisions

### CQRS with MediatR Pipeline

Every operation is a command (write) or query (read) dispatched through MediatR. A `ValidationBehavior<TRequest, TResponse>` pipeline behavior auto-validates every request using FluentValidation before the handler executes — no manual validation calls needed.

```
Controller → MediatR.Send(command) → ValidationBehavior → CommandHandler → Result<T>
```

### Result Pattern

Handlers return `Result<T>` instead of throwing exceptions for expected failures. Each result carries a typed error code and HTTP status:

- `Result.Success(data)` → 200
- `Result.NotFound(error)` → 404
- `Result.Conflict(error)` → 409
- `Result.BusinessRuleViolation(error)` → 422
- `Result.Unauthorized(error)` → 401

Controllers map results to `ApiResponse<T>` — a standardized envelope: `{ statusCode, succeeded, message, errors, data, meta }`.

### Exception Handling Middleware

A global middleware catches unhandled exceptions and maps them to structured responses:

- `ValidationException` → 400
- `DbUpdateConcurrencyException` → 409
- `DbUpdateException` (duplicate/FK) → 409
- `UnauthorizedAccessException` → 401
- `KeyNotFoundException` → 404
- Unhandled → 500

### Unit of Work with Transaction Control

The `IEfUnitOfWork` interface exposes `SaveChangesAsync`, `BeginTransactionAsync`, `CommitTransactionAsync`, and `RollbackTransactionAsync`. Multi-entity operations (e.g., license issuance: create Driver + License + update Application) are wrapped in explicit transactions for atomicity.

### Authentication Strategy

- **Access Token**: JWT with 30-minute expiry, HMAC-SHA256 signed. Claims: UserId, Email, Role, Jti.
- **Refresh Token**: 7-day expiry, stored in HttpOnly + Secure + SameSite=Strict cookie. Never exposed to JavaScript.
- **Password Policy**: Min 6 chars, uppercase + lowercase + digit required.
- **Roles**: Admin (user management), User (standard operations).

---

## Business Logic Highlights

1. **License issuance** — Only after all 3 tests (vision, written, practical) pass. Creates Driver record if first license, then License with `IssueReason.FirstTime`.
2. **Test retake** — Failed test auto-generates a retake application with associated fees. Appointments are locked after test is taken.
3. **Renewal** — Validates license is expired or within renewal window. Creates new license with `IssueReason.Renew`, deactivates the old one.
4. **Replacement** — Creates new license with `IssueReason.ReplacementForLost` or `ReplacementForDamaged`, deactivates original.
5. **Detention/Release** — Detaining marks license as inactive and records fine fees. Release requires a separate application and payment.
6. **International license** — Requires an active, non-expired local license. Issues 1-year international permit with separate tracking.
7. **User invitation** — Admin creates user → email sent with tokenized link → user sets password via `/set-password`.

---

## How to Run

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or remote)
- Azure Blob Storage account (for image uploads)

### Setup

```bash
cd src/DrivingLicenseManagementCenter.API

# Configure secrets
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=DrivingLicenseDB;Trusted_Connection=true;TrustServerCertificate=true"
dotnet user-secrets set "Jwt:SecretKey" "your-256-bit-secret-key-here"
dotnet user-secrets set "SmtpSettings:Password" "your-smtp-password"
dotnet user-secrets set "AzureBlobStorage:ConnectionString" "your-blob-connection-string"

# Apply migrations
dotnet ef database update --project ../DrivingLicenseManagementCenter.Infrastructure

# Run
dotnet run
```

The API starts at `https://localhost:5277`. Interactive docs available at `/scalar/v1`.

### Configuration (appsettings.json)

| Section             | Key Settings                                                                                   |
| ------------------- | ---------------------------------------------------------------------------------------------- |
| `ConnectionStrings` | SQL Server connection string                                                                   |
| `Jwt`               | SecretKey, Issuer, Audience, AccessTokenExpirationMinutes (30), RefreshTokenExpirationDays (7) |
| `SmtpSettings`      | Host, Port, SenderEmail, SenderName, Password                                                  |
| `AzureBlobStorage`  | ConnectionString, ContainerName                                                                |

- **Permission-based authorization** — Claims-based access control instead of role-only checks
