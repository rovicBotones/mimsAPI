# mimsAPI

RESTful API for product and packaging management built with ASP.NET Core, Entity Framework Core, and JWT authentication.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or SQL Server LocalDB (included with Visual Studio)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code with C# extension

## Database Setup

The API connects to a SQL Server database named `MIMS_DB2`.

**Using LocalDB (default):**

LocalDB is installed automatically with Visual Studio. No extra setup is needed — the connection string in `appsettings.json` already points to it:

```
Server=(localdb)\MSSQLLocalDB;Database=MIMS_DB2;Trusted_Connection=True;TrustServerCertificate=True;
```

**Using a custom SQL Server instance:**

Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "MIMS_DB2": "Server=YOUR_SERVER;Database=MIMS_DB2;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
}
```

The `Users` table is created automatically on first startup. All other tables (`Product`, `Packaging`, `PackagingType`, `Item`, `PackagingItem`) must already exist in the database.

## Configuration

Open `appsettings.json` and update the JWT key before running in production:

```json
"Jwt": {
  "Key": "your-secret-key-minimum-32-characters-long",
  "Issuer": "mimsAPI",
  "Audience": "mimsAPI"
}
```


## Running the API

**Using Visual Studio:**

1. Open `mimsAPI.slnx`
2. Press `F5` or select **Debug > Start Debugging**
3. The browser will open automatically

**Using the .NET CLI:**

```bash
dotnet restore
dotnet run
```

The API starts on `http://localhost:5192` by default (see `Properties/launchSettings.json`).

## API Documentation (Swagger)

Once running, open the Swagger UI in your browser:

```
http://localhost:5192/swagger
```

Two API versions are documented:
- **v1** — products without packaging detail
- **v2** — products with full nested packaging hierarchy

## Authentication

All product endpoints require a JWT bearer token.

**Step 1 — Register a user:**

```
POST /api/v1/auth/register
Content-Type: application/json

{
  "username": "yourname",
  "password": "yourpassword"
}
```

**Step 2 — Log in to get a token:**

```
POST /api/v1/auth/login
Content-Type: application/json

{
  "username": "yourname",
  "password": "yourpassword"
}
```

Response:
```json
{
  "token": "eyJhbGci...",
  "username": "yourname",
  "expiresAt": "2026-06-13T04:00:00Z"
}
```

**Step 3 — Use the token:**

Include the token in the `Authorization` header for all product requests:

```
Authorization: Bearer eyJhbGci...
```

**Using Swagger UI:**

1. Call `POST /api/v1/auth/login` in Swagger and copy the `token` value
2. Click the **Authorize** button at the top of the page
3. Paste the token (without the `Bearer ` prefix) and click Authorize
4. All subsequent requests will include the token automatically

## API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/v1/auth/register` | No | Register a new user |
| POST | `/api/v1/auth/login` | No | Login and receive a JWT token |
| GET | `/api/v1/products` | Yes | List all products (no packaging info) |
| POST | `/api/v1/products` | Yes | Create a new product |
| GET | `/api/v2/products` | Yes | List all products with nested packaging hierarchy |

## Logging

Logs are written to:
- **Console** — visible while the app is running
- **File** — `logs/mims-YYYYMMDD.log` in the project root (rolling every request)

Log entries cover: authentication events, API requests/responses, database interactions, and unhandled exceptions.

## Project Structure

```
mimsAPI/
├── Controllers/
│   ├── V1/
│   │   ├── AuthController.cs       # Register and login
│   │   └── ProductsController.cs   # v1 products (no packaging)
│   └── V2/
│       └── ProductsController.cs   # v2 products (with packaging hierarchy)
├── DTOs/
│   ├── AuthDtos.cs
│   ├── V1/ProductDtos.cs
│   └── V2/ProductDtos.cs
├── Middleware/
│   └── ErrorHandlingMiddleware.cs  # Global exception handler
├── Models/                         # EF Core entities
├── appsettings.json                # Configuration
└── Program.cs                      # App startup and DI setup
```

## Dependencies

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.9 | SQL Server database access |
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.9 | JWT authentication |
| Asp.Versioning.Mvc | 10.0.0 | API versioning |
| Swashbuckle.AspNetCore | 6.9.0 | Swagger UI documentation |
| Serilog.AspNetCore | 10.0.0 | Structured logging |
| BCrypt.Net-Next | 4.2.0 | Password hashing |
