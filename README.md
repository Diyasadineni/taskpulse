# TaskFlow API

> A production-ready Task Management REST API built with **ASP.NET Core 8**, **Entity Framework Core**, **SQL Server**, **JWT Authentication**, and **Swagger**. Designed to simulate backend integration patterns used in Salesforce consulting workflows.

---

## 🧱 Architecture

```
TaskFlow/
├── src/
│   ├── TaskFlow.Core/                # Domain layer — entities, interfaces, DTOs
│   │   ├── Entities/                 # AppUser, Project, TaskItem
│   │   ├── Interfaces/               # IRepository<T>, ITaskRepository, etc.
│   │   └── DTOs/                     # Request/Response models
│   │
│   ├── TaskFlow.Infrastructure/      # Data + Services layer
│   │   ├── Data/                     # DbContext + EF Core configurations
│   │   ├── Repositories/             # Generic + concrete repository implementations
│   │   └── Services/                 # AuthService, TaskService (business logic)
│   │
│   └── TaskFlow.API/                 # Presentation layer
│       └── Controllers/              # AuthController, TasksController, ProjectsController
│
├── Dockerfile
└── docker-compose.yml
```

**Design Patterns used:**
- **Repository Pattern** — `IRepository<T>` generic base with domain-specific extensions
- **Service Layer** — Business logic isolated from controllers
- **Dependency Injection** — All services registered via .NET's built-in DI container
- **Clean Architecture** — Core layer has zero dependencies on Infrastructure

---

## 🚀 Quick Start

### Option 1: Docker (recommended)

```bash
git clone https://github.com/yourusername/taskflow-api
cd taskflow-api
docker-compose up --build
```

Swagger UI → `http://localhost:5000`

### Option 2: Local

**Prerequisites:** .NET 8 SDK, SQL Server

```bash
# Update connection string in appsettings.json, then:
cd src/TaskFlow.API
dotnet ef database update
dotnet run
```

---

## 🔐 Authentication Flow

```
POST /api/auth/register   →  returns JWT token
POST /api/auth/login      →  returns JWT token

All other endpoints require:
Authorization: Bearer <token>
```

Admin-only endpoints (DELETE) require `Role: Admin` in the JWT claims.

---

## 📡 API Endpoints

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Create account |
| POST | `/api/auth/login` | Get JWT token |

### Tasks
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks/project/{id}` | Get all tasks in a project |
| GET | `/api/tasks/{id}` | Get task by ID |
| GET | `/api/tasks/salesforce/{sfId}` | **Lookup by Salesforce Record ID** |
| POST | `/api/tasks` | Create task |
| PUT | `/api/tasks/{id}` | Update task |
| DELETE | `/api/tasks/{id}` | Delete task (Admin) |

### Projects
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/projects` | List all projects |
| GET | `/api/projects/{id}` | Get project with tasks |
| POST | `/api/projects` | Create project |
| PUT | `/api/projects/{id}` | Update project |
| DELETE | `/api/projects/{id}` | Delete project (Admin) |

---

## 🔗 Salesforce Integration Pattern

Each `TaskItem` carries a `SalesforceRecordId` field (18-char SF ID format). This enables bidirectional sync with Salesforce objects:

```json
POST /api/tasks
{
  "title": "Follow up with client",
  "projectId": 1,
  "priority": "High",
  "salesforceRecordId": "0015g00000XyzABAAZ"
}

// Later, look it up via SF ID:
GET /api/tasks/salesforce/0015g00000XyzABAAZ
```

This pattern mirrors how Salesforce consulting backends maintain record linkage between CRM data and internal workflow systems — allowing updates to propagate in either direction.

---

## 🗃️ Database Schema

```
AppUsers ──< Projects
AppUsers ──< TaskItems (as Assignee)
Projects ──< TaskItems
```

EF Core migrations handle schema creation automatically on startup.

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core 8 |
| Database | SQL Server 2022 |
| Auth | JWT Bearer Tokens |
| Docs | Swagger / OpenAPI 3.0 |
| Containerisation | Docker + Docker Compose |
| Password Hashing | BCrypt.Net |

---

## 📋 Sample Request

```bash
# 1. Register
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"fullName":"Jane Dev","email":"jane@example.com","password":"Secret@123"}'

# 2. Login → copy token from response

# 3. Create a task
curl -X POST http://localhost:5000/api/tasks \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Integrate Salesforce opportunity webhook",
    "description": "Map SF Opportunity.Stage to TaskStatus",
    "priority": "High",
    "projectId": 1,
    "salesforceRecordId": "0065g00000OpptyXXAA"
  }'
```

---

## 🧪 Running Tests

```bash
cd tests/TaskFlow.Tests
dotnet test
```

---

## 📄 License

MIT
