# Driving License Management Center — Backend API

ASP.NET Core 10 Web API powering a government-grade driving license management platform. Implements Clean Architecture with CQRS, enforcing complex domain rules across citizen registration, multi-stage test pipelines, license issuance, renewals, detentions, and international permits through a fully layered, production-ready design.

> **Frontend →** [driving-license-management-front-end](https://github.com/MoathEssa/driving-license-management-front-end) — React 19 SPA with bilingual RTL/LTR support, real-time dashboard, and role-based UI

---

## Live Demo

|                       | URL                                                |
| --------------------- | -------------------------------------------------- |
| **Backend API**       | https://dvld-api.azurewebsites.net/                |
| **API Docs (Scalar)** | https://dvld-api.azurewebsites.net/scalar/v1       |
| **Frontend**          | https://black-mud-0f1ed5a0f.4.azurestaticapps.net/ |

---

## What This System Does

This is a **full driving license authority back-office system** — the kind that powers real government DMV offices. It digitizes the entire lifecycle a citizen goes through to obtain, manage, and lose a driving license:

```
Register as Person
       │
       ▼
Submit Local Driving License Application (choose license class)
       │
       ▼
Schedule & Pass 3 Tests in Sequence
  ┌────────────────────────────────────────┐
  │  1. Vision Test  →  pass / retake fee  │
  │  2. Written Test →  pass / retake fee  │
  │  3. Practical    →  pass / retake fee  │
  └────────────────────────────────────────┘
       │  All 3 passed
       ▼
Issue License (creates Driver record if first-ever license)
       │
       ├──── Renew (before/after expiry, deactivates old license)
       │
       ├──── Replace (lost or damaged — separate tracking per reason)
       │
       ├──── Detain (law enforcement fine → license deactivated)
       │         └── Release (new application + fee → license reactivated)
       │
       └──── Issue International License (requires active local, 1-year validity)
```

Every transition enforces real business rules — you cannot issue a license until all tests pass, cannot renew a detained license, cannot issue international without an active local, and so on. These rules live in the domain/application layer, not in the database.

---

## Architecture

Four-layer Clean Architecture with strict unidirectional dependency flow — each layer only depends on the layer below it. The domain has zero dependencies; the API layer touches everything but owns nothing.

```
┌─────────────────────────────────────────────────────────────┐
│  API Layer                                                  │
│  Controllers → MediatR.Send() → Result<T> → ApiResponse<T> │
│  ExceptionHandlingMiddleware (global structured error map)  │
├─────────────────────────────────────────────────────────────┤
│  Application Layer                                          │
│  Commands / Queries (CQRS via MediatR)                      │
│  ValidationBehavior pipeline (FluentValidation auto-runs)   │
│  Result<T> pattern — typed errors, no exception flow        │
│  IRepository, IUnitOfWork, IService interfaces              │
├─────────────────────────────────────────────────────────────┤
│  Infrastructure Layer                                       │
│  EF Core DbContext + SQL Views as keyless entities          │
│  16 Repository implementations + Unit of Work (transactions)│
│  JWT TokenService, SMTP EmailService, AzureBlobService      │
│  ASP.NET Identity with custom ApplicationUser               │
├─────────────────────────────────────────────────────────────┤
│  Domain Layer                                               │
│  Entities, Enums — zero external dependencies               │
└─────────────────────────────────────────────────────────────┘
```

### Project Structure

```
src/
├── DrivingLicenseManagementCenter.API/
│   ├── Controllers/          12 controllers — one per business domain
│   ├── Middleware/            ExceptionHandlingMiddleware (maps all errors structurally)
│   └── Program.cs            DI registration, middleware pipeline, Scalar docs
│
├── DrivingLicenseManagementCenter.Application/
│   ├── Abstractions/
│   │   ├── DTOs/             Input/output contracts per feature
│   │   ├── Repositories/     IRepository<T> + 16 domain-specific interfaces
│   │   ├── Services/         ITokenService, IEmailService, IBlobService
│   │   └── Identity/         ICurrentUserService
│   ├── Common/
│   │   ├── ApiResponse/      Standardized envelope: {statusCode, succeeded, message, errors, data, meta}
│   │   ├── Result/           Result<T> with typed error codes + HTTP status mapping
│   │   └── Behaviours/       ValidationBehavior<TRequest, TResponse> (MediatR pipeline)
│   └── Features/             CQRS handlers organized by domain (Auth, Users, People,
│                             Drivers, Tests, LocalDL, InternationalLicenses, etc.)
│
├── DrivingLicenseManagementCenter.Infrastructure/
│   ├── Data/                 AppDbContext, 16 EF repository implementations
│   ├── Identity/             TokenService (JWT), CurrentUserService
│   ├── Services/             SmtpEmailService, AzureBlobService
│   └── Migrations/           EF Core code-first migrations
│
└── DrivingLicenseManagementCenter.Domain/
    └── Entities/             Person, Driver, License, Application, TestAppointment,
                              DetainedLicense, InternationalLicense, RefreshToken, ...
```

---

## Tech Stack

| Technology            | Version | Role                                                                      |
| --------------------- | ------- | ------------------------------------------------------------------------- |
| .NET / ASP.NET Core   | 10      | Web API host — performance, minimal overhead, mature ecosystem            |
| Entity Framework Core | 10      | ORM — code-first migrations, raw SQL views as keyless entities            |
| SQL Server            | —       | Relational store — referential integrity is critical for license state    |
| MediatR               | 12.5    | CQRS bus — controllers know nothing about business logic handlers         |
| FluentValidation      | 11.11   | Declarative validation with automatic pipeline integration via behavior   |
| ASP.NET Identity      | 10      | User/role management, password hashing, configurable policies             |
| JWT Bearer            | 10      | Stateless auth — HMAC-SHA256, 30-min access tokens + 7-day refresh tokens |
| Azure Blob Storage    | 12.27   | Person photo storage (decoupled from SQL)                                 |
| Scalar                | 2.12    | Interactive OpenAPI documentation at `/scalar/v1`                         |

---

## Business Logic — Domain Rules

This section captures the real-world rules encoded into the system. These are not simple validation rules — they are invariants that protect the integrity of the licensing domain.

### License Class & Application Rules

- A single citizen can hold multiple licenses of different classes (e.g., motorcycle + car)
- An application can only be created if the person does not already have an active, non-cancelled application or existing license for the chosen class
- Applications have three terminal states: **New** (in progress), **Cancelled**, or **Completed**

### Three-Stage Test Pipeline

Passing tests is strictly sequential and enforced server-side:

| Order | Test Type | Rule                                        |
| ----- | --------- | ------------------------------------------- |
| 1     | Vision    | Must pass before written can be scheduled   |
| 2     | Written   | Must pass before practical can be scheduled |
| 3     | Practical | Passing this unlocks license issuance       |

- Each test type has a configurable **fee** (updated by admin)
- A failed test creates a **retake appointment** with fee re-charge
- Once a test result is recorded (pass or fail), its appointment is **locked** — no edits
- Scheduling an appointment requires no existing active/pending appointment for the same test type on the same application

### License Issuance

- Only allowed after **all three tests are passed** on the same application
- Creates a **Driver** record if this is the person's first-ever license across all classes
- Atomically: marks the application as **Completed** + creates the License — both succeed or neither do (explicit transaction)
- `IssueReason` is always `FirstTime` for the initial issuance

### Renewal

- Preview endpoint returns: expiry date, days until expiry, eligibility, renewal fee, projected new expiry
- Processing: creates new license with `IssueReason.Renew`, marks old license **inactive**, associates a new Application record
- A **detained license cannot be renewed** until it is released first

### Replacement

- Two distinct reasons tracked separately: `ReplacementForLost` vs `ReplacementForDamaged`
- Preview returns the same eligibility/fee pattern as renewal
- Old license is deactivated; new license is issued with the reason-specific enum value
- Full audit trail — the original license remains in the database, simply marked inactive

### Detention & Release

- **Detention**: sets `License.IsActive = false`, records fine amount and detaining officer info
- **Release**: creates a separate Application, charges a release fee, reactivates the license
- A detained license appears in a dedicated management view with its own release workflow

### International License

- Hard prerequisite: citizen must hold an **active, non-expired** local license
- Validity: exactly 1 year from issue date
- A citizen may hold multiple international licenses over time (previous ones expire naturally)
- Validate endpoint returns eligibility reason before issuance attempt — no surprises on submit

### User Invitation Flow

- Admin creates a user → system generates a password-setup token → SMTP email sent with tokenized link
- User lands on `/set-password?token=...` to choose their own password — no plaintext passwords transmitted
- Admins can resend invitations and activate/deactivate accounts without deleting them
- No self-registration path for admin-level accounts — all privileged users are explicitly invited

---

## API Endpoints

### Authentication (`/api/auth`)

| Method | Endpoint           | Auth | Description                                          |
| ------ | ------------------ | ---- | ---------------------------------------------------- |
| POST   | `/register`        | —    | Self-registration — creates Person + User atomically |
| POST   | `/login`           | —    | Returns JWT access token + HttpOnly refresh cookie   |
| POST   | `/logout`          | Yes  | Revokes current refresh token                        |
| POST   | `/refresh-token`   | —    | Extends session via HttpOnly cookie                  |
| GET    | `/me`              | Yes  | Authenticated user profile and role                  |
| POST   | `/set-password`    | —    | Set password from tokenized invitation link          |
| POST   | `/forgot-password` | —    | Initiate email-based password reset                  |

### Users (`/api/users`) — Admin only

| Method | Endpoint                      | Description                         |
| ------ | ----------------------------- | ----------------------------------- |
| GET    | `/`                           | List all users with status          |
| POST   | `/`                           | Create user + send invitation email |
| POST   | `/{userId}/resend-invitation` | Resend invitation to user           |
| POST   | `/{userId}/send-email`        | Send custom email to user           |
| PUT    | `/{userId}/set-active`        | Activate or deactivate account      |

### People (`/api/people`)

| Method | Endpoint                       | Description                             |
| ------ | ------------------------------ | --------------------------------------- |
| GET    | `/`                            | List all persons                        |
| GET    | `/{id}`                        | Get person by ID                        |
| GET    | `/by-national-no/{nationalNo}` | Lookup by national ID number            |
| POST   | `/`                            | Create person record                    |
| PUT    | `/{id}`                        | Update person                           |
| DELETE | `/{id}`                        | Delete person                           |
| PATCH  | `/{id}/image`                  | Upload/replace person image (multipart) |

### Local Driving License Applications (`/api/localdrivinglic`)

| Method | Endpoint           | Description                                              |
| ------ | ------------------ | -------------------------------------------------------- |
| GET    | `/`                | List all applications with passed-test count             |
| POST   | `/`                | Create application — validates eligibility first         |
| PUT    | `/{id}/cancel`     | Cancel a New application (Completed cannot be cancelled) |
| GET    | `/{appId}/details` | Full application state: status, tests, appointments      |

### Tests (`/api/tests`)

| Method | Endpoint                               | Description                                    |
| ------ | -------------------------------------- | ---------------------------------------------- |
| GET    | `/types`                               | List test types with current fees              |
| PUT    | `/types/{id}`                          | Update test type fee (Admin)                   |
| GET    | `/{ldlaId}/appointments/{testTypeId}`  | Appointments for a given application + type    |
| POST   | `/{ldlaId}/appointments`               | Schedule appointment (validates prerequisites) |
| PUT    | `/appointments/{appointmentId}/result` | Record pass/fail — locks appointment           |

### Drivers & Licenses (`/api/drivers`)

| Method | Endpoint                                    | Description                                           |
| ------ | ------------------------------------------- | ----------------------------------------------------- |
| GET    | `/`                                         | List all drivers                                      |
| GET    | `/{id}/licenses`                            | All licenses for a driver (all classes, full history) |
| GET    | `/licenses/{licenseId}`                     | Full license details                                  |
| POST   | `/{ldlaId}/issue-license`                   | Issue first-time license — all 3 tests must pass      |
| GET    | `/licenses/{licenseId}/renewal-preview`     | Eligibility + fee + projected expiry preview          |
| POST   | `/licenses/{licenseId}/renew`               | Execute renewal                                       |
| GET    | `/licenses/{licenseId}/replacement-preview` | Eligibility check for replacement                     |
| POST   | `/licenses/{licenseId}/replace`             | Replace lost/damaged license                          |
| GET    | `/licenses/{licenseId}/detain-preview`      | Eligibility check for detention                       |
| POST   | `/licenses/{licenseId}/detain`              | Detain license (records fine, deactivates)            |

### Detained Licenses (`/api/detainedlicenses`)

| Method | Endpoint              | Description                             |
| ------ | --------------------- | --------------------------------------- |
| GET    | `/`                   | All detained licenses with status       |
| POST   | `/{detainId}/release` | Release detention — reactivates license |

### International Licenses (`/api/internationallicenses`)

| Method | Endpoint                             | Description                                          |
| ------ | ------------------------------------ | ---------------------------------------------------- |
| GET    | `/`                                  | All international licenses                           |
| GET    | `/license/{localLicenseId}/validate` | Validate local license eligibility for international |
| POST   | `/license/{localLicenseId}/issue`    | Issue international license (1-year validity)        |
| GET    | `/driver/{driverId}`                 | All international licenses for a driver              |

### Dashboard (`/api/dashboard`)

| Method | Endpoint | Description                                                                       |
| ------ | -------- | --------------------------------------------------------------------------------- |
| GET    | `/`      | Aggregated KPIs: people, drivers, licenses, applications, test pass rates, trends |

### Application Types & License Classes

| Method | Endpoint                       | Description                       |
| ------ | ------------------------------ | --------------------------------- |
| GET    | `/api/applications/types`      | List application types with fees  |
| PUT    | `/api/applications/types/{id}` | Update fee (Admin)                |
| GET    | `/api/licenseclasses`          | List all license classes and fees |

---

## Domain Model

### Entity Relationships

```
Person ─────┬──── ApplicationUser (1:1 — extends ASP.NET Identity)
            │         └── RefreshToken (1:N)
            │
            ├──── Driver (1:1 — created on first license issuance)
            │         └── License (1:N — one per class, history preserved)
            │               ├── DetainedLicense (1:N — one active at a time)
            │               └── InternationalLicense (1:N — 1-year validity each)
            │
            └──── Application (1:N — one per license-class attempt)
                      ├── ApplicationType (N:1)
                      └── LocalDrivingLicenseApplication (1:1)
                                ├── LicenseClass (N:1)
                                └── TestAppointment (1:N — up to 3 test types)
                                          └── Test (1:1 — result record)

Country ──── Person (N:1, nationality)
TestType ──── TestAppointment (N:1)
```

### Key Enums

| Enum                | Values                                                              |
| ------------------- | ------------------------------------------------------------------- |
| `ApplicationStatus` | `New`, `Cancelled`, `Completed`                                     |
| `IssueReason`       | `FirstTime`, `Renew`, `ReplacementForDamaged`, `ReplacementForLost` |
| `Gender`            | `Male`, `Female`                                                    |

### Database Views as Read Models

Five SQL views eliminate expensive multi-join queries on hot read paths, mapped as EF Core keyless entities:

| View                                                | Joined Tables                                                    | Purpose                              |
| --------------------------------------------------- | ---------------------------------------------------------------- | ------------------------------------ |
| `vw_LocalDrivingLicenseApplicationsWithPassedTests` | LDLA + Application + Person + LicenseClass                       | Applications list with test progress |
| `vw_DriverDetails`                                  | Driver + Person + Country                                        | Driver list with full profile        |
| `vw_LicenseDetails`                                 | License + Driver + Person + Country + LicenseClass + Application | License detail view                  |
| `vw_DetainedLicenseDetails`                         | DetainedLicense + License + Driver + Person                      | Detention management                 |
| `vw_InternationalLicenseDetails`                    | InternationalLicense + License + Driver + Person                 | International license list           |

---

## Engineering Highlights

### CQRS with Validated Pipeline

Every operation is a typed command or query dispatched through MediatR. A `ValidationBehavior<TRequest, TResponse>` pipeline behavior intercepts every request before its handler, runs all matching FluentValidation validators, and short-circuits with a structured 400 error response — no manual validation calls anywhere in the codebase.

```
Controller → MediatR.Send(command)
              → ValidationBehavior (FluentValidation runs automatically)
                → CommandHandler → Result<T>
                                    → Controller maps to ApiResponse<T>
```

### Result Pattern — No Exception-Driven Control Flow

Handlers return `Result<T>` for any expected failure. HTTP status is determined by result type, not by catching exceptions:

| Result factory                        | HTTP Status | Use case                  |
| ------------------------------------- | ----------- | ------------------------- |
| `Result.Success(data)`                | 200         | Happy path                |
| `Result.NotFound(error)`              | 404         | Entity not found          |
| `Result.Conflict(error)`              | 409         | Duplicate, state conflict |
| `Result.BusinessRuleViolation(error)` | 422         | Domain rule broken        |
| `Result.Unauthorized(error)`          | 401         | Auth failure              |

### Structured Exception Middleware

One middleware maps every unhandled exception to a consistent structured response:

| Exception                                 | HTTP Status |
| ----------------------------------------- | ----------- |
| `ValidationException`                     | 400         |
| `DbUpdateConcurrencyException`            | 409         |
| `DbUpdateException` (FK/unique violation) | 409         |
| `UnauthorizedAccessException`             | 401         |
| `KeyNotFoundException`                    | 404         |
| Anything else                             | 500         |

### Atomic Transactions for Multi-Step Writes

The `IEfUnitOfWork` interface provides `BeginTransactionAsync` / `CommitTransactionAsync` / `RollbackTransactionAsync`. Complex operations like license issuance atomically write: Application → Completed, Driver (if new), License (new record). Either all succeed or none do.

### Dual-Token Authentication

- **Access token**: JWT, 30-minute expiry, HMAC-SHA256 signed. Claims: `UserId`, `Email`, `Role`, `Jti`.
- **Refresh token**: 7-day expiry, stored as `HttpOnly + Secure + SameSite=Strict` cookie — never accessible to JavaScript. Stored in DB with timestamps for revocation.
- Logout explicitly revokes the stored refresh token server-side.

### Standardized API Response Envelope

Every endpoint returns the same shape — the frontend never needs to branch on response structure:

```json
{
  "statusCode": 200,
  "succeeded": true,
  "message": "License issued successfully.",
  "errors": [],
  "data": { ... },
  "meta": { "totalCount": 42 }
}
```

---

## How to Run

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local instance or Docker)
- Azure Blob Storage account (for person image uploads)
- SMTP credentials (for invitation and reset emails)

