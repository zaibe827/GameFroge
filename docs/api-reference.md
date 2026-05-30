# API Reference

Base URL: `http://localhost:5289/api`

Swagger UI: `http://localhost:5289/swagger`

## Authentication

Most read endpoints are public. Create, update, and delete operations require an **Admin** JWT token.

Include the token in requests:

```
Authorization: Bearer <your-jwt-token>
```

### POST /auth/register

Register a new user account.

**Request body:**
```json
{
  "username": "gamer1",
  "email": "gamer1@example.com",
  "password": "Password123!"
}
```

**Response (200):**
```json
{
  "token": "eyJhbG...",
  "username": "gamer1",
  "email": "gamer1@example.com",
  "role": "User",
  "expiresAt": "2026-05-31T12:00:00Z"
}
```

### POST /auth/login

Authenticate and receive a JWT.

**Request body:**
```json
{
  "username": "admin",
  "password": "Admin123!"
}
```

**Response (200):** Same shape as register.

**Response (401):** Invalid credentials.

### GET /auth/me

Get the current authenticated user's profile. Requires any valid JWT.

**Response (200):**
```json
{
  "username": "admin",
  "email": "admin@gamestore.local",
  "role": "Admin"
}
```

---

## Games

### GET /games

Paginated list with optional filtering and sorting.

**Query parameters:**

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `page` | int | 1 | Page number |
| `pageSize` | int | 10 | Items per page (max 50) |
| `search` | string | — | Filter by name (contains) |
| `genreId` | int | — | Filter by genre |
| `minPrice` | decimal | — | Minimum price |
| `maxPrice` | decimal | — | Maximum price |
| `sortBy` | string | `name` | Sort field: `name`, `price`, `releasedate` |
| `sortOrder` | string | `asc` | `asc` or `desc` |

**Example:** `GET /games?page=1&pageSize=12&search=knight&genreId=2&sortBy=price&sortOrder=desc`

**Response (200):**
```json
{
  "items": [
    {
      "id": 1,
      "name": "Hollow Knight",
      "genre": "Adventure",
      "price": 14.99,
      "releaseDate": "2017-02-24"
    }
  ],
  "page": 1,
  "pageSize": 12,
  "totalCount": 1,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

### GET /games/{id}

Get a single game by ID.

**Response (200):**
```json
{
  "id": 1,
  "name": "Hollow Knight",
  "genreId": 2,
  "genre": "Adventure",
  "price": 14.99,
  "releaseDate": "2017-02-24"
}
```

**Response (404):** Game not found.

### POST /games

Create a new game. **Requires Admin role.**

**Request body:**
```json
{
  "name": "Hollow Knight",
  "genreId": 2,
  "price": 14.99,
  "releaseDate": "2017-02-24"
}
```

**Validation:**
- `name` — required, max 50 characters
- `genreId` — required, must exist
- `price` — 0.01 to 9999
- `releaseDate` — required (ISO date)

**Response (201):** Created game details with `Location` header.

**Response (400):** Validation error or genre not found.

### PUT /games/{id}

Update an existing game. **Requires Admin role.**

**Request body:** Same as POST.

**Response (204):** Updated successfully.

**Response (404):** Game not found.

### DELETE /games/{id}

Delete a game. **Requires Admin role.**

**Response (204):** Deleted successfully.

**Response (404):** Game not found.

---

## Genres

### GET /genres

Get all genres. Results are cached for 10 minutes.

**Response (200):**
```json
[
  { "id": 1, "name": "Action" },
  { "id": 2, "name": "Adventure" }
]
```

### GET /genres/{id}

Get a single genre.

**Response (200):** `{ "id": 1, "name": "Action" }`

**Response (404):** Genre not found.

### POST /genres

Create a new genre. **Requires Admin role.**

**Request body:**
```json
{ "name": "Horror" }
```

**Response (201):** Created genre.

**Response (400):** Duplicate genre name.

---

## Error Responses

| Status | Meaning |
|--------|---------|
| 400 | Validation error or business rule violation |
| 401 | Missing or invalid JWT |
| 403 | Valid JWT but insufficient role |
| 404 | Resource not found |

Error body format:
```json
{ "message": "Genre with id 99 was not found." }
```

## Roles

| Role | Permissions |
|------|-------------|
| `User` | Browse games and genres, view profile |
| `Admin` | All User permissions + create/update/delete games and genres |

Default admin is seeded on first run. New registrations receive the `User` role.
