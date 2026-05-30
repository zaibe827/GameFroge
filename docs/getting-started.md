# Getting Started

This guide walks you through setting up and running the Game Store application locally.

## Prerequisites

Install the following before you begin:

1. **.NET 10 SDK** — verify with `dotnet --version`
2. **Node.js 20.19+** (or 22.12+) — verify with `node --version`
3. **npm 10+** — verify with `npm --version`

Optional but recommended:
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with C# and Angular extensions
- [EF Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`

## Backend Setup

### Run the API

From the repository root:

```bash
cd GameStore.API
dotnet run
```

On first run, the app will:
1. Apply EF Core migrations automatically
2. Seed default genres (Action, Adventure, RPG, Strategy, Sports)
3. Create a default admin user (`admin` / `Admin123!`)

### Verify the API

Open Swagger UI: [http://localhost:5289/swagger](http://localhost:5289/swagger)

Or test with the included HTTP file: `GameStore.API/games.http`

### Configuration

| Setting | File | Description |
|---------|------|-------------|
| Connection string | `appsettings.json` | SQLite database path (default: `GameStore.db`) |
| JWT secret | `appsettings.json` → `Jwt:Key` | Signing key for tokens (change in production!) |
| CORS origin | `Program.cs` | Allowed frontend origin (`http://localhost:4200`) |
| Launch URLs | `Properties/launchSettings.json` | HTTP/HTTPS ports |

## Frontend Setup

### Install and run

```bash
cd gamestore-ui
npm install
npm start
```

The app opens at [http://localhost:4200](http://localhost:4200).

### Environment configuration

Development API URL is in `src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5289/api'
};
```

For production builds, update `environment.prod.ts` to point to your deployed API.

## Development Workflow

### Typical session

1. Start the API: `dotnet run --project GameStore.API`
2. Start the frontend: `npm start` (in `gamestore-ui/`)
3. Browse games at `http://localhost:4200/games`
4. Login as admin to manage games

### Adding a migration

When you change entities in `GameStore.Domain`:

```bash
dotnet ef migrations add <MigrationName> \
  --project GameStore.Infrastructure \
  --startup-project GameStore.API \
  --output-dir Data/Migrations
```

### Building for production

**Backend:**
```bash
dotnet publish GameStore.API -c Release -o ./publish
```

**Frontend:**
```bash
cd gamestore-ui
npm run build
```

Output is in `gamestore-ui/dist/gamestore-ui/`.

## Troubleshooting

| Issue | Solution |
|-------|----------|
| CORS errors in browser | Ensure API is running and CORS policy includes `http://localhost:4200` |
| 401 on create/update/delete | Login as admin; only Admin role can modify games |
| Database errors on startup | Delete `GameStore.db` in `GameStore.API/` and restart (required when upgrading from the old single-project schema) |
| Angular build engine warnings | Upgrade Node.js to 20.19+ or 22.12+ |
| Port already in use | Change ports in `launchSettings.json` or `angular.json` |

## Default Seed Data

**Genres:** Action, Adventure, RPG, Strategy, Sports

**Admin user:**
- Username: `admin`
- Password: `Admin123!`
- Role: `Admin`

Registered users get the `User` role and can browse games but cannot create, edit, or delete them.