### Setup

```bash
cd src/DrivingLicenseManagementCenter.API

# Set secrets
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=DrivingLicenseDB;Trusted_Connection=true;TrustServerCertificate=true"
dotnet user-secrets set "Jwt:SecretKey" "your-256-bit-secret-key"
dotnet user-secrets set "SmtpSettings:Password" "your-smtp-password"
dotnet user-secrets set "AzureBlobStorage:ConnectionString" "your-blob-connection-string"

# Apply migrations
dotnet ef database update --project ../DrivingLicenseManagementCenter.Infrastructure

# Run
dotnet run
```

API starts at `https://localhost:5277`. Interactive docs at `/scalar/v1`.

### Configuration Reference

| Section             | Key Settings                                                                                             |
| ------------------- | -------------------------------------------------------------------------------------------------------- |
| `ConnectionStrings` | `DefaultConnection` — SQL Server connection string                                                       |
| `Jwt`               | `SecretKey`, `Issuer`, `Audience`, `AccessTokenExpirationMinutes` (30), `RefreshTokenExpirationDays` (7) |
| `SmtpSettings`      | `Host`, `Port`, `SenderEmail`, `SenderName`, `Password`                                                  |
| `AzureBlobStorage`  | `ConnectionString`, `ContainerName`                                                                      |

