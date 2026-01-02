# Realspace API v2

REST API for the Realspace social media app, built with ASP.NET Core 8.0 and MySQL.

## Overview

Realspace is an alternative social media platform where online engagement is driven by meaningful community building and offline experiences. This API serves as the backend for the Realspace iOS application, providing endpoints for user authentication, posts, topics, comments, events, and personal lists.

This is a rewrite of the original Swift/Vapor backend, migrated to C#/.NET because I didn't like Vapor very much.

## Technology Stack

| Component         | Technology                                        |
| ----------------- | ------------------------------------------------- |
| Framework         | ASP.NET Core 8.0                                  |
| Language          | C# 12                                             |
| Database          | MySQL 8.0                                         |
| ORM               | Entity Framework Core 8.0 (Pomelo MySQL Provider) |
| Authentication    | JWT (JSON Web Tokens)                             |
| Password Hashing  | BCrypt                                            |
| API Documentation | Swagger / OpenAPI 3.0                             |
| Containerization  | Docker & Docker Compose                           |

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (for local development)
- [Docker](https://www.docker.com/get-started) & Docker Compose (for containerized deployment)
- MySQL 8.0 (if running without Docker)

## Quick Start

### Using Docker (Recommended)

The fastest way to get the API running:

```bash
# Clone the repository
git clone <repository-url>
cd Realspace-API-v2

# Start the API and MySQL database
docker compose up -d

# View logs
docker compose logs -f api
```

The API will be available at:

- **API Base URL:** `http://localhost:8080/api`
- **Swagger UI:** `http://localhost:8080/swagger`

### Local Development

1. **Start MySQL** (or use the Docker database):

   ```bash
   docker compose up -d db
   ```

2. **Update connection string** in `appsettings.Development.json` if needed:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Port=3307;Database=realspace_db;User=realspace_user;Password=realspace_password;"
     }
   }
   ```

3. **Run the API:**

   ```bash
   cd Realspace-API-v2
   dotnet run
   ```

4. The API will be available at `http://localhost:8080` (matching the iOS frontend's expected URL)

## Project Structure

```
Realspace-API-v2/
├── Realspace-API-v2/
│   ├── Controllers/          # API endpoint controllers
│   │   ├── AuthController.cs
│   │   ├── UsersController.cs
│   │   ├── PostsController.cs
│   │   ├── TopicsController.cs
│   │   ├── TopicPostsController.cs
│   │   ├── CommentsController.cs
│   │   ├── EntitiesController.cs
│   │   ├── EventsController.cs
│   │   └── ListController.cs
│   ├── Models/               # Entity models (database tables)
│   │   ├── User.cs
│   │   ├── Post.cs
│   │   ├── Topic.cs
│   │   ├── TopicPost.cs
│   │   ├── Comment.cs
│   │   ├── Entity.cs
│   │   ├── Event.cs
│   │   ├── ListItem.cs
│   │   ├── PostUserLike.cs
│   │   └── TopicPostUserLike.cs
│   ├── DTOs/                 # Data Transfer Objects
│   │   ├── UserDTOs.cs
│   │   ├── PostDTOs.cs
│   │   ├── TopicDTOs.cs
│   │   ├── TopicPostDTOs.cs
│   │   ├── CommentDTOs.cs
│   │   ├── EntityDTOs.cs
│   │   ├── EventDTOs.cs
│   │   └── ListItemDTOs.cs
│   ├── Data/                 # Database context
│   │   └── ApplicationDbContext.cs
│   ├── Services/             # Business logic services
│   │   └── JwtService.cs
│   ├── Migrations/           # EF Core database migrations
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Program.cs            # Application entry point
│   ├── appsettings.json      # Production configuration
│   ├── appsettings.Development.json
│   └── Dockerfile
├── docker-compose.yml        # Docker orchestration
├── test_api.sh              # API test script
├── test_results.md          # Test documentation
└── README.md
```

## Configuration

### Environment Variables

