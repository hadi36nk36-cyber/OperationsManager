OperationManager

OperationManager is a backend-oriented organizational management system built with ASP.NET Core Web API and .NET 10. It is designed to manage organizational operations, employees, tasks, projects, attendance, and other business activities through a structured and maintainable architecture.

Features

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
- Role-Based Authorization
- Password hashing using PBKDF2
- Input validation with FluentValidation
- Centralized exception handling
- Global API rate limiting
- Repository and Service layers
- Entity Framework Core with PostgreSQL
- Automated unit tests
- CI workflow using GitHub Actions

Tech Stack

- Language: C#
- Framework: .NET 10 / ASP.NET Core Web API
- ORM: Entity Framework Core
- Database: PostgreSQL
- Authentication: JWT Bearer
- Password Hashing: PBKDF2
- Authorization: Role-Based Authorization
- Validation: FluentValidation
- Object Mapping: AutoMapper
- API Documentation: Scalar / OpenAPI
- Logging: Serilog
- Testing: xUnit / Moq
- CI/CD: GitHub Actions
- Rate Limiting: ASP.NET Core Rate Limiting

Architecture

The project follows a layered architecture to separate business logic, data access, and API responsibilities.

OperationsManager.Api
│
├── Application
│   ├── DTOs
│   ├── Interfaces
│   │   ├── Repositories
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

Architectural Responsibilities

- Domain: Contains entities, enums, and domain exceptions.
- Application: Contains DTOs, service interfaces, repository interfaces, and application services.
- Persistence: Handles database access and repository implementations using Entity Framework Core.
- Infrastructure: Provides supporting technical services.
- Controllers: Expose application functionality through REST API endpoints.

The Service layer handles application logic and business rules, while the Repository layer is responsible for database operations and persistence.

Authentication & Security

The project implements a custom JWT authentication system without ASP.NET Core Identity.

Implemented security features:

- User registration restricted to administrators
- User login
- JWT Access Token generation
- Refresh Token generation and rotation
- PBKDF2 password hashing
- Password verification using stored salt and hash
- Token expiration validation
- Authentication middleware
- Centralized authentication exception handling

Token Configuration

Token| Lifetime
Access Token| 15 minutes
Refresh Token| 7 days

Authorization

The project implements Role-Based Authorization to control access to protected API endpoints.

Implemented authorization features:

- Role-based access control using JWT claims
- Admin and DepartmentManager roles
- Admin-only access to user management endpoints
- Admin-only access to user registration
- Role restrictions on selected organizational management endpoints
- Authenticated access to protected endpoints

Authorization attributes are applied directly to controllers and endpoints using ASP.NET Core authorization mechanisms.

Authorization implementation and testing are completed.

Rate Limiting

The application uses ASP.NET Core Rate Limiting to control incoming API requests.

Implemented features:

- Global rate limiting
- Request throttling to help protect API availability
- Configurable request limits

Exception Handling

The application uses centralized exception handling through custom exceptions and middleware.

Database-related errors are handled in the Repository layer and translated into application-level exceptions. The middleware processes exceptions and returns appropriate HTTP responses.

Validation

The project separates input validation from business-rule validation:

- FluentValidation: Validates incoming DTOs and input formats.
- Service Layer: Handles dynamic validation and business rules.

CI/CD

The project uses GitHub Actions to automate the Continuous Integration workflow.

Implemented CI capabilities:

- Automated dependency restoration
- Solution build
- Automated test execution

The CI workflow helps verify code changes before they are integrated.

Actual deployment to a hosting environment is not included in the current project status.

Getting Started

Prerequisites

- .NET 10 SDK
- PostgreSQL
- Visual Studio
- Git

Installation

Clone the repository:

git clone https://github.com/YOUR_USERNAME/OperationsManager.git

Navigate to the project directory:

cd OperationsManager

Configure your database connection string and JWT settings in your local configuration.

Make sure PostgreSQL is running.

Restore dependencies:

dotnet restore

Database Migration

Open Visual Studio and navigate to:

Tools → NuGet Package Manager → Package Manager Console

Select "OperationsManager.Api" as the Default Project.

Apply database migrations:

Update-Database

Run the Application

Run the application from Visual Studio or use:

dotnet run --project OperationsManager.Api

API Documentation

The project uses Scalar for interactive API documentation.

After running the application, access:

https://localhost:7000/scalar

OpenAPI documentation is available at:

https://localhost:7000/openapi/v1.json

«Replace configuration placeholders with your own local values. Never commit real database credentials or JWT signing keys to source control.»

Testing

The solution includes a dedicated test project for automated testing.

Run automated tests using:

dotnet test

Project Status

<details>
<summary>Development progress</summary>Core Development

- [x] Core domain entities
- [x] DTOs and data transfer structures
- [x] Repository layer
- [x] Service layer
- [x] REST API controllers
- [x] Database integration
- [x] Input and business-rule validation
- [x] Centralized exception handling

Authentication & Security

- [x] JWT authentication
- [x] Access Token and Refresh Token
- [x] PBKDF2 password hashing
- [x] Role-Based Authorization
- [x] Endpoint access restrictions
- [x] Global rate limiting

Quality & Automation

- [x] Automated tests
- [x] Manual API testing
- [x] GitHub Actions CI workflow
- [x] Automated build and test execution

Deployment

- [ ] Cloud / VPS hosting
- [ ] Production deployment
- [ ] Deployment automation (CD)

</details>Purpose

This project was developed to practice and demonstrate backend engineering concepts, including layered architecture, separation of concerns, database design, authentication, authorization, validation, exception handling, automated testing, and CI workflows.

---

Acknowledgment

This README was edited with the assistance of AI.