---

## Deployment

**Live URL:** https://dvld-api.azurewebsites.net/

The backend is deployed to **Azure App Service** (Linux) with infrastructure defined as code and fully automated CI/CD.

| Concern            | Tool                                        | Location                                    |
| ------------------ | ------------------------------------------- | ------------------------------------------- |
| **Infrastructure** | Azure Bicep                                 | `infra/main.bicep`, `infra/main.bicepparam` |
| **CI/CD**          | GitHub Actions                              | `.github/workflows/deploy.yml`              |
| **Hosting**        | Azure App Service (Linux, .NET 10)          | Resource created by Bicep                   |
| **Secrets**        | GitHub Actions Secrets → Azure App Settings | No secrets in source control                |

**How it works:**

1. Push to `main` triggers the GitHub Actions workflow.
2. The workflow builds and publishes the .NET API.
3. Bicep deploys (or updates) the App Service Plan and App Service, injecting all runtime secrets as application settings.
4. The published artifact is deployed to Azure App Service.

The Bicep template creates an App Service Plan (Free F1 tier by default) and an App Service configured with HTTPS-only, TLS 1.2+, and FTPS disabled.

---

## Production Configuration

Production secrets are **never committed** to source control.

- **Local development** → `dotnet user-secrets` or environment variables.
- **CI/CD & production** → GitHub Actions secrets are passed as Bicep parameters at deploy time and land as **Azure App Service application settings**.

