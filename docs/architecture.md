# Architecture

The Game Store backend follows **Clean Architecture** principles with clear separation of concerns across four projects.

## Layer Diagram

```
┌─────────────────────────────────────────────────────────┐
│                    GameStore.API                        │
│  (Presentation — Minimal API endpoints, Swagger, CORS)  │
└────────────────────────┬────────────────────────────────┘
                         │ depends on
┌────────────────────────▼────────────────────────────────┐
│               GameStore.Infrastructure                   │
│  (EF Core, Repositories, JWT, BCrypt, Memory Cache)     │
└────────────────────────┬────────────────────────────────┘
                         │ depends on
┌────────────────────────▼────────────────────────────────┐
│               GameStore.Application                      │
│  (Services, DTOs, Interfaces, Business Logic)           │
└────────────────────────┬────────────────────────────────┘
                         │ depends on
┌────────────────────────▼────────────────────────────────┐
│                  GameStore.Domain                        │
│  (Entities — Game, Genre, User)                         │
└─────────────────────────────────────────────────────────┘
```

**Dependency rule:** Inner layers never reference outer layers. Domain has zero dependencies. Application depends only on Domain. Infrastructure and API depend inward.

## Project Responsibilities

### GameStore.Domain

Pure domain entities with no framework dependencies.

| Entity | Description |
|--------|-------------|
| `Game` | Catalog item with name, genre, price, release date |
| `Genre` | Category for games (Action, RPG, etc.) |
| `User` | Account for authentication (username, email, password hash, role) |

### GameStore.Application

Business logic and contracts.

- **DTOs** — request/response records with validation attributes
- **Interfaces** — `IGameRepository`, `IGameService`, `IAuthService`, etc.
- **Services** — orchestrate repositories, enforce rules, map entities to DTOs
- **Common** — `PagedResult<T>`, `GameQueryParameters`

Key services:
- `GameService` — CRUD with genre validation
- `GenreService` — read genres with memory cache invalidation on create
- `AuthService` — register/login with password hashing via `IPasswordHasher`

### GameStore.Infrastructure

External concerns and persistence.

- **GameStoreContext** — EF Core DbContext with fluent configuration
- **Repositories** — `GameRepository`, `GenreRepository`, `UserRepository`
- **TokenService** — JWT generation
- **BcryptPasswordHasher** — password hashing implementation
- **DependencyInjection** — registers services, runs migrations and seeding

### GameStore.API

HTTP entry point.

- Minimal API endpoint groups (`/api/games`, `/api/genres`, `/api/auth`)
- JWT Bearer authentication middleware
- Role-based authorization (`AdminOnly` policy)
- Swagger/OpenAPI documentation
- CORS for Angular frontend

## Design Patterns

### Repository Pattern

Data access is abstracted behind interfaces in Application, implemented in Infrastructure:

```
IGameRepository → GameRepository → GameStoreContext
```

Endpoints and services never touch `DbContext` directly.

### Dependency Injection

Each layer registers its services via extension methods:

```csharp
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
```

### DTO Mapping

Entities are mapped to DTOs in the service layer. List queries use EF projections in the repository for efficiency.

## Authentication Flow

```
1. User POST /api/auth/login { username, password }
2. AuthService validates credentials via UserRepository + IPasswordHasher
3. TokenService generates JWT with claims (id, username, email, role)
4. Client stores token and sends Authorization: Bearer <token>
5. Admin-only endpoints check RequireAuthorization("AdminOnly")
```

## Caching Strategy

Genre list is cached in memory for 10 minutes using `IMemoryCache`. Cache is invalidated when a new genre is created.

Game queries are not cached because they support dynamic filtering and pagination.

## Database

SQLite with EF Core Code-First migrations. Schema is defined in `GameStoreContext.OnModelCreating`:

- Unique indexes on `Genre.Name`, `User.Username`, `User.Email`
- Restrict delete on Game → Genre FK (prevents orphaned references)
- Decimal precision on `Game.Price`

## Frontend Architecture (Angular)

```
gamestore-ui/src/app/
├── core/           # Services, interceptors, guards
├── features/       # Route-level components (games, auth)
├── shared/         # Reusable components (navbar)
├── models/         # TypeScript interfaces
└── environments/   # API URL configuration
```

- **Standalone components** — no NgModules
- **Signals** — reactive auth state
- **Lazy-loaded routes** — code splitting per feature
- **HTTP interceptor** — attaches JWT to outgoing requests
- **Route guards** — `adminGuard` protects CRUD routes

## Future Enhancements

Possible extensions without breaking the architecture:

- Redis distributed cache (replace `IMemoryCache`)
- SQL Server / PostgreSQL (change connection string + provider)
- Refresh tokens (extend AuthService + User entity)
- CQRS with MediatR (add handlers in Application)
- Unit tests (mock interfaces in Application layer)
