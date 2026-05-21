# User Management API

A simple CRUD User Management API built with ASP.NET Core 8, developed with the help of GitHub Copilot. Submitted for the Coursera peer-graded project "Building a Simple API with Copilot."

## Rubric coverage

| Rubric item | Where to find it |
| --- | --- |
| GitHub repository | This repo (see submission URL) |
| CRUD endpoints (GET, POST, PUT, DELETE) | `Controllers/UsersController.cs` |
| Used Copilot to debug | See **Copilot usage** below |
| Validation of user data | Data annotations on `Models/User.cs` + `ModelState.IsValid` checks |
| Middleware | `Middleware/` folder — logging, token authentication, error handling |

## Endpoints

Base path: `/api/users`. All requests (except `/health` and `/swagger`) require the header `X-Api-Token: dev-secret-token`.

| Method | Path | Description |
| --- | --- | --- |
| GET | `/api/users` | List all users |
| GET | `/api/users/{id}` | Get one user |
| POST | `/api/users` | Create a user |
| PUT | `/api/users/{id}` | Update a user |
| DELETE | `/api/users/{id}` | Delete a user |
| GET | `/health` | Liveness check (no auth) |

### Example `User` payload

```json
{
  "firstName": "Grace",
  "lastName": "Hopper",
  "email": "grace@example.com",
  "department": "Engineering"
}
```

Validation rules enforced server-side:
- `FirstName`, `LastName`, `Department`: required, 1–50/100 chars.
- `Email`: required, must be a valid email address.

Invalid payloads return a `400 Bad Request` with a `ValidationProblemDetails` body.

## Middleware pipeline

Registered in `Program.cs` in the order below. Order matters — each component completes its work and passes the request to the next:

1. **ErrorHandlingMiddleware** — wraps the pipeline so any unhandled exception is logged and returned as a clean `500`.
2. **TokenAuthenticationMiddleware** — rejects requests without the `X-Api-Token` header (except `/health` and `/swagger`).
3. **RequestLoggingMiddleware** — records HTTP method, path, status code, and elapsed milliseconds for every request.

## Running locally

Requires .NET 8 SDK.

```bash
dotnet restore
dotnet run
```

Then open `http://localhost:5080/swagger` for the interactive Swagger UI.

### Example curl

```bash
# Create
curl -X POST http://localhost:5080/api/users \
  -H "Content-Type: application/json" \
  -H "X-Api-Token: dev-secret-token" \
  -d '{"firstName":"Grace","lastName":"Hopper","email":"grace@example.com","department":"Engineering"}'

# List
curl -H "X-Api-Token: dev-secret-token" http://localhost:5080/api/users
```

## Copilot usage

Copilot was used throughout the project:

- **Writing endpoints** — generated the initial `UsersController` CRUD scaffolding from a brief comment describing each route.
- **Debugging** — when `PUT` was returning the wrong status code for missing IDs, Copilot Chat suggested the `Update` method should return a `bool` from the service so the controller could decide between `NoContent` and `NotFound`. That fixed the issue.
- **Validation** — Copilot suggested the `[EmailAddress]` and `[StringLength]` annotations and the `ValidationProblem(ModelState)` response helper.
- **Middleware** — generated the `Stopwatch`-based timing pattern in `RequestLoggingMiddleware` and the path-skip logic in `TokenAuthenticationMiddleware`.

## Project structure

```
.
├── Controllers/
│   └── UsersController.cs        # CRUD endpoints
├── Middleware/
│   ├── ErrorHandlingMiddleware.cs
│   ├── RequestLoggingMiddleware.cs
│   └── TokenAuthenticationMiddleware.cs
├── Models/
│   └── User.cs                   # Validation annotations
├── Services/
│   ├── IUserService.cs
│   └── InMemoryUserService.cs    # Thread-safe in-memory store
├── Program.cs                    # Pipeline wiring
├── appsettings.json
└── UserManagementApi.csproj
```
