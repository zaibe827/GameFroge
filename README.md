# Game Store

A full-stack game catalog application built with **ASP.NET Core 10** (Clean Architecture) and **Angular 21**. Browse games with search, filtering, and pagination; admins can manage the catalog with JWT-protected endpoints.

## Features

### Backend (.NET)
- **Clean Architecture** — Domain, Application, Infrastructure, and API layers
- **Repository Pattern** — abstracted data access with EF Core
- **JWT Authentication** — register, login, role-based authorization (Admin/User)
- **Pagination & Filtering** — search by name, filter by genre/price, sort results
- **In-memory Caching** — genre list cached for 10 minutes
- **Swagger/OpenAPI** — interactive API docs at `/swagger`
- **SQLite** — lightweight database with auto-migration and seed data

### Frontend (Angular)
- **Modern UI** — dark theme, responsive grid layout, standalone components
- **Game catalog** — browse, search, filter, paginate
- **Admin CRUD** — create, edit, delete games (Admin role only)
- **Auth flow** — login, register, JWT stored in localStorage
- **Route guards** — protect admin routes

## Prerequisites

| Tool | Version |
|------|---------|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0+ |
| [Node.js](https://nodejs.org/) | 20.19+ or 22.12+ |
| npm | 10+ |

## Quick Start

### 1. Clone and open

```bash
git clone <repository-url>
cd Game_Store_Project_.NET
```

### 2. Run the API

```bash
cd GameStore.API
dotnet run
```

API runs at:
- HTTP: `http://localhost:5289`
- Swagger: `http://localhost:5289/swagger`

### 3. Run the Angular frontend

```bash
cd gamestore-ui
npm install
npm start
```

Frontend runs at `http://localhost:4200`

### Default admin account

| Field | Value |
|-------|-------|
| Username | `admin` |
| Password | `Admin123!` |

## Project Structure

```
Game_Store_Project_.NET/
├── GameStore.Domain/          # Entities (Game, Genre, User)
├── GameStore.Application/     # DTOs, interfaces, services
├── GameStore.Infrastructure/  # EF Core, repositories, JWT, caching
├── GameStore.API/             # Minimal API endpoints, Swagger, CORS
├── gamestore-ui/              # Angular 21 frontend
└── docs/                      # Documentation
```

## API Overview

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/games` | Public | Paginated game list with filters |
| GET | `/api/games/{id}` | Public | Game details |
| POST | `/api/games` | Admin | Create game |
| PUT | `/api/games/{id}` | Admin | Update game |
| DELETE | `/api/games/{id}` | Admin | Delete game |
| GET | `/api/genres` | Public | All genres (cached) |
| POST | `/api/genres` | Admin | Create genre |
| POST | `/api/auth/register` | Public | Register user |
| POST | `/api/auth/login` | Public | Login, get JWT |
| GET | `/api/auth/me` | User | Current user profile |

See [docs/api-reference.md](docs/api-reference.md) for full details.

## Documentation

- [Getting Started](docs/getting-started.md) — setup, configuration, development workflow
- [Architecture](docs/architecture.md) — Clean Architecture layers and design decisions
- [API Reference](docs/api-reference.md) — endpoints, query parameters, auth

## Configuration

JWT settings in `GameStore.API/appsettings.json`:

```json
{
  "Jwt": {
    "Key": "your-secret-key-min-32-chars",
    "Issuer": "GameStore.API",
    "Audience": "GameStore.Client",
    "ExpireHours": "24"
  }
}
```

Change the JWT key in production. The Angular app API URL is set in `gamestore-ui/src/environments/environment.ts`.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Backend | ASP.NET Core 10, Minimal APIs, EF Core 10 |
| Database | SQLite |
| Auth | JWT Bearer, BCrypt password hashing |
| Frontend | Angular 21, Standalone Components, Signals |
| API Docs | Swashbuckle (Swagger) |

## License

MIT
