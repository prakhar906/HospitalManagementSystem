# Setup Guide

## Prerequisites

| Tool | Minimum Version | Notes |
|------|----------------|-------|
| .NET SDK | 8.0+ | [Download](https://dotnet.microsoft.com/download) |
| SQL Server | 2019+ | LocalDB is sufficient for development |
| Visual Studio / VS Code | Latest | VS Code with C# Dev Kit recommended |
| Git | Any | |

---

## 1. Clone the Repository

```bash
git clone <repository-url>
cd HospitalManagementSystem
```

## 2. Configure the Database

1. Open `src/appsettings.Development.json`
2. Update the `ConnectionStrings:DefaultConnection` value to point to your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HospitalManagementDB;Trusted_Connection=True;"
  }
}
```

## 3. Apply Migrations

```bash
cd src
dotnet ef database update
```

## 4. Configure JWT Settings

In `appsettings.Development.json`, set your JWT secret:

```json
{
  "Jwt": {
    "Key": "<your-secret-key>",
    "Issuer": "HospitalManagementSystem",
    "Audience": "HospitalManagementSystem",
    "ExpiryMinutes": 60
  }
}
```

> **Security:** Never commit real secrets to source control. Use environment variables or a secrets manager in production.

## 5. Run the Application

```bash
dotnet run --project src
```

The API will be available at `https://localhost:5001` by default. Swagger UI is accessible at `/swagger`.

## 6. Run Tests

```bash
dotnet test
```

---

## Troubleshooting

- **Migration errors:** Ensure the connection string is correct and SQL Server is running.
- **Port conflicts:** Update `launchSettings.json` to use a different port.
