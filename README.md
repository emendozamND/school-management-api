# School Management System API

A RESTful Web API developed with ASP.NET Core for managing students, teachers, and courses in a school environment.

## Features

- Teacher authentication
- Student management (CRUD operations)
- Course assignment
- SQL Server integration
- RESTful API architecture
- Layered architecture (Data Access + API)

## Technologies

### Backend

- ASP.NET Core
- C#
- SQL Server
- ADO.NET
- REST API

### Tools

- Visual Studio 2026
- Git
- GitHub

## Project Structure

```text
SchoolUdemy
│
├── AccesoDatos
│   ├── Models
│   ├── Operaciones
│   └── Database Access
│
├── WebApi
│   ├── Controllers
│   ├── Endpoints
│   └── Configuration
│
└── SchoolUdemy.slnx
```

## API Endpoints

### Authentication

```http
POST /api/Profesor/autenticacion
```

### Students

```http
GET /api/alumnosprofesor
```

```http
GET /api/alumno?id={id}
```

```http
POST /api/alumno
```

```http
PUT /api/alumno
```

```http
DELETE /api/alumno?id={id}
```

## Learning Objectives

This project was created to practice:

- ASP.NET Core Web API development
- SQL Server integration
- CRUD operations
- Layered architecture
- REST API design
- Git and GitHub workflow

## Future Improvements

- JWT Authentication
- Entity Framework Core
- Swagger Documentation
- Unit Testing
- Docker Support
- React Frontend

## Author

**Elías Mendoza**

Full Stack Developer

- ASP.NET Core
- React
- Angular
- Node.js
- SQL Server