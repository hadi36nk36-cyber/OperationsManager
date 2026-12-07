# OperationManager

**OperationManager** is a backend-oriented management system built with ASP.NET Core Web API. It is designed to manage organizational operations, employees, tasks, projects, attendance, and other business activities through a structured and maintainable architecture.

## Features

- Employee management
- Department and position management
- Project and work task management
- Task search and filtering
- Attendance management
- Leave request management
- Meeting and meeting attendee management
- Announcement management
- Document management
- Custom JWT-based authentication
- Access Token and Refresh Token
- Password hashing using PBKDF2
- Input validation with FluentValidation
- Centralized exception handling
- Repository and Service layers
- Entity Framework Core with PostgreSQL
- Automated tests for selected entities and business rules

## Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Web API
- **ORM:** Entity Framework Core
- **Database:** PostgreSQL
- **Authentication:** JWT Bearer
- **Password Hashing:** PBKDF2
- **Validation:** FluentValidation
- **Object Mapping:** AutoMapper
- **API Documentation:** Scalar / OpenAPI
- **Logging:** Serilog
- **Testing:** .NET Testing Framework

## Architecture

The project follows a layered architecture to separate business logic, data access, and API responsibilities.

```text
OperationsManager.Api
│
├── Application
│   ├── DTOs
│   ├── Interfaces
│   │   ├── Repositoreis
│   │   └── Services
│   └── Services
│
├── Domain
│   ├── Entities
│   ├── Enums
│   └── Exceptions
│
├── Infrastructure
│   └── Services
│
├── Persistence
│   ├── Repositories
│   └── AppDbContext
│
└── Controllers
```

### Architectural Responsibilities

- **Domain:** Contains entities, enums, and domain exceptions.
- **Application:** Contains DTOs, service interfaces, repository interfaces, and application services.
- **Persistence:** Handles database access and repository implementations using Entity Framework Core.
- **Infrastructure:** Provides supporting technical services.
- **Controllers:** Expose application functionality through REST API endpoints.

The Service layer handles application logic and business rules, while the Repository layer is responsible for database operations and persistence.

## Authentication & Security

The project implements a custom JWT authentication system without ASP.NET Core Identity.

Implemented security features:

- User registration and login
- JWT Access Token generation
- Refresh Token generation and rotation
- PBKDF2 password hashing
- Password verification using stored salt and hash
- Token expiration validation
- Authentication middleware
- Centralized authentication exception handling

### Token Configuration

| Token | Lifetime |
|---|---|
| Access Token | 15 minutes |
| Refresh Token | 7 days |

## Authorization

Role-Based Authorization is currently **In Progress**.

The authentication infrastructure is implemented. Role configuration, endpoint access restrictions, and final authorization testing are planned for the next development stage.

## Exception Handling

The application uses centralized exception handling through custom exceptions and middleware.

Database-related errors are handled in the Repository layer and translated into application-level exceptions. The middleware processes exceptions and returns appropriate HTTP responses.

## Validation

The project separates input validation from business-rule validation:

- **FluentValidation:** Validates incoming DTOs and input formats.
- **Service Layer:** Handles dynamic validation and business rules.

## Getting Started

### Prerequisites

- .NET 10 SDK
- PostgreSQL
- Visual Studio
- Git

### Installation

Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/OperationManager.git
```

Navigate to the project directory:

```bash
cd OperationManager
```

Configure your database connection string and JWT settings in your local configuration.

Make sure PostgreSQL is running.

Restore dependencies:

```bash
dotnet restore
```

### Database Migration

Open Visual Studio and navigate to:

**Tools → NuGet Package Manager → Package Manager Console**

Select `OperationsManager.Api` as the Default Project.

Apply database migrations:

```powershell
Update-Database
```

### Run the Application

Run the application from Visual Studio or use:

```bash
dotnet run --project OperationsManager.Api
```

### API Documentation

The project uses Scalar for interactive API documentation.

After running the application, access:

```text
https://localhost:7000/scalar
```

OpenAPI documentation is available at:

```text
https://localhost:7000/openapi/v1.json
```

> Replace configuration placeholders with your own local values. Never commit real database credentials or JWT signing keys to source control.

## Testing

The solution includes a dedicated test project.

Run automated tests using:

```bash
dotnet test
```

## Project Status

<details>
<summary>Development progress</summary>

- [x] Core domain entities
- [x] DTOs and data transfer structures
- [x] Repository layer
- [x] Service layer
- [x] REST API controllers
- [x] Database integration
- [x] Input and business-rule validation
- [x] Centralized exception handling
- [x] JWT authentication
- [x] Access Token and Refresh Token
- [x] Automated tests
- [x] Final manual testing
- [ ] Role-Based Authorization

</details>

## Purpose

This project was developed to practice and demonstrate backend engineering concepts, including layered architecture, separation of concerns, database design, authentication, validation, exception handling, and maintainable application development.

---

## Acknowledgment

This README was edited with the assistance of AI.