# AuthRole-Service

A high-performance, secure Authentication and Role-Based Access Control (RBAC) system built with **.NET 8** following **Clean Architecture** principles.

## 🚀 Key Features

- **Clean Architecture**: Strict separation of concerns across Domain, Application, Infrastructure, and API layers.
- **Advanced Security**:
  - **JWT Authentication**: Secure access tokens with standard and custom claims.
  - **Refresh Token Rotation**: Implementation of "Rotate on Use" to mitigate token theft.
  - **BCrypt Hashing**: Enhanced password hashing using `BCrypt.Net-Next`.
  - **Policy-Based Authorization**: Granular control using Permissions and Roles.
- **Performance & Caching**:
  - **Redis Cache-Aside**: Drastic reduction in DB JOINs by caching user permissions in Redis.
  - **Generic Cache Service**: Reusable caching logic across the application.
- **Observability & Reliability**:
  - **Automated Audit Logging**: EF Core Interceptors to track every `Added`, `Modified`, or `Deleted` entity with Old/New value serialization.
  - **Global Exception Handling**: Standardized **RFC 7807 ProblemDetails** responses for all unhandled errors.
  - **Client Context Extraction**: Automatic extraction of IP and User-Agent for every request.

## 🛠 Tech Stack

- **Runtime**: .NET 8
- **Database**: PostgreSQL
- **ORM**: Entity Framework Core (Fluent API Mapping)
- **Caching**: Redis (StackExchange.Redis)
- **Auth**: Microsoft.AspNetCore.Authentication.JwtBearer
- **Documentation**: OpenAPI / Swagger

## 📂 Project Structure

```text
src/
├── AuthRole.Domain/          # Entities, Enums, Constants (No dependencies)
├── AuthRole.Application/     # Interfaces, DTOs, Business Logic, Services
├── AuthRole.Infrastructure/  # DB Context, Migrations, Identity, Redis, Security Impls
└── AuthRole.Api/             # Controllers, Middlewares, Dependency Injection, Program.cs
```

## ⚙️ Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/)
- [Redis](https://redis.io/) (or Docker)

### Configuration

Update `src/AuthRole.Api/appsettings.json` with your connection strings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=AuthRoleDb;Username=postgres;Password=your_password",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "Key": "Your-Long-Super-Secret-Key-Here",
    "Issuer": "AuthRoleApi",
    "Audience": "AuthRoleApi",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

### Installation & Run

1. **Clone the repository**:
   ```bash
   git clone https://github.com/your-repo/AuthRole-service.git
   cd AuthRole-service
   ```

2. **Restore Packages**:
   ```bash
   dotnet restore
   ```

3. **Update Database**:
   ```bash
   dotnet ef database update --project src/AuthRole.Infrastructure --startup-project src/AuthRole.Api
   ```

4. **Run the API**:
   ```bash
   dotnet run --project src/AuthRole.Api
   ```

## 🔒 Security Best Practices

- **Fluent API**: No data annotations on entities; all database logic is encapsulated in `OnModelCreating`.
- **Soft Delete**: Global query filter applied to the `User` entity to prevent accidental data loss.
- **Audit Schema**: Audit logs are stored in a dedicated `auth_audit` schema, separate from the `auth_user` business logic.
- **Dependency Rule**: Infrastructure depends on Application interfaces, ensuring the core logic remains testable and decoupled from external frameworks.

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