| Variable                               | Description                       | Default                       |
| -------------------------------------- | --------------------------------- | ----------------------------- |
| `ConnectionStrings__DefaultConnection` | MySQL connection string           | See appsettings.json          |
| `Jwt__Secret`                          | JWT signing secret (min 32 chars) | Must be changed in production |
| `Jwt__Issuer`                          | JWT token issuer                  | RealspaceAPI                  |
| `Jwt__Audience`                        | JWT token audience                | RealspaceApp                  |
| `Jwt__ExpirationDays`                  | Token validity period             | 30                            |
| `ASPNETCORE_ENVIRONMENT`               | Runtime environment               | Development                   |

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=realspace_db;User=realspace_user;Password=realspace_password;"
  },
  "Jwt": {
    "Secret": "your-super-secret-key-change-this-in-production-minimum-32-characters",
    "Issuer": "RealspaceAPI",
    "Audience": "RealspaceApp",
    "ExpirationDays": 30
  }
}
```

> **Security Note:** Always change the JWT secret in production and never commit secrets to version control.

## Database Schema

### Entity Relationship Diagram

```
┌─────────────┐       ┌─────────────┐       ┌─────────────┐
│    Users    │───────│    Posts    │───────│  Comments   │
└─────────────┘       └─────────────┘       └─────────────┘
      │                     │
      │               ┌─────┴─────┐
      │               │           │
      │         ┌─────────────┐   │
      │         │PostUserLikes│   │
      │         └─────────────┘   │
      │                           │
      ├───────────────────────────┤
      │                           │
┌─────────────┐       ┌─────────────┐       ┌─────────────┐
│  ListItems  │       │   Topics    │───────│ TopicPosts  │
└─────────────┘       └─────────────┘       └─────────────┘
                                                  │
                                            ┌─────────────┐
                                            │TopicPostUser│
                                            │   Likes     │
                                            └─────────────┘

┌─────────────┐       ┌─────────────┐
│  Entities   │───────│   Events    │
└─────────────┘       └─────────────┘
```

### Tables

| Table                   | Description                            |
| ----------------------- | -------------------------------------- |
| `users`                 | User accounts and profiles             |
| `posts`                 | User posts (watched/read/went to)      |
| `topics`                | Discussion topics/categories           |
| `topic_posts`           | Posts within topics                    |
| `comments`              | Comments on posts and topic posts      |
| `entities`              | Venues and locations                   |
| `events`                | Events at entities                     |
| `list_items`            | User's personal to-do list             |
| `post_user_likes`       | Many-to-many: users liking posts       |
| `topic_post_user_likes` | Many-to-many: users liking topic posts |

### Running Migrations

Migrations are automatically applied on startup. To manage manually:

```bash
# Add a new migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Revert last migration
dotnet ef migrations remove
```

## API Documentation

### Authentication

All protected endpoints require a JWT token in the Authorization header:

```
Authorization: Bearer <token>
```

### Endpoints

#### Authentication (`/api/auth`)

| Method | Endpoint    | Auth | Description         |
| ------ | ----------- | ---- | ------------------- |
| POST   | `/register` | No   | Register new user   |
| POST   | `/login`    | No   | Login and get token |
| GET    | `/me`       | Yes  | Get current user    |

**Register Request:**

```json
{
  "username": "johndoe",
  "displayName": "John Doe",
  "email": "john@example.com",
  "password": "securepassword",
  "bio": "Optional bio text"
}
```

**Login Request:**

```json
{
  "email": "john@example.com",
  "password": "securepassword"
}
```

**Auth Response:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": "uuid",
    "username": "johndoe",
    "displayName": "John Doe",
    "bio": "...",
    "profileImageUrl": null,
    "createdAt": "2025-01-01T00:00:00Z"
  }
}
```

#### Users (`/api/users`)

| Method | Endpoint          | Auth | Description        |
| ------ | ----------------- | ---- | ------------------ |
| GET    | `/{userId}`       | No   | Get user profile   |
| PUT    | `/{userId}`       | Yes  | Update own profile |
| GET    | `/{userId}/posts` | Yes  | Get user's posts   |

#### Posts (`/api/posts`)

| Method | Endpoint         | Auth | Description     |
| ------ | ---------------- | ---- | --------------- |
| GET    | `/`              | No   | List all posts  |
| GET    | `/{postId}`      | No   | Get single post |
| POST   | `/`              | Yes  | Create post     |
| PUT    | `/{postId}`      | Yes  | Update own post |
| DELETE | `/{postId}`      | Yes  | Delete own post |
| POST   | `/{postId}/like` | Yes  | Like a post     |
| DELETE | `/{postId}/like` | Yes  | Unlike a post   |

