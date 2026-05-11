# Security & Visitor Management System (VMS)

A modern, multi-tenant visitor management system built with .NET 8, React, PostgreSQL, and Redis.

## Tech Stack

- **Backend**: .NET 8 Web API (Clean Architecture)
- **Frontend**: React + TypeScript + Vite
- **Database**: PostgreSQL 16
- **Cache/Queue**: Redis 7
- **Background Jobs**: Hangfire (Redis storage)
- **Auth**: ASP.NET Identity + JWT
- **Email**: SMTP via MailKit

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) with npm
- [Docker](https://www.docker.com/) and Docker Compose

## Quick Start

### 1. Start Infrastructure (PostgreSQL + Redis)

```bash
docker compose up postgres redis -d
```

### 2. Run the Backend API

```bash
cd src/Backend/VMS.API
dotnet run
```

The API will be available at `http://localhost:5000` with Swagger UI at `http://localhost:5000/swagger`.

### 3. Run the Frontend

```bash
cd src/Frontend/vms-frontend
npm install
npm run dev
```

The frontend will be available at `http://localhost:5173`.

### Default Credentials

After first run, a demo admin account is seeded:

- **Email**: admin@vms.local
- **Password**: Admin@123!

## Project Structure

```
SecurityVisitorManagementSystem/
├── src/
│   ├── Backend/
│   │   ├── VMS.API/              # ASP.NET Web API
│   │   ├── VMS.Application/      # CQRS, DTOs, interfaces
│   │   ├── VMS.Domain/           # Entities, enums, events
│   │   ├── VMS.Infrastructure/   # EF Core, Redis, services
│   │   └── VMS.SharedKernel/     # Base types, Result pattern
│   └── Frontend/
│       └── vms-frontend/         # React + Vite + TypeScript
├── tests/                        # Unit, integration, E2E tests
├── infrastructure/               # Docker, nginx configs
└── docker-compose.yml
```

## API Documentation

Swagger/OpenAPI documentation is available at `/swagger` when running the API.

## Environment Variables

Copy `.env.example` to `.env` and update values as needed. See the file for all available configuration options.

## License

Proprietary - All rights reserved.
