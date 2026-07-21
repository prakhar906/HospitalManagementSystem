# Architecture

> This document explains the architectural design of the Hospital Management System. It defines how different layers communicate, the responsibility of each project, and the design principles followed throughout development.

---

# Architecture Style

The Hospital Management System follows **Clean Architecture**.

The primary goal of Clean Architecture is to separate business logic from implementation details such as databases, frameworks, and external services.

This architecture makes the application:

- Easy to maintain
- Easy to test
- Easy to extend
- Independent of frameworks
- Independent of databases

---

# High Level Architecture

```
                Client
                   │
                   ▼
        Hospital.API (Presentation)
                   │
                   ▼
    Hospital.Application (Business Logic)
                   │
                   ▼
        Hospital.Domain (Core Business)
                   ▲
                   │
Hospital.Infrastructure (External Services)
                   │
                   ▼
Hospital.Persistence (Database Access)
                   │
                   ▼
              SQL Server
```

---

# Dependency Rule

Dependencies always point **towards the Domain layer**.

```
API
 ↓
Application
 ↓
Domain

Infrastructure
 ↓
Domain

Persistence
 ↓
Domain
```

The Domain project must never depend on any other project.

---

# Project Structure

```
HospitalManagementSystem

src/

    Hospital.API

    Hospital.Application

    Hospital.Domain

    Hospital.Infrastructure

    Hospital.Persistence

tests/

    Hospital.UnitTests

    Hospital.IntegrationTests
```

---

# Layer Responsibilities

---

## Hospital.API

### Responsibility

Acts as the entry point of the application.

Receives HTTP requests from clients.

Returns HTTP responses.

### Contains

- Controllers
- Program.cs
- Dependency Injection Registration
- Middleware Registration
- Swagger Configuration
- Authentication Configuration

### Should NOT contain

- Business Logic
- SQL Queries
- Entity Framework Code

---

## Hospital.Application

### Responsibility

Contains all business use cases.

This layer coordinates the application's behavior.

### Contains

- Services
- Interfaces
- DTOs
- Validators
- Use Cases
- Mapping
- Business Rules

### Should NOT contain

- SQL Queries
- Controllers
- Framework-specific code

---

## Hospital.Domain

### Responsibility

Represents the core of the application.

Everything important lives here.

### Contains

- Entities
- Enums
- Value Objects
- Domain Interfaces
- Domain Exceptions

### Should NOT contain

- Database Code
- ASP.NET Core
- Entity Framework
- Logging
- HTTP

The Domain project should remain completely independent.

---

## Hospital.Persistence

### Responsibility

Handles all database-related operations.

### Contains

- DbContext
- Entity Configurations
- Migrations
- Repository Implementations

### Should NOT contain

- Controllers
- Business Logic

---

## Hospital.Infrastructure

### Responsibility

Communicates with external systems.

### Contains

- Email Service
- JWT Service
- File Storage
- Logging Providers
- Third-party Integrations

### Should NOT contain

- Business Rules

---

# Request Flow

A typical request follows this sequence:

```
Client

↓

Controller

↓

Application Service

↓

Repository Interface

↓

Repository Implementation

↓

Database

↓

Repository

↓

Application

↓

Controller

↓

Client
```

Business logic is always executed inside the Application layer.

---

# Why Clean Architecture?

We chose Clean Architecture because it provides:

- Separation of Concerns
- Better Testability
- High Maintainability
- Scalability
- Flexibility
- Enterprise-Level Structure

---

# Design Principles

The project follows the following principles:

- SOLID Principles
- Separation of Concerns
- Dependency Inversion
- Single Responsibility
- DRY (Don't Repeat Yourself)
- KISS (Keep It Simple)
- YAGNI (You Aren't Gonna Need It)

---

# Dependency Injection

Dependency Injection will be used throughout the application.

Benefits:

- Loose Coupling
- Easier Testing
- Better Maintainability

---

# Error Handling Strategy

Global Exception Middleware will handle all unhandled exceptions.

Every API will return a standardized response format.

---

# Logging Strategy

Logging will be implemented using Serilog.

Logs will include:

- Information
- Warning
- Error
- Critical

---

# Authentication Strategy

Authentication will be implemented using JWT.

Authorization will use Role-Based Access Control (RBAC).

---

# Validation Strategy

Validation will be implemented using FluentValidation.

Validation rules will remain separate from Controllers.

---

# Database Strategy

Database access will use:

- SQL Server
- Entity Framework Core
- Code First Approach
- Migrations

---

# Testing Strategy

Testing will include:

- Unit Tests
- Integration Tests

Business logic should always be testable without starting the API.

---

# Future Improvements

Future versions may include:

- CQRS
- MediatR
- Redis Caching
- Background Jobs
- Event-Driven Architecture
- Microservices
- API Gateway
- Distributed Logging

These features are intentionally excluded from Version 1.0 to keep the learning path structured.

---

# Architecture Rules

The following rules must never be violated:

✅ Business logic belongs in the Application layer.

✅ Domain must remain independent.

✅ Controllers should remain thin.

✅ Database access only through the Persistence layer.

✅ External services only through the Infrastructure layer.

✅ Never bypass the architecture.

---

# Summary

This architecture is designed to simulate a real-world enterprise backend application while keeping the project modular, maintainable, scalable, and easy to understand.

Every new feature added to the project must follow the architecture described in this document.

# Current Domain Model

## BaseEntity

All entities inherit from BaseEntity.

Properties:

- Id
- CreatedOnUtc
- ModifiedOnUtc

---

## Entities

### Patient

Represents a hospital patient.

Properties:
- FirstName
- LastName
- DateOfBirth

---

### Department

Represents a hospital department.

Properties:
- Name
- Description

Relationships:
- One Department has many Doctors.

---

### Doctor

Represents a hospital doctor.

Properties:
- FirstName
- LastName
- Specialization

Relationships:
- Belongs to one Department.