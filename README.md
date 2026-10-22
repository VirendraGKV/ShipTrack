# 🚢 ShipTrack API

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C# 14](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20%2F%20DDD-blue.svg)](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
[![EF Core](https://img.shields.io/badge/ORM-EF%20Core%2010-purple.svg)](https://learn.microsoft.com/ef/core/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-CC292B?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server/)
[![Authentication](https://img.shields.io/badge/Auth-JWT%20Bearer-black?logo=jsonwebtokens&logoColor=white)](https://jwt.io/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**ShipTrack** is an enterprise-ready Logistics and Shipment Tracking Web API built with **ASP.NET Core 10**. Architected with strict adherence to **Clean Architecture** and **Domain-Driven Design (DDD)** principles, it provides end-to-end shipment lifecycle tracking, customer profile management, fine-grained role-based access control (RBAC), and customer-level data isolation.

---

## 📑 Table of Contents

- [System Architecture](#-system-architecture)
- [Key Features](#-key-features)
- [Domain State Machine](#-domain-state-machine)
- [Project Structure](#-project-structure)
- [Authentication & Role Permissions](#-authentication--role-permissions)
- [API Reference](#-api-reference)
- [Database Schema](#-database-schema)
- [Error Handling (RFC 7807)](#-error-handling-rfc-7807)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Configuration](#configuration)
  - [Database Migrations & Seeding](#database-migrations--seeding)
  - [Running the API](#running-the-api)
- [Security Guidelines](#-security-guidelines)
- [License](#-license)

---

## 🏛 System Architecture

The solution implements **Clean Architecture** with unidirectional inward dependencies. Business rules and domain models remain strictly decoupled from infrastructure frameworks, databases, and transport layers.

```
                    ┌─────────────────────────┐
                    │      ShipTrack.API      │  (Presentation & Web API)
                    └────────────┬────────────┘
                                 │
                    ┌────────────▼────────────┐
                    │  ShipTrack.Application  │  (Use Cases, DTOs & Interfaces)
                    └────────────┬────────────┘
                                 │
                    ┌────────────▼────────────┐
                    │    ShipTrack.Domain     │  (Entities, Enums & Rules)
                    └─────────────────────────┘
                                 ▲
                    ┌────────────┴────────────┐
                    │ ShipTrack.Infrastructure│  (EF Core, SQL Server, Identity)
                    └─────────────────────────┘
```

- **`ShipTrack.Domain`**: Core business domain models, invariants, value objects, and lifecycle transition rules with zero external dependencies.
- **`ShipTrack.Application`**: Application contracts, orchestration services, DTO mappings, pagination models, and repository interfaces.
- **`ShipTrack.Infrastructure`**: Persistence using EF Core, SQL Server database mappings, ASP.NET Core Identity authentication, and JWT token issuance.
- **`ShipTrack.API`**: RESTful endpoints, API versioning, JWT Bearer authentication, Swagger OpenAPI documentation, and RFC 7807 Global Exception Handling.

---

## 🌟 Key Features

- **Encapsulated Domain Model**: Entities guard their own state with private setters, domain validation, and backing fields (`_statusHistory`).
- **Strict Shipment Lifecycle State Machine**: Enforces valid business transitions (`Created` ➔ `PickedUp` ➔ `InTransit` ➔ `OutForDelivery` ➔ `Delivered`).
- **Auditable History Trail**: Every status change atomically records timestamp, actor-supplied notes, and geographical location.
- **Identity & RBAC**: Integrated ASP.NET Core Identity with role-based policies (`Admin`, `Staff`, `Customer`).
- **Customer Ownership Isolation**: Customers can only view and track shipments where they are registered as either the sender or receiver.
- **Standardized Error Handling**: Centralized `IExceptionHandler` returning RFC 7807 `ProblemDetails` with correlation `TraceId`.
- **Fast Pagination**: Server-side pagination with status filtering (`PageNumber`, `PageSize`, `Status`).
- **Strict Build Enforcement**: Configured via `Directory.Build.props` with `WarningLevel 5`, `AnalysisMode Recommended`, and style rules.

---

## 🔄 Domain State Machine

Shipments strictly follow predefined state transition rules defined in `ShipTrack.Domain.Entities.Shipment`:

```
                    ┌─────────────┐
                    │   Created   │
                    └──────┬──────┘
                           │
             ┌─────────────┴─────────────┐
             │                           │
             ▼                           ▼
      ┌─────────────┐             ┌─────────────┐
      │  PickedUp   │             │  Cancelled  │ (Terminal)
      └──────┬──────┘             └─────────────┘
             │
             ▼
      ┌─────────────┐
      │  InTransit  │◄──────────────────────────┐
      └──────┬──────┘                           │
             │                                  │
             ▼                                  │
   ┌───────────────────┐                        │
   │  OutForDelivery   │                        │
   └─────────┬─────────┘                        │
             │                                  │
      ┌──────┴──────┐                           │
      ▼             ▼                           │
┌───────────┐ ┌──────────────┐                  │
│ Delivered │ │DeliveryFailed├──────────────────┘
└───────────┘ └──────────────┘
 (Terminal)
```

| Current Status | Allowed Next Statuses | Description |
| :--- | :--- | :--- |
| **`Created`** | `PickedUp`, `Cancelled` | Initial state upon shipment creation. |
| **`PickedUp`** | `InTransit` | Carrier has collected package from sender. |
| **`InTransit`** | `OutForDelivery` | Package moving through logistics sorting facilities. |
| **`OutForDelivery`** | `Delivered`, `DeliveryFailed` | Courier is en route to recipient location. |
| **`DeliveryFailed`** | `InTransit` | Unsuccessful attempt; returned to hub for re-dispatch. |
| **`Delivered`** | *None* | Final terminal state. Package received by customer. |
| **`Cancelled`** | *None* | Final terminal state. Shipment aborted prior to dispatch. |

---

## 📂 Project Structure

```text
ShipTrack/
├── Directory.Build.props                  # Solution-wide compiler & code analysis rules
├── README.md                             # Project documentation
├── ShipTrack.slnx                        # Modern .NET solution file
├── ShipTrack.API/                        # Web API Presentation Layer
│   ├── Controllers/
│   │   ├── AuthController.cs             # Authentication & user claims endpoints
│   │   ├── CustomersController.cs        # Customer management endpoints
│   │   └── ShipmentsController.cs        # Shipment creation, tracking & status lifecycle
│   ├── Exceptions/
│   │   └── GlobalExceptionHandler.cs     # Central RFC 7807 ProblemDetails middleware
│   ├── appsettings.json                  # Application configuration
│   └── Program.cs                        # Composition root, DI & middleware pipeline
├── ShipTrack.Application/                # Application Layer
│   ├── Authentication/                   # Auth interfaces & DTOs
│   ├── DTOs/                             # Request/Response contracts
│   ├── Interfaces/                       # Repository & service abstractions
│   └── Services/                         # Use-case implementations
├── ShipTrack.Domain/                     # Enterprise Domain Layer
│   ├── Entities/
│   │   ├── Customer.cs                   # Customer entity with invariants
│   │   ├── Shipment.cs                   # Aggregate root with state machine logic
│   │   └── ShipmentStatusHistory.cs      # Immutable audit trail value/entity
│   └── Enums/
│       └── ShipmentStatus.cs             # Strongly-typed shipment states
└── ShipTrack.Infrastructure/             # Infrastructure & Persistence Layer
    ├── Data/
    │   ├── Migrations/                   # EF Core Code-First database migrations
    │   └── ShipTrackDbContext.cs         # IdentityDbContext & Fluent API configuration
    ├── Identity/                         # ApplicationUser, JWT service & seeders
    └── Repositories/                     # EF Core repository implementations
```

---

## 🔐 Authentication & Role Permissions

ShipTrack uses **JWT (JSON Web Token)** authentication with three distinct security roles:

| Endpoint | Method | Path | Required Role | Ownership Check |
| :--- | :---: | :--- | :--- | :---: |
| **Login** | `POST` | `/api/Auth/login` | *Public* | No |
| **Current User Info** | `GET` | `/api/Auth/me` | Authenticated | No |
| **Admin Diagnostics** | `GET` | `/api/Auth/admin-check` | `Admin` | No |
| **Create Customer** | `POST` | `/api/Customers` | `Admin`, `Staff` | No |
| **List Customers** | `GET` | `/api/Customers` | `Admin`, `Staff` | No |
| **Get Customer By ID** | `GET` | `/api/Customers/{id}` | `Admin`, `Staff`, `Customer` | Customer: Own ID only |
| **Create Shipment** | `POST` | `/api/Shipments` | `Admin`, `Staff` | No |
| **Get Shipment By ID** | `GET` | `/api/Shipments/{id}` | `Admin`, `Staff`, `Customer` | Customer: Sender/Receiver |
| **Track Shipment** | `GET` | `/api/Shipments/track/{trackingNumber}` | `Admin`, `Staff`, `Customer` | Customer: Sender/Receiver |
| **List Shipments (Paged)** | `GET` | `/api/Shipments` | `Admin`, `Staff` | No |
| **Update Status** | `PATCH`| `/api/Shipments/{id}/status` | `Admin`, `Staff` | No |
| **Cancel Shipment** | `PATCH`| `/api/Shipments/{id}/cancel` | `Admin`, `Staff` | No |
| **Status History** | `GET` | `/api/Shipments/{id}/history` | `Admin`, `Staff`, `Customer` | Customer: Sender/Receiver |

---

## 📡 API Reference

### 1. Authentication

#### `POST /api/Auth/login`
Authenticates user credentials and issues a signed JWT access token.

**Request:**
```json
{
  "email": "admin@shiptrack.com",
  "password": "Password123!"
}
```

**Response (`200 OK`):**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2026-10-22T17:30:00+00:00",
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "admin@shiptrack.com",
  "fullName": "ShipTrack Administrator",
  "roles": ["Admin"]
}
```

---

### 2. Customers

#### `POST /api/Customers`
Registers a new customer profile in the system.

**Request:**
```json
{
  "fullName": "Alice Johnson",
  "email": "alice.johnson@example.com",
  "phoneNumber": "+1-555-0199"
}
```

**Response (`201 Created`):**
```json
{
  "id": "e4f8d223-9366-4c91-a189-e15a9fba753b"
}
```

---

### 3. Shipments

#### `POST /api/Shipments`
Generates a new shipment with a unique tracking code (`SHP-XXXXXXXXXXXXXXXX`).

**Request:**
```json
{
  "senderCustomerId": "e4f8d223-9366-4c91-a189-e15a9fba753b",
  "receiverCustomerId": "f1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d",
  "weightKg": 4.750
}
```

**Response (`201 Created`):**
```json
{
  "id": "c7a8b9d0-1e2f-3a4b-5c6d-7e8f9a0b1c2d"
}
```

#### `PATCH /api/Shipments/{id}/status`
Transitions a shipment to its next valid lifecycle state.

**Request:**
```json
{
  "status": "InTransit",
  "notes": "Departed regional distribution hub.",
  "location": "Chicago Distribution Center, IL"
}
```

**Response (`204 No Content`)**

#### `GET /api/Shipments?pageNumber=1&pageSize=10&status=InTransit`
Retrieves a paginated list of shipments.

**Response (`200 OK`):**
```json
{
  "items": [
    {
      "id": "c7a8b9d0-1e2f-3a4b-5c6d-7e8f9a0b1c2d",
      "trackingNumber": "SHP-A1B2C3D4E5F6",
      "senderName": "Alice Johnson",
      "receiverName": "Bob Smith",
      "weightKg": 4.75,
      "status": "InTransit",
      "createdAt": "2026-10-22T10:15:30+00:00"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 1,
  "totalPages": 1
}
```

---

## 🗄 Database Schema

The database is managed via EF Core Code-First migrations with strict relational constraints:

```mermaid
erDiagram
    ApplicationUser ||--o| Customer : "links to"
    Customer ||--o{ Shipment : "sends"
    Customer ||--o{ Shipment : "receives"
    Shipment ||--|{ ShipmentStatusHistory : "has audit history"

    Customer {
        Guid Id PK
        string FullName "nvarchar(150)"
        string Email "nvarchar(256), Indexed"
        string PhoneNumber "nvarchar(30)"
    }

    Shipment {
        Guid Id PK
        string TrackingNumber "nvarchar(50), Unique"
        Guid SenderCustomerId FK "Restrict"
        Guid ReceiverCustomerId FK "Restrict"
        decimal WeightKg "precision(10,3)"
        int Status
        DateTimeOffset CreatedAt
    }

    ShipmentStatusHistory {
        Guid Id PK
        Guid ShipmentId FK "Cascade"
        int Status
        DateTimeOffset OccurredAt
        string Notes "nvarchar(500), nullable"
        string Location "nvarchar(200), nullable"
    }
```

---

## ⚠️ Error Handling (RFC 7807)

ShipTrack utilizes ASP.NET Core's `IExceptionHandler` pipeline to catch all unhandled exceptions centrally, emitting RFC 7807 compliant `ProblemDetails` with correlation identifiers:

```json
{
  "type": "about:blank",
  "title": "Conflict",
  "status": 409,
  "detail": "Cannot change shipment status from Delivered to PickedUp.",
  "instance": "/api/Shipments/c7a8b9d0-1e2f-3a4b-5c6d-7e8f9a0b1c2d/status",
  "traceId": "0HN123456789A:00000002"
}
```

| Exception Type | HTTP Status | Description |
| :--- | :---: | :--- |
| `ArgumentException` / `ArgumentOutOfRangeException` | `400 Bad Request` | Missing or invalid request parameters |
| `KeyNotFoundException` | `404 Not Found` | Entity does not exist |
| `InvalidOperationException` | `409 Conflict` | Domain invariant or state transition violation |
| Other unhandled exceptions | `500 Internal Server Error` | Unexpected server condition |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server/) (or SQL Server Express / LocalDB)
- IDE: Visual Studio 2026, JetBrains Rider, or VS Code with C# Dev Kit

### Configuration

Update your connection string and JWT signing secret in `ShipTrack.API/appsettings.json` (or use .NET `user-secrets` in development):

```json
{
  "ConnectionStrings": {
    "ShipTrackConnection": "Server=localhost;Database=ShipTrackDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Issuer": "ShipTrack.API",
    "Audience": "ShipTrack.Client",
    "SecretKey": "YOUR_SUPER_SECRET_KEY_MINIMUM_32_BYTES_LONG!"
  },
  "SeedAdmin": {
    "Enabled": true,
    "Email": "admin@shiptrack.com",
    "Password": "AdminPassword123!"
  }
}
```

Using User Secrets (Recommended for local dev):
```bash
cd ShipTrack.API
dotnet user-secrets set "Jwt:SecretKey" "YourDevelopmentSecretKeyWithAtLeast32BytesLength!"
dotnet user-secrets set "SeedAdmin:Password" "SecureAdminPassword123!"
```

### Database Migrations & Seeding

Apply EF Core migrations to create the database schema:

```bash
dotnet ef database update --project ShipTrack.Infrastructure --startup-project ShipTrack.API
```

Upon first startup, `IdentitySeeder` and `IdentityUserSeeder` automatically create the predefined roles (`Admin`, `Staff`, `Customer`) and the default development administrator account.

### Running the API

```bash
dotnet run --project ShipTrack.API
```

Once running, navigate to the interactive Swagger UI:
- **Swagger Documentation:** `https://localhost:7068/swagger` (or `http://localhost:5014/swagger`)

---

## 🛡 Security Guidelines

1. **Production Secrets**: Never commit plaintext `SecretKey` or production connection strings to Git. Use environment variables, Azure Key Vault, or AWS Secrets Manager.
2. **Key Entropy**: JWT `SecretKey` must be at least 256 bits (32 characters) for HMAC-SHA256 signing.
3. **Account Lockout**: Defaults to 5 consecutive failed attempts triggering a 15-minute account lock.

---

## 📄 License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.