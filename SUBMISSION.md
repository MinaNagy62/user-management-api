# Submission steps

## 1. Verify the build (optional but recommended)

```bash
dotnet restore
dotnet build
dotnet run
# open http://localhost:5080/swagger to smoke-test
```

## 2. Push to a new public GitHub repo

```bash
git init
git add .
git commit -m "Initial commit"

# Create a public repo on github.com first, then:
git branch -M main
git remote add origin https://github.com/<your-username>/user-management-api.git
git push -u origin main
```

## 3. Submit the repo URL on Coursera

Paste the URL (e.g. `https://github.com/<your-username>/user-management-api`) into the peer-review submission form.

## Rubric self-check (25 pts)

- [x] **(5)** Public GitHub repository created
- [x] **(5)** CRUD endpoints: `GET /api/users`, `GET /api/users/{id}`, `POST /api/users`, `PUT /api/users/{id}`, `DELETE /api/users/{id}` — see `Controllers/UsersController.cs`
- [x] **(5)** Copilot used to debug — see "Copilot usage" section in `README.md`
- [x] **(5)** Validation — data annotations on `Models/User.cs`, `ModelState.IsValid` enforced in the controller
- [x] **(5)** Middleware implemented — logging, token authentication, and error handling in `Middleware/`, wired up in `Program.cs`