**Create Post Request:**

```json
{
  "action": "watched",
  "subject": "The Matrix",
  "content": "Amazing movie!",
  "imageUrl": "https://..."
}
```

#### Topics (`/api/topics`)

| Method | Endpoint           | Auth | Description          |
| ------ | ------------------ | ---- | -------------------- |
| GET    | `/`                | No   | List all topics      |
| GET    | `/{topicId}`       | No   | Get single topic     |
| POST   | `/`                | Yes  | Create topic         |
| GET    | `/{topicId}/posts` | No   | Get topic's posts    |
| POST   | `/{topicId}/posts` | Yes  | Create post in topic |

#### Topic Posts (`/api/topicposts`)

| Method | Endpoint              | Auth | Description           |
| ------ | --------------------- | ---- | --------------------- |
| GET    | `/{topicPostId}`      | No   | Get topic post        |
| PUT    | `/{topicPostId}`      | Yes  | Update own topic post |
| DELETE | `/{topicPostId}`      | Yes  | Delete own topic post |
| POST   | `/{topicPostId}/like` | Yes  | Like topic post       |
| DELETE | `/{topicPostId}/like` | Yes  | Unlike topic post     |

#### Comments

| Method | Endpoint                        | Auth | Description             |
| ------ | ------------------------------- | ---- | ----------------------- |
| GET    | `/api/posts/{postId}/comments`  | No   | Get post comments       |
| POST   | `/api/posts/{postId}/comments`  | Yes  | Comment on post         |
| GET    | `/api/topicposts/{id}/comments` | No   | Get topic post comments |
| POST   | `/api/topicposts/{id}/comments` | Yes  | Comment on topic post   |
| DELETE | `/api/comments/{commentId}`     | Yes  | Delete own comment      |

#### Entities (`/api/entities`)

| Method | Endpoint      | Auth | Description       |
| ------ | ------------- | ---- | ----------------- |
| GET    | `/`           | No   | List all entities |
| GET    | `/{entityId}` | No   | Get single entity |
| POST   | `/`           | Yes  | Create entity     |
| PUT    | `/{entityId}` | Yes  | Update entity     |

#### Events (`/api/events`)

| Method | Endpoint     | Auth | Description      |
| ------ | ------------ | ---- | ---------------- |
| GET    | `/`          | No   | List all events  |
| GET    | `/{eventId}` | No   | Get single event |
| POST   | `/`          | Yes  | Create event     |
| PUT    | `/{eventId}` | Yes  | Update event     |

#### List Items (`/api/list`)

| Method | Endpoint        | Auth | Description      |
| ------ | --------------- | ---- | ---------------- |
| GET    | `/`             | Yes  | Get user's list  |
| POST   | `/`             | Yes  | Add to list      |
| DELETE | `/{listItemId}` | Yes  | Remove from list |

**Create List Item Request:**

```json
{
  "action": "watch",
  "subject": "Inception",
  "isPublic": true
}
```

**List Item Response:**

```json
{
  "id": "uuid",
  "action": "watch",
  "subject": "Inception",
  "isPublic": true,
  "createdAt": "2025-01-01T00:00:00Z"
}
```

### Response Codes

| Code | Description                          |
| ---- | ------------------------------------ |
| 200  | Success                              |
| 201  | Created                              |
| 204  | No Content (successful delete)       |
| 400  | Bad Request (validation error)       |
| 401  | Unauthorized (missing/invalid token) |
| 403  | Forbidden (not owner of resource)    |
| 404  | Not Found                            |
| 500  | Internal Server Error                |

### Error Response Format

All error responses follow this format to match the iOS frontend expectations:

```json
{
  "error": true,
  "reason": "Description of what went wrong"
}
```

## Docker

### Services

| Service | Port | Description        |
| ------- | ---- | ------------------ |
| `api`   | 8080 | ASP.NET Core API   |
| `db`    | 3307 | MySQL 8.0 database |

### Commands

```bash
# Start all services
docker compose up -d

# Start with rebuild
docker compose up -d --build

# View logs
docker compose logs -f

# Stop all services
docker compose down

# Stop and remove volumes (reset database)
docker compose down -v

# Access MySQL CLI
docker exec -it realspace-db mysql -u realspace_user -p
```

