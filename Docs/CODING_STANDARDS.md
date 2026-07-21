# Coding Standards

## General Principles

- Follow **SOLID** principles
- Prefer **explicit** over implicit
- Write code that is **readable first**, clever second
- Keep methods and classes small and focused

---

## C# Conventions

### Naming

| Element | Convention | Example |
|---------|-----------|---------|
| Classes | PascalCase | `PatientService` |
| Interfaces | PascalCase prefixed with `I` | `IPatientRepository` |
| Methods | PascalCase | `GetPatientById` |
| Properties | PascalCase | `FirstName` |
| Private fields | camelCase with underscore | `_patientRepository` |
| Local variables | camelCase | `patientList` |
| Constants | PascalCase | `MaxRetryCount` |
| Async methods | Suffix with `Async` | `GetPatientByIdAsync` |

### File Organization

- One class per file
- File name must match class name
- Group members: fields → constructors → properties → public methods → private methods

### Async / Await

- All I/O operations must be `async`
- Always `await` Tasks — do not use `.Result` or `.Wait()`
- Pass `CancellationToken` where appropriate

---

## API Layer

- Controllers should be thin — delegate logic to services
- Use `[ApiController]` and `[Route]` attributes
- Return `ActionResult<T>` with appropriate HTTP status codes
- Use DTOs for all request/response models — never expose domain entities directly

---

## Dependency Injection

- Register services in `Program.cs` or dedicated extension methods
- Use constructor injection only
- Prefer interfaces over concrete types

---

## Error Handling

- Use global exception middleware for unhandled exceptions
- Return structured error responses (see [API.md](API.md))
- Do not swallow exceptions silently

---

## Validation

- Use **FluentValidation** for request DTO validation
- Validate at the application layer boundary
- Return `400 Bad Request` with field-level error details

---

## Security

- Never store plain-text passwords — use `BCrypt` or ASP.NET Core Identity hashing
- Never log sensitive data (passwords, tokens, PII)
- Sanitize all inputs
- Follow the principle of least privilege for roles

---

## Testing

- Unit test all service and domain logic
- Integration test all API endpoints
- Test naming: `MethodName_Scenario_ExpectedResult`
- Use `xUnit` as the test framework
- Aim for meaningful coverage, not just high percentages

---

## Git Commit Messages

Follow [Conventional Commits](https://www.conventionalcommits.org/):

```
feat: add patient registration endpoint
fix: resolve null reference in appointment service
docs: update API reference
refactor: extract patient validation logic
test: add unit tests for doctor service
```
