# RESTful Product API

## Overview

A RESTful Backend API solution developed using .NET 8 and ASP.NET Core Web API.

The project follows a layered architecture with focus on scalability, maintainability, security and clean code practices.

---

## Tech Stack

- .NET 8
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- FluentValidation
- Swagger / OpenAPI
- Serilog
- xUnit
- Moq
- Docker
- Docker Compose

---

## Architecture

The solution follows a layered architecture:

- API
- Application
- Domain
- Infrastructure

### Project Structure

```text
src/
├── API/
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── Validators/
│
├── Domain/
│   └── Entities/
│
└── Infrastructure/
    └── Data/
        ├── Repositories/
        ├── ApplicationDbContext.cs
        └── UnitOfWork.cs