ASP.NET Core automatically reads App Service application settings as environment variables. Double underscores (`__`) map to nested configuration keys:

| App Setting                            | Maps to `IConfiguration` key          |
| -------------------------------------- | ------------------------------------- |
| `ConnectionStrings__DefaultConnection` | `ConnectionStrings:DefaultConnection` |
| `JwtSettings__SecretKey`               | `JwtSettings:SecretKey`               |
| `SmtpSettings__Username`               | `SmtpSettings:Username`               |
| `AppSettings__FrontendBaseUrl`         | `AppSettings:FrontendBaseUrl`         |
| `AzureStorage__ConnectionString`       | `AzureStorage:ConnectionString`       |

No code changes are needed — the standard ASP.NET Core configuration provider hierarchy handles the override automatically.

### GitHub Actions Secrets (Backend)

| Secret                           | Description                                    |
| -------------------------------- | ---------------------------------------------- |
| `AZURE_CREDENTIALS`              | Azure service principal JSON for `azure/login` |
| `CONNECTION_STRING_DEFAULT`      | SQL Server connection string                   |
| `JWT_SECRET_KEY`                 | JWT signing key (≥ 32 characters)              |
| `SMTP_USERNAME`                  | SMTP email address                             |
| `SMTP_PASSWORD`                  | SMTP app password                              |
| `FRONTEND_BASE_URL`              | Deployed frontend URL (for CORS)               |
| `BLOB_STORAGE_CONNECTION_STRING` | Azure Blob Storage connection string           |
