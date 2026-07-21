# Hospital Management System

> An enterprise-grade Hospital Management System backend built with **ASP.NET Core Web API**, following **Clean Architecture** and modern software engineering practices.

---

# 📖 Overview

This project is being developed to learn and implement enterprise backend development using:

- ASP.NET Core Web API
- Clean Architecture
- Entity Framework Core
- SQL Server
- JWT Authentication
- Unit Testing
- Docker

The project follows a **documentation-first** approach where architecture and design decisions are documented before implementation.

---

# 🚀 Current Progress

### ✅ Completed

- Project planning
- Documentation setup
- Solution creation
- Clean Architecture project structure
- Domain project
- Application project
- Project references
- BaseEntity
- Patient entity
- Department entity
- Doctor entity
- Department → Doctor relationship

### 🟡 In Progress

- Domain Modeling

### ⏭️ Next

- Appointment entity
- Value Objects
- Domain Validation

---

# 🏗 Architecture

```
Hospital.API
      │
      ▼
Hospital.Application
      │
      ▼
Hospital.Domain
      ▲
      │
Hospital.Infrastructure
      │
      ▼
Hospital.Persistence
      │
      ▼
SQL Server
```

---

# 🛠 Tech Stack

- ASP.NET Core Web API
- C#
- .NET
- SQL Server
- Entity Framework Core
- JWT Authentication
- FluentValidation
- Serilog
- xUnit
- Swagger
- Git & GitHub

---

# 📁 Project Structure

```
HospitalManagementSystem/

├── docs/
├── src/
│   ├── Hospital.Domain/
│   └── Hospital.Application/
├── tests/
├── README.md
└── .gitignore
```

---

# 📚 Documentation

Project documentation is available in the `docs` folder.

- PROJECT_STATUS.md
- ROADMAP.md
- ARCHITECTURE.md
- DATABASE.md
- API.md
- CHANGELOG.md
- SETUP.md

---

# 🗺 Roadmap

- ✅ Project Foundation
- 🟡 Domain Modeling
- ⏳ Infrastructure
- ⏳ Database & EF Core
- ⏳ API Development
- ⏳ Authentication
- ⏳ Testing
- ⏳ Deployment

---

# 🤝 Purpose

This project is built for learning, portfolio, and interview preparation while following real-world enterprise development practices.

---

# 📄 License

This project is intended for educational and portfolio purposes.