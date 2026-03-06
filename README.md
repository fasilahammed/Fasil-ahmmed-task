# Task Management System

A clean, modular Task Management API built with ASP.NET Core following Clean Architecture principles.

## Setup

1. Clone repo
2. `cd src/TaskManagement.API`
3. `dotnet run`
4. Open `https://localhost:5229/swagger`

## Test Users

| Username | Password  | Role  |
|----------|-----------|-------|
| fasil    | fasil123  | User  |
| admin    | admin123  | Admin |

## API Flow

1. Login → get JWT token
2. Authorize in Swagger
3. Use task endpoints

## Endpoints

- **POST** `/api/auth/login` - Get JWT token
- **GET** `/api/tasks` - Get all tasks (Admin sees all, User sees own)
- **POST** `/api/tasks` - Create a task
- **PUT** `/api/tasks/{id}` - Update task (own tasks only)
- **DELETE** `/api/tasks/{id}` - Delete task (own tasks only, cannot delete completed tasks)
- **PATCH** `/api/tasks/{id}/complete` - Mark complete (Admin only)

## Architecture

- **Domain Layer**: Core entities and repository interfaces (no dependencies)
- **Application Layer**: Business logic and DTOs (depends on Domain)
- **Infrastructure Layer**: EF Core implementation (depends on Domain)
- **API Layer**: Controllers and HTTP concerns (depends on Application + Infrastructure)

## Running Tests

```bash
dotnet test
```

## Key Features

- Clean Architecture with proper layer separation
- JWT authentication with role-based authorization
- In-memory database for easy testing
- Swagger UI with JWT support
- SOLID principles applied throughout