### docker-compose.yml

```yaml
version: "3.8"

services:
  api:
    build:
      context: .
      dockerfile: Realspace-API-v2/Dockerfile
    container_name: realspace-api
    ports:
      - "8080:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=db;...
    depends_on:
      db:
        condition: service_healthy

  db:
    image: mysql:8.0
    container_name: realspace-db
    ports:
      - "3307:3306"
    environment:
      - MYSQL_ROOT_PASSWORD=root_password
      - MYSQL_DATABASE=realspace_db
      - MYSQL_USER=realspace_user
      - MYSQL_PASSWORD=realspace_password
    volumes:
      - mysql_data:/var/lib/mysql
    healthcheck:
      test: ["CMD", "mysqladmin", "ping", "-h", "localhost"]
      interval: 10s
      timeout: 5s
      retries: 5
```

## Testing

### Run API Tests

```bash
# Ensure API is running
docker compose up -d

# Run test script
./test_api.sh
```

### Test Results

See [test_results.md](test_results.md) for detailed test documentation.

### Manual Testing with cURL

```bash
# Register
curl -X POST http://localhost:8080/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"test","displayName":"Test","email":"test@test.com","password":"password123"}'

# Login
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@test.com","password":"password123"}'

# Get posts (with token)
curl http://localhost:8080/api/posts \
  -H "Authorization: Bearer <your-token>"
```

## Development

### Adding a New Endpoint

1. **Create/Update Model** in `Models/`
2. **Create/Update DTOs** in `DTOs/`
3. **Update DbContext** in `Data/ApplicationDbContext.cs`
4. **Create Migration**: `dotnet ef migrations add <Name>`
5. **Create Controller** in `Controllers/`
6. **Test** the endpoint

### Code Style

- Use async/await for all database operations
- Return ActionResult<T> from controller methods
- Use DTOs for request/response, never expose models directly
- Validate authorization in protected endpoints
- Use meaningful HTTP status codes

### Debugging

```bash
# Run with detailed logging
ASPNETCORE_ENVIRONMENT=Development dotnet run

# Check Docker logs
docker compose logs -f api
```

## Migration from Swift/Vapor

This API is a complete rewrite of the original Swift/Vapor backend. Key differences:

| Aspect               | Swift/Vapor | C#/.NET               |
| -------------------- | ----------- | --------------------- |
| Language             | Swift 5.10  | C# 12                 |
| Framework            | Vapor 4     | ASP.NET Core 8        |
| ORM                  | Fluent      | Entity Framework Core |
| Database             | MySQL       | MySQL (same)          |
| Auth                 | Custom JWT  | ASP.NET JWT Bearer    |
| Dependency Injection | Vapor DI    | Built-in .NET DI      |

### API Compatibility

The API endpoints and response formats are designed to be compatible with the existing iOS app:

- Same endpoint paths (`/api/...`)
- Same JSON response structures
- Same authentication flow (JWT Bearer tokens)

## Production Deployment

### Security Checklist

- [ ] Change JWT secret to a strong, unique value
- [ ] Use HTTPS in production
- [ ] Set `ASPNETCORE_ENVIRONMENT=Production`
- [ ] Use environment variables for secrets
- [ ] Enable rate limiting
- [ ] Configure CORS for your domains only
- [ ] Use a reverse proxy (nginx, Caddy)
- [ ] Set up database backups

### Environment Variables for Production

```bash
export ConnectionStrings__DefaultConnection="Server=prod-db;..."
export Jwt__Secret="your-production-secret-minimum-32-characters"
export ASPNETCORE_ENVIRONMENT="Production"
```

## Troubleshooting

### Common Issues

**Port already in use:**

```bash
# Check what's using port 3306
lsof -i :3306

# Use different port in docker-compose.yml
ports:
  - "3307:3306"
```

**Database connection failed:**

```bash
# Ensure MySQL is healthy
docker compose ps

# Check MySQL logs
docker compose logs db
```

**Migrations not applying:**

```bash
# Apply manually
dotnet ef database update

# Or reset and recreate
docker compose down -v
docker compose up -d
```
