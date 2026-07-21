# API Reference

## Base URL

```
https://localhost:5001/api
```

Swagger UI: `https://localhost:5001/swagger`

---

## Authentication

All protected endpoints require a Bearer token in the `Authorization` header:

```
Authorization: Bearer <token>
```

### Auth Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/auth/login` | Obtain JWT token | No |
| POST | `/auth/refresh` | Refresh JWT token | No |

---

## Patients

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/patients` | List all patients | Yes |
| GET | `/patients/{id}` | Get patient by ID | Yes |
| POST | `/patients` | Create a patient | Yes |
| PUT | `/patients/{id}` | Update a patient | Yes |
| DELETE | `/patients/{id}` | Delete a patient | Yes (Admin) |

---

## Doctors

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/doctors` | List all doctors | Yes |
| GET | `/doctors/{id}` | Get doctor by ID | Yes |
| POST | `/doctors` | Create a doctor | Yes (Admin) |
| PUT | `/doctors/{id}` | Update a doctor | Yes (Admin) |
| DELETE | `/doctors/{id}` | Delete a doctor | Yes (Admin) |

---

## Appointments

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/appointments` | List appointments | Yes |
| GET | `/appointments/{id}` | Get appointment by ID | Yes |
| POST | `/appointments` | Book an appointment | Yes |
| PUT | `/appointments/{id}` | Update appointment | Yes |
| DELETE | `/appointments/{id}` | Cancel appointment | Yes |

---

## Response Format

All responses follow a consistent envelope:

```json
{
  "success": true,
  "data": { },
  "message": "string",
  "errors": []
}
```

## HTTP Status Codes

| Code | Meaning |
|------|---------|
| 200 | OK |
| 201 | Created |
| 204 | No Content |
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Not Found |
| 500 | Internal Server Error |
