# Database Design

## Overview

- **DBMS:** SQL Server 2019+
- **ORM:** Entity Framework Core (Code-First)
- **Migrations:** Managed via `dotnet ef`

---

## Core Tables

### Patients

| Column | Type | Constraints |
|--------|------|-------------|
| Id | UNIQUEIDENTIFIER | PK, default NEWID() |
| FirstName | NVARCHAR(100) | NOT NULL |
| LastName | NVARCHAR(100) | NOT NULL |
| DateOfBirth | DATE | NOT NULL |
| Gender | NVARCHAR(10) | NOT NULL |
| Phone | NVARCHAR(20) | |
| Email | NVARCHAR(200) | |
| Address | NVARCHAR(500) | |
| CreatedAt | DATETIME2 | NOT NULL |
| UpdatedAt | DATETIME2 | |

### Doctors

| Column | Type | Constraints |
|--------|------|-------------|
| Id | UNIQUEIDENTIFIER | PK |
| FirstName | NVARCHAR(100) | NOT NULL |
| LastName | NVARCHAR(100) | NOT NULL |
| Specialization | NVARCHAR(100) | NOT NULL |
| Phone | NVARCHAR(20) | |
| Email | NVARCHAR(200) | |
| CreatedAt | DATETIME2 | NOT NULL |

### Appointments

| Column | Type | Constraints |
|--------|------|-------------|
| Id | UNIQUEIDENTIFIER | PK |
| PatientId | UNIQUEIDENTIFIER | FK → Patients |
| DoctorId | UNIQUEIDENTIFIER | FK → Doctors |
| AppointmentDate | DATETIME2 | NOT NULL |
| Status | NVARCHAR(50) | NOT NULL |
| Notes | NVARCHAR(1000) | |
| CreatedAt | DATETIME2 | NOT NULL |

### Users (Auth)

| Column | Type | Constraints |
|--------|------|-------------|
| Id | UNIQUEIDENTIFIER | PK |
| Username | NVARCHAR(100) | NOT NULL, UNIQUE |
| PasswordHash | NVARCHAR(500) | NOT NULL |
| Role | NVARCHAR(50) | NOT NULL |
| CreatedAt | DATETIME2 | NOT NULL |

---

## Relationships

- A **Patient** can have many **Appointments**
- A **Doctor** can have many **Appointments**
- An **Appointment** belongs to one **Patient** and one **Doctor**

---

## Naming Conventions

- Tables: PascalCase, plural (e.g., `Patients`, `Appointments`)
- Columns: PascalCase
- Foreign keys: `<EntityName>Id`
- Indexes: `IX_<Table>_<Column>`

---

## Migrations

```bash
# Add a new migration
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/API

# Apply migrations
dotnet ef database update --project src/Infrastructure --startup-project src/API

# Revert last migration
dotnet ef migrations remove --project src/Infrastructure --startup-project src/API
```
