# 🚗 Driving License Management Center — Backend API

A production-quality **ASP.NET Core 10** REST API implementing a full driving license management system. Built with **Clean Architecture**, **CQRS + MediatR**, and **JWT authentication**, this backend powers all operations from citizen registration to international license issuance.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [System Features](#system-features)
- [Domain Model](#domain-model)
- [API Endpoints](#api-endpoints)
- [Authentication & Security](#authentication--security)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)

---

## Overview

The Driving License Management Center backend is a RESTful API designed to digitize and manage the complete lifecycle of driving licenses — from a citizen's first application and written/vision tests, through license issuance, renewals, replacements, detentions, and finally international license issuance. It supports role-based user management and tracks every operation back to the responsible user.

---

## Architecture

The solution follows **Clean Architecture** principles, organized into four distinct layers:

```
DrivingLicenseManagementCenter.sln
├── DrivingLicenseManagementCenter.API           → Presentation (Controllers, Middleware)
├── DrivingLicenseManagementCenter.Application   → Business Logic (CQRS, Validation)
├── DrivingLicenseManagementCenter.Domain        → Core Entities & Business Rules
└── DrivingLicenseManagementCenter.Infrastructure → Data Access, Identity, Services
```

### Layer Responsibilities

| Layer              | Responsibility                                               |
| ------------------ | ------------------------------------------------------------ |
| **API**            | HTTP controllers, middleware, CORS, OpenAPI docs             |
| **Application**    | MediatR Commands/Queries, FluentValidation, DTOs, Interfaces |
| **Domain**         | Pure C# entities, no dependencies                            |
| **Infrastructure** | EF Core, ASP.NET Identity, JWT, SMTP, Repositories           |

### Key Design Patterns

- **CQRS** — Commands (mutations) and Queries (reads) are separated using MediatR
- **Repository + Unit of Work** — Abstracted data access with generic and specialized repositories
- **Pipeline Behaviors** — Automatic FluentValidation runs before every command reaches its handler
- **Result Pattern** — All handlers return a typed `Result<T>` — no raw exceptions reach controllers
- **HttpOnly Cookie Refresh Tokens** — Refresh tokens are stored in HttpOnly cookies, not in JSON responses

---

## Tech Stack

| Technology            | Version | Purpose                       |
| --------------------- | ------- | ----------------------------- |
| .NET / ASP.NET Core   | 10      | Web API framework             |
| Entity Framework Core | 10      | ORM & migrations              |
| SQL Server            | Latest  | Relational database           |
| ASP.NET Core Identity | 10      | User management               |
| JWT Bearer            | 10      | Access token authentication   |
| MediatR               | 12.5    | CQRS mediator                 |
| FluentValidation      | 11.11   | Input validation              |
| Scalar                | 2.x     | Interactive API documentation |
| Azure Storage Blobs   | 12.x    | File/document storage         |

---

## System Features

### 🔐 Authentication & User Management

- **Register** — Create a new system user account
- **Login** — Authenticate and receive a short-lived JWT access token
- **Refresh Token** — Silently renew the access token using an HttpOnly cookie (7-day lifetime)
- **Logout** — Invalidate the refresh token server-side and clear the cookie
- **Get Current User** — Retrieve the authenticated user's profile (`/api/auth/me`)
- **Forgot Password** — Send a password-reset link via email (SMTP)
- **Set Password** — Complete password reset using a time-limited token (24-hour expiry)
- **User CRUD** — Admins can create, update, and manage system users and their roles

### 👤 People Management

- Manage the **Person** registry — the citizens who apply for driving licenses
- Store personal details: name, national ID, date of birth, address, nationality, and country
- Search people by national ID before creating applications
- People are linked to applications; one person can have multiple applications over time

### 📋 Local Driving License Applications (LDLA)

- **Create Application** — Register a new driving license application for a person and license class
- **Get All Applications** — List all active applications with how many tests each applicant has passed
- **Get Details** — Fetch full summary of a single application (class, status, passed-test count)
- **Cancel Application** — Cancel a `New` application before any tests are taken

### 🧪 Testing System

Applicants must pass three sequential tests before a license can be issued:

| #   | Test Type           | Description                    |
| --- | ------------------- | ------------------------------ |
| 1   | Vision Test         | Basic eye examination          |
| 2   | Theory Test         | Road rules and signs knowledge |
| 3   | Street Driving Test | Practical driving assessment   |

- **Schedule Appointment** — Book a test appointment for a specific test type; automatically generates a paid `RetakeApplication` if the applicant is retaking a failed test
- **Record Result** — Record pass/fail with optional notes; locks the appointment so results cannot be altered
- **Retake Logic** — Failed appointments automatically trigger a new retake application, tracking fees per attempt
- **Test Type Management** — View and update test type fees

### 🪪 Driver & License Management

Once all three tests are passed, the system transitions the applicant to a **Driver**:

- **Issue License (First Time)** — Creates a Driver record and issues the first license with the correct class, issue date, and expiration date
- **Renew License** — Extends an active license; validates current license status before renewing
- **Replace License** — Issues a replacement license for a lost or damaged license (tracked with reason codes: `Lost`, `Damaged`)
- **Get Drivers** — List all registered drivers
- **Get Driver Licenses** — View all licenses for a specific driver
- **Get License by ID / Application ID / Person ID** — Flexible license lookup

### 🔒 Detained Licenses

- **Detain License** — Flag a license as detained (e.g., confiscated by traffic authority), applying a fine fee
- **Release License** — Release a detained license after fees are paid; creates a release application and records the releasing officer
- **List All Detained Licenses** — View all currently detained licenses and their statuses

### 🌍 International Licenses

- **Validate License for International** — Check that a local license is active and valid before issuing an international permit
- **Issue International License** — Issue a 1-year international driving license linked to the active local license
- **List All International Licenses** — Browse all issued international licenses
- **Get by Driver** — View all international licenses for a specific driver

### 📊 Dashboard

- Real-time statistics aggregated from all system modules:
  - Total applications and their statuses
  - Total drivers and licenses
  - Total tests conducted and pass rates
  - Total detained and released licenses
  - Total international licenses issued

### 🗂️ License Classes

- Manage license class definitions (e.g., Private Car, Motorcycle, Commercial Truck, etc.)
- Each class has its own fee schedule and validity period

---

## Domain Model

```
Person ──────────────────────────────────────────────┐
  │                                                   │
  └─► Application ──────────────────────────────────┐│
          │                                          ││
          ├─► LocalDrivingLicenseApplication         ││
          │       │                                  ││
          │       └─► TestAppointment ──► Test       ││
          │                                          ││
          ├─► License ────────────────────────────┐  ││
          │       │                               │  ││
          │       └─► DetainedLicense             │  ││
          │                                       │  ││
          └─► InternationalLicense ───────────────┘  ││
                                                     ││
Driver ◄──────────────────────────────── (via LDLA) ─┘│
  │                                                   │
  └─► owns Licenses ────────────────────────────────┘
```

### Entity Summary

| Entity                           | Description                                                           |
| -------------------------------- | --------------------------------------------------------------------- |
| `Person`                         | A citizen in the system; the applicant                                |
| `Application`                    | Base application record (fees, status, type, date)                    |
| `ApplicationType`                | Lookup for application types (New License, Renewal, etc.)             |
| `LocalDrivingLicenseApplication` | Extends Application; tracks test appointments for a license class     |
| `TestAppointment`                | A scheduled test slot (type, date, fees, locked flag)                 |
| `Test`                           | The recorded result of a test appointment (pass/fail, notes)          |
| `TestType`                       | Lookup: Vision, Theory, Street Driving                                |
| `Driver`                         | Created when a person passes all tests                                |
| `License`                        | An issued driving license (class, dates, active status, issue reason) |
| `LicenseClass`                   | License category (Car, Motorcycle, Truck, etc.)                       |
| `DetainedLicense`                | A confiscated license with fine and release tracking                  |
| `InternationalLicense`           | An international permit linked to a local license                     |
| `Country`                        | Country lookup for nationality                                        |

---

## API Endpoints

### Auth — `/api/auth`

| Method | Endpoint           | Auth   | Description                         |
| ------ | ------------------ | ------ | ----------------------------------- |
| POST   | `/register`        | Public | Register new user                   |
| POST   | `/login`           | Public | Login and get access token          |
| POST   | `/logout`          | 🔒     | Logout and invalidate refresh token |
| POST   | `/refresh-token`   | Public | Refresh access token via cookie     |
| GET    | `/me`              | 🔒     | Get current authenticated user      |
| POST   | `/forgot-password` | Public | Request password reset email        |
| POST   | `/set-password`    | Public | Complete password reset             |

### People — `/api/people`

| Method | Endpoint | Auth | Description       |
| ------ | -------- | ---- | ----------------- |
| GET    | `/`      | 🔒   | Get all people    |
| GET    | `/{id}`  | 🔒   | Get person by ID  |
| POST   | `/`      | 🔒   | Create new person |
| PUT    | `/{id}`  | 🔒   | Update person     |

### Local Driving License Applications — `/api/LocalDrivingLicenseApplications`

| Method | Endpoint        | Auth | Description                           |
| ------ | --------------- | ---- | ------------------------------------- |
| GET    | `/`             | 🔒   | List all LDLA with passed-test counts |
| POST   | `/`             | 🔒   | Create a new application              |
| PUT    | `/{id}/cancel`  | 🔒   | Cancel an application                 |
| GET    | `/{id}/details` | 🔒   | Get application summary details       |

### Tests — `/api/tests`

| Method | Endpoint                              | Auth | Description                      |
| ------ | ------------------------------------- | ---- | -------------------------------- |
| GET    | `/types`                              | 🔒   | List all test types              |
| PUT    | `/types/{id}`                         | 🔒   | Update test type fee             |
| GET    | `/{ldlaId}/appointments/{testTypeId}` | 🔒   | Get appointments for LDLA + type |
| POST   | `/{ldlaId}/appointments`              | 🔒   | Schedule a test appointment      |
| PUT    | `/appointments/{id}/result`           | 🔒   | Record test result               |

### Drivers & Licenses — `/api/drivers`

| Method | Endpoint                             | Auth | Description                   |
| ------ | ------------------------------------ | ---- | ----------------------------- |
| GET    | `/`                                  | 🔒   | List all drivers              |
| GET    | `/{id}/licenses`                     | 🔒   | Get all licenses for a driver |
| GET    | `/licenses/{licenseId}`              | 🔒   | Get license by ID             |
| GET    | `/licenses/by-application/{id}`      | 🔒   | Get license by application    |
| GET    | `/licenses/by-person/{personId}`     | 🔒   | Get licenses by person        |
| POST   | `/{ldlaId}/issue-license`            | 🔒   | Issue first-time license      |
| GET    | `/licenses/{id}/renewal-preview`     | 🔒   | Preview renewal details       |
| POST   | `/licenses/{id}/renew`               | 🔒   | Renew a license               |
| GET    | `/licenses/{id}/replacement-preview` | 🔒   | Preview replacement details   |
| POST   | `/licenses/{id}/replace`             | 🔒   | Replace a license             |
| GET    | `/licenses/{id}/detain-preview`      | 🔒   | Preview detain details        |
| POST   | `/licenses/{id}/detain`              | 🔒   | Detain a license              |

### Detained Licenses — `/api/detainedlicenses`

| Method | Endpoint              | Auth | Description                |
| ------ | --------------------- | ---- | -------------------------- |
| GET    | `/`                   | 🔒   | List all detained licenses |
| POST   | `/{detainId}/release` | 🔒   | Release a detained license |

### International Licenses — `/api/internationallicenses`

| Method | Endpoint                      | Auth | Description                              |
| ------ | ----------------------------- | ---- | ---------------------------------------- |
| GET    | `/`                           | 🔒   | List all international licenses          |
| GET    | `/license/{localId}/validate` | 🔒   | Validate local license for international |
| POST   | `/license/{localId}/issue`    | 🔒   | Issue international license              |
| GET    | `/driver/{driverId}`          | 🔒   | Get international licenses by driver     |

### Dashboard — `/api/dashboard`

| Method | Endpoint | Auth | Description                  |
| ------ | -------- | ---- | ---------------------------- |
| GET    | `/`      | 🔒   | Get all dashboard statistics |

### License Classes — `/api/licenseclasses`

| Method | Endpoint | Auth | Description              |
| ------ | -------- | ---- | ------------------------ |
| GET    | `/`      | 🔒   | List all license classes |

### Users — `/api/users`

| Method | Endpoint | Auth | Description           |
| ------ | -------- | ---- | --------------------- |
| GET    | `/`      | 🔒   | List all system users |
| POST   | `/`      | 🔒   | Create a user         |
| PUT    | `/{id}`  | 🔒   | Update a user         |

---

## Authentication & Security

### Token Strategy

| Token                  | Storage               | Lifetime   | Purpose                      |
| ---------------------- | --------------------- | ---------- | ---------------------------- |
| **Access Token** (JWT) | Client memory / Redux | 30 minutes | Authenticate API requests    |
| **Refresh Token**      | HttpOnly Cookie       | 7 days     | Silently renew access tokens |

- The refresh token is **never exposed** in JSON responses — it is set and read exclusively through `HttpOnly` cookies, which are not accessible by JavaScript
- The access token is validated on every protected endpoint using `[Authorize]`
- `ClockSkew = TimeSpan.Zero` enforces strict token expiration with no grace period

### Password Policy

- Minimum 6 characters
- Must include digits, lowercase, and uppercase letters
- Unique email required per user account

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- SQL Server (LocalDB or full instance)
- SMTP server (optional, for email features)

### 1. Clone the repository

```bash
git clone https://github.com/MoathEssa/DrivingLicenseManagementCenterBk.git
cd DrivingLicenseManagementCenterBk
```

### 2. Configure User Secrets

Navigate to the API project and configure secrets:

```bash
cd src/DrivingLicenseManagementCenter.API
dotnet user-secrets set "JwtSettings:SecretKey" "your-very-long-secret-key-minimum-32-chars"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=DrivingLicenseManagementCenterDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

> You can also update `appsettings.Development.json` directly during development.

### 3. Apply Database Migrations

```bash
cd src/DrivingLicenseManagementCenter.Infrastructure
dotnet ef database update --startup-project ../DrivingLicenseManagementCenter.API
```

### 4. Run the API

```bash
cd src/DrivingLicenseManagementCenter.API
dotnet run
```

The API will start at `https://localhost:7xxx`. Visit the interactive API documentation at:

```
https://localhost:7xxx/scalar
```

---

## Project Structure

```
src/
├── DrivingLicenseManagementCenter.API/
│   ├── Controllers/            → One controller per feature domain
│   ├── Middleware/             → Global exception handling middleware
│   └── Program.cs             → App bootstrapping, DI, middleware pipeline
│
├── DrivingLicenseManagementCenter.Application/
│   ├── Features/               → CQRS Handlers organized by feature
│   │   ├── Auth/
│   │   ├── Applications/
│   │   ├── Dashboard/
│   │   ├── DetainedLicenses/
│   │   ├── Drivers/
│   │   ├── International/
│   │   ├── People/
│   │   ├── Tests/
│   │   └── Users/
│   ├── Abstractions/           → Repository & service interfaces, DTOs
│   ├── Common/                 → ApiResponse, Result pattern, Behaviors
│   └── DependencyInjection.cs  → Registers MediatR + FluentValidation
│
├── DrivingLicenseManagementCenter.Domain/
│   └── Entities/               → Pure domain entities and enums
│
└── DrivingLicenseManagementCenter.Infrastructure/
    ├── Data/
    │   ├── AppDbContext.cs     → EF Core DbContext + entity configurations
    │   ├── Repositories/       → Generic + specialized repository implementations
    │   └── Migrations/         → EF Core migration history
    ├── Identity/               → ASP.NET Identity user/role setup
    ├── Services/               → SMTP email service
    └── DependencyInjection.cs  → Registers EF Core, Identity, JWT, Repositories
```

---

## Frontend

The React/TypeScript frontend that connects to this API is available at:  
👉 [DrivingLicenseManagementCenterFr](https://github.com/MoathEssa/DrivingLicenseManagementCenterFr)
