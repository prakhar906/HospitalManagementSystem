# Database Design

## Overview

- **Database:** SQL Server (Planned)
- **ORM:** Entity Framework Core (Code-First)
- **Primary Key:** Guid
- **Time Standard:** UTC

---

# Current Domain Model

## Entities

- Patient
- Doctor
- Department

## Upcoming Entities

- Appointment
- User

---

# Relationships

Current:

```
Department (1)
        │
        ▼
Doctor (*)
```

Upcoming:

```
Patient (1)
        │
        ▼
Appointment
        ▲
        │
Doctor (1)
```

---

# Planned Tables

| Table | Status |
|--------|--------|
| Patients | 🟡 Domain Entity Created |
| Doctors | 🟡 Domain Entity Created |
| Departments | 🟡 Domain Entity Created |
| Appointments | ⏳ Planned |
| Users | ⏳ Planned |

---

# Naming Conventions

- Tables → PascalCase (Plural)
- Columns → PascalCase
- Primary Keys → `Id`
- Foreign Keys → `<EntityName>Id`

Examples:

```
DepartmentId
DoctorId
PatientId
```

---

# Migration Status

⏳ Entity Framework Core not configured yet.

Migrations will be added after the Infrastructure and Persistence layers are completed.

---

# Next Step

- Implement Appointment entity
- Configure Entity Framework Core
- Create DbContext
- Generate first migration