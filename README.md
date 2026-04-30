# UserManagementAPI

A **ASP.NET Core 8 Web API** built for TechHive Solutions to manage internal user records.  
Developed across three activities using **Microsoft Copilot** for code generation, debugging, and middleware implementation.

---

## Grading Criteria Checklist

| Criterion | Where to find it |
|---|---|
| ✅ GitHub Repository | This repository |
| ✅ CRUD Endpoints (GET, POST, PUT, DELETE) | `Controllers/UsersController.cs` |
| ✅ Copilot Used to Debug | Inline comments in every file; summary below |
| ✅ Validation (valid data only) | `DTOs/UserDtos.cs` + `Services/UserService.cs` |
| ✅ Middleware (logging + authentication) | `Middleware/` — three middleware classes |

---

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs          # CRUD endpoints (Activities 1 & 2)
├── DTOs/
│   └── UserDtos.cs                 # CreateUserDto / UpdateUserDto with validation rules
├── Middleware/
│   ├── ErrorHandlingMiddleware.cs  # Catches all unhandled exceptions (Activity 3)
│   ├── AuthenticationMiddleware.cs # Bearer token auth, returns 401 (Activity 3)
│   └── LoggingMiddleware.cs        # Logs method, path, status, elapsed (Activity 3)
├── Models/
│   └── User.cs                     # User entity
├── Services/
│   ├── IUserService.cs             # Interface (for testability)
│   └── UserService.cs              # In-memory implementation with seed data
├── Properties/
│   └── launchSettings.json
├── Program.cs                      # App setup + middleware pipeline
├── appsettings.json
├── appsettings.Development.json
└── UserManagementAPI.csproj
```

---

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run the API

```bash
git clone https://github.com/<your-username>/UserManagementAPI.git
cd UserManagementAPI
dotnet run
```

The app starts at **http://localhost:5000**.  
Open **http://localhost:5000/swagger** to explore and test all endpoints in the browser.

---

## Authentication

All `/api/*` routes require a **Bearer token** in the `Authorization` header:

```
Authorization: Bearer token-admin-abc123
```

**Valid test tokens:**

| Token | Use |
|-------|-----|
| `token-admin-abc123` | Admin scenarios |
| `token-user-xyz456` | Regular user scenarios |
| `token-test-999` | Test scripts |

Missing or wrong token → **401 Unauthorized**.

---

## API Endpoints

### Health Check
```
GET /health
```
No authentication required. Returns `{ "status": "OK" }`.

---

### Get All Users
```
GET /api/users
GET /api/users?role=admin
```

**Response 200:**
```json
{
  "count": 3,
  "users": [
    { "id": 1, "name": "Alice Johnson", "email": "alice@example.com", "age": 28, "role": "admin", ... }
  ]
}
```

---

### Get User by ID
```
GET /api/users/{id}
```
**200** — user found  
**404** — `{ "error": "User with ID 99 was not found." }`

---

### Create User
```
POST /api/users
Content-Type: application/json
Authorization: Bearer token-admin-abc123
```

**Body:**
```json
{
  "name":  "Jane Doe",
  "email": "jane@example.com",
  "age":   25,
  "role":  "user"
}
```

**Validation rules:**

| Field | Required | Rules |
|-------|----------|-------|
| `name` | ✅ | 2–100 characters |
| `email` | ✅ | Valid format, unique |
| `age` | No | Integer 1–120 |
| `role` | No | `admin` / `user` / `moderator` (default: `user`) |

**201 Created:**
```json
{ "message": "User created successfully.", "user": { ... } }
```
**400** — validation error with field-level detail  
**409** — duplicate email

---

### Update User
```
PUT /api/users/{id}
Content-Type: application/json
Authorization: Bearer token-admin-abc123
```

All fields optional — only what you send gets updated:
```json
{ "age": 26 }
```

**200** — updated user  
**404** — not found  
**409** — duplicate email

---

### Delete User
```
DELETE /api/users/{id}
Authorization: Bearer token-admin-abc123
```

**200** — deleted user returned  
**404** — not found

---

## Middleware Pipeline

Registered in `Program.cs` in the order required by Activity 3, Step 5:

```
Request →
  [1] ErrorHandlingMiddleware   ← outermost, catches all exceptions
  [2] AuthenticationMiddleware  ← gates all /api/* paths
  [3] LoggingMiddleware         ← logs every passing request + response
      → Controller
```

### LoggingMiddleware
Logs to the console:
```
[REQUEST]  GET /api/users — IP: ::1 — 2024-04-28T12:00:00Z
[RESPONSE] GET /api/users — 200 — 4ms
```

### AuthenticationMiddleware
- Reads `Authorization: Bearer <token>` header
- Returns `401` with `WWW-Authenticate: Bearer` if missing/invalid
- Whitelists `/health` and `/swagger` paths

### ErrorHandlingMiddleware
- Wraps the entire pipeline in a try/catch
- Returns consistent JSON: `{ "error": "Internal server error.", "message": "...", "timestamp": "..." }`
- Logs full stack trace with `LogError`

---

## How Copilot Was Used

### Activity 1 — Writing & Enhancing Code
| File | What Copilot helped with |
|------|--------------------------|
| `UsersController.cs` | Scaffolded the CRUD skeleton from the prompt *"Generate CRUD endpoints for a User entity in ASP.NET Core Web API"* |
| `UsersController.cs` | Suggested `CreatedAtAction()` for POST so the response includes a `Location` header |
| `UsersController.cs` | Explained the benefits of `[ApiController]` (automatic model-state 400, binding source inference) |

### Activity 2 — Debugging
| File | Bug Copilot identified |
|------|------------------------|
| `UserService.cs` | **Email duplicate check used `==` not `OrdinalIgnoreCase`** — `ALICE@Example.com` bypassed the check |
| `UserService.cs` | **Partial update overwrote fields with null** — Copilot suggested the null-coalescing pattern (`dto.Name ?? user.Name`) |
| `UsersController.cs` | **Missing try/catch** — API crashed on null reference; Copilot added error handling and `LogError` |
| `UserService.cs` | **`_nextId` not incremented atomically** — Copilot flagged the race condition and suggested `Interlocked.Increment` for thread safety |

### Activity 3 — Middleware
| File | What Copilot helped with |
|------|--------------------------|
| `LoggingMiddleware.cs` | Generated from the prompt *"Generate middleware to log HTTP requests and responses in ASP.NET Core"*; also suggested `Stopwatch` for accurate timing |
| `ErrorHandlingMiddleware.cs` | Suggested calling `context.Response.Clear()` before writing to avoid "headers already sent" exceptions |
| `AuthenticationMiddleware.cs` | Suggested the `_publicPaths` whitelist pattern; added the `WWW-Authenticate` header per RFC 6750 |
| `Program.cs` | Recommended the correct pipeline order: error handling first, auth second, logging third |

---

## Testing with Postman

Import the base URL `http://localhost:5000` and set the header:
```
Authorization: Bearer token-admin-abc123
```

**Example test cases to cover edge cases (Activity 2):**

| Test | Expected |
|------|----------|
| `POST /api/users` — missing name | 400 with field error |
| `POST /api/users` — invalid email `notanemail` | 400 |
| `POST /api/users` — age `-1` | 400 |
| `POST /api/users` — duplicate email | 409 |
| `GET /api/users/9999` — non-existent ID | 404 |
| `DELETE /api/users/9999` | 404 |
| `GET /api/users` — no token | 401 |
| `GET /api/users` — wrong token | 401 |

---

## License

MIT
