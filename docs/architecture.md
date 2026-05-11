# System Architecture

## Overview

The Security & Visitor Management System follows a **Clean Architecture** pattern, ensuring separation of concerns, testability, and maintainability. The system is designed as a distributed application with a clear separation between backend API and frontend client.

## System Context

The VMS operates as a web-based application serving multiple stakeholders:

```mermaid
graph TB
    subgraph External[External Actors]
        V[Visitors]
        H[Hosts/Employees] 
        A[Administrators]
        R[Receptionists]
        S[Security Personnel]
    end
    
    subgraph VMS[Visitor Management System]
        FE[Frontend App<br/>React + TypeScript]
        API[Backend API<br/>.NET 8]
        DB[(PostgreSQL<br/>Database)]
        REDIS[(Redis<br/>Cache & Jobs)]
    end
    
    subgraph External_Services[External Services]
        SMTP[Email Service<br/>SMTP]
        SMS[SMS Gateway<br/>TBD]
        PRINT[Badge Printer<br/>Network Printer]
    end
    
    V --> FE
    H --> FE
    A --> FE
    R --> FE
    S --> FE
    
    FE --> API
    API --> DB
    API --> REDIS
    API --> SMTP
    API --> SMS
    API --> PRINT
```

## High-Level Architecture

The system implements a **layered Clean Architecture** with the following structure:

```mermaid
graph TB
    subgraph Presentation[Presentation Layer]
        UI[React Frontend<br/>Port: 5173]
        WEBAPI[ASP.NET Core Web API<br/>Port: 5000]
    end
    
    subgraph Application[Application Layer]
        CQRS[CQRS Handlers<br/>Commands & Queries]
        DTO[DTOs & Contracts]
        IFACES[Interfaces & Abstractions]
    end
    
    subgraph Domain[Domain Layer]
        ENT[Entities & Aggregates]
        VO[Value Objects]
        EVENTS[Domain Events]
        RULES[Business Rules]
    end
    
    subgraph Infrastructure[Infrastructure Layer]
        EF[Entity Framework<br/>PostgreSQL]
        REDIS_INFRA[Redis Client<br/>Caching & Jobs]
        EMAIL[Email Services<br/>MailKit]
        FILES[File Storage<br/>Local/Cloud]
        EXT[External Integrations]
    end
    
    UI --> WEBAPI
    WEBAPI --> CQRS
    CQRS --> ENT
    CQRS --> IFACES
    IFACES --> EF
    IFACES --> REDIS_INFRA
    IFACES --> EMAIL
    IFACES --> FILES
```

## Technology Stack

### Backend (.NET 8)

| Component | Technology | Purpose |
|-----------|------------|---------|
| **Web Framework** | ASP.NET Core 8.0 | REST API, middleware, dependency injection |
| **Architecture** | Clean Architecture | Separation of concerns, testability |
| **Database ORM** | Entity Framework Core 8.0 | Data access, migrations, LINQ queries |
| **Authentication** | ASP.NET Identity + JWT | User management, token-based auth |
| **Background Jobs** | Hangfire + Redis | Async processing, scheduled tasks |
| **Caching** | Redis 7 + IMemoryCache | Performance optimization |
| **Logging** | Serilog | Structured logging to console/files |
| **API Documentation** | Swagger/OpenAPI | Interactive API documentation |
| **Email** | MailKit | SMTP email delivery |
| **Validation** | FluentValidation | Request/model validation |
| **Mapping** | AutoMapper | Object-to-object mapping |

### Frontend (React)

| Component | Technology | Purpose |
|-----------|------------|---------|
| **Framework** | React 18 | UI library with modern hooks |
| **Language** | TypeScript 5.9 | Type safety and developer experience |
| **Build Tool** | Vite 7.3 | Fast development server and bundling |
| **State Management** | Zustand 5.0 | Simple, scalable state management |
| **Data Fetching** | TanStack Query 5.90 | Server state management and caching |
| **Forms** | React Hook Form 7.71 | Form handling with validation |
| **Validation** | Zod 4.3 | Runtime type validation |
| **HTTP Client** | Axios 1.13 | API communication |
| **Routing** | React Router 7.13 | Client-side routing |
| **Notifications** | React Hot Toast 2.6 | User feedback and notifications |
| **Icons** | Lucide React 0.577 | Modern icon library |

### Infrastructure

| Component | Technology | Purpose |
|-----------|------------|---------|
| **Database** | PostgreSQL 16 Alpine | Primary data storage |
| **Cache/Jobs** | Redis 7 Alpine | Caching and background job queue |
| **Containerization** | Docker + Docker Compose | Development and deployment |
| **Web Server** | Kestrel (built-in) | HTTP server for .NET API |
| **Reverse Proxy** | TBD (nginx recommended) | Load balancing, SSL termination |

## Module Breakdown

### Backend Modules

```mermaid
graph LR
    subgraph API[VMS.API]
        CTRL[Controllers]
        MW[Middleware]
        CONF[Configuration]
    end
    
    subgraph APP[VMS.Application]
        CMD[Commands]
        QRY[Queries]
        HANDLE[Handlers]
        DTOS[DTOs]
    end
    
    subgraph DOM[VMS.Domain]
        AGG[Aggregates]
        ENTITIES[Entities]
        VOBJ[Value Objects]
        DEVENTS[Domain Events]
    end
    
    subgraph INFRA[VMS.Infrastructure]
        REPO[Repositories]
        DBCTX[DbContext]
        SERVICES[External Services]
        JOBS[Background Jobs]
    end
    
    subgraph SHARED[VMS.SharedKernel]
        RESULT[Result Pattern]
        BASE[Base Classes]
        COMMON[Common Types]
    end
    
    API --> APP
    APP --> DOM
    APP --> INFRA
    DOM --> SHARED
    INFRA --> SHARED
```

#### VMS.API
- **Controllers**: REST endpoints for visitor operations
- **Middleware**: Authentication, CORS, error handling
- **Configuration**: Dependency injection, services setup

#### VMS.Application  
- **CQRS Pattern**: Commands for writes, queries for reads
- **DTOs**: Data transfer objects for API contracts
- **Handlers**: Business logic orchestration
- **Interfaces**: Abstractions for infrastructure

#### VMS.Domain
- **Entities**: Core business objects (Tenant, Visitor, Host, etc.)
- **Aggregates**: Consistency boundaries (VisitorSession)
- **Value Objects**: Immutable data structures (Email, PhoneNumber)
- **Domain Events**: Cross-cutting concerns and integration

#### VMS.Infrastructure
- **Repositories**: Data access implementations
- **DbContext**: Entity Framework configuration
- **External Services**: Email, SMS, file storage
- **Background Jobs**: Hangfire job definitions

#### VMS.SharedKernel
- **Result Pattern**: Consistent error handling
- **Base Classes**: Common entity patterns
- **Common Types**: Shared value objects and enums

### Frontend Modules

```mermaid
graph TB
    subgraph PAGES[Pages]
        LOGIN[Login/Auth]
        DASH[Dashboard]
        VISITORS[Visitor Management]
        ADMIN[Administration]
    end
    
    subgraph COMPONENTS[Components]
        FORMS[Form Components]
        UI[UI Components]
        LAYOUT[Layout Components]
    end
    
    subgraph SERVICES[Services]
        API_CLIENT[API Client]
        AUTH_SVC[Auth Service]
        NOTIFICATIONS[Notification Service]
    end
    
    subgraph STORE[State Management]
        AUTH_STORE[Auth Store]
        VISITOR_STORE[Visitor Store]
        UI_STORE[UI Store]
    end
    
    PAGES --> COMPONENTS
    PAGES --> SERVICES
    PAGES --> STORE
    SERVICES --> API_CLIENT
    COMPONENTS --> STORE
```

## Data Flow

### Typical Visitor Check-in Flow

```mermaid
sequenceDiagram
    participant V as Visitor
    participant UI as Frontend
    participant API as Backend API
    participant DB as PostgreSQL
    participant REDIS as Redis
    participant EMAIL as Email Service
    
    V->>UI: Fill check-in form
    UI->>API: POST /api/visitors/checkin
    API->>DB: Validate visitor/host
    API->>DB: Create VisitorSession
    API->>REDIS: Cache session data
    API->>REDIS: Queue notification job
    API->>UI: Return QR code & badge
    
    Note over REDIS: Background Job Processing
    REDIS->>EMAIL: Send host notification
    EMAIL->>Host: Email notification
    
    UI->>V: Display digital badge
```

## Security Architecture

### Authentication Flow

```mermaid
sequenceDiagram
    participant C as Client
    participant API as API Gateway
    participant AUTH as Auth Service
    participant DB as Database
    
    C->>API: POST /auth/login
    API->>AUTH: Validate credentials
    AUTH->>DB: Query user & roles
    AUTH->>AUTH: Generate JWT token
    AUTH->>API: Return JWT + user info
    API->>C: JWT token + user profile
    
    Note over C: Store JWT in memory/storage
    
    C->>API: GET /api/visitors (with JWT)
    API->>API: Validate JWT signature
    API->>API: Extract user claims
    API->>DB: Query with tenant context
    API->>C: Filtered data response
```

### Multi-tenant Data Isolation

```mermaid
graph TB
    subgraph Tenant_A[Tenant A Data]
        A_VISITORS[Visitors]
        A_HOSTS[Hosts]
        A_SESSIONS[Sessions]
    end
    
    subgraph Tenant_B[Tenant B Data]
        B_VISITORS[Visitors]
        B_HOSTS[Hosts] 
        B_SESSIONS[Sessions]
    end
    
    subgraph Shared[Shared Data]
        USERS[Users/Identity]
        TENANTS[Tenant Config]
        SYSTEM[System Settings]
    end
    
    JWT[JWT Token] --> TENANT_ID[Tenant ID]
    TENANT_ID --> A_VISITORS
    TENANT_ID --> A_HOSTS
    TENANT_ID --> A_SESSIONS
```

## Deployment Architecture

### Development Environment

```mermaid
graph TB
    DEV[Developer Machine]
    
    subgraph Docker[Docker Compose]
        PG[PostgreSQL:5432]
        RD[Redis:6379]
    end
    
    subgraph Local[Local Processes]
        API[.NET API:5000]
        UI[Vite Dev Server:5173]
    end
    
    DEV --> Docker
    DEV --> Local
    API --> PG
    API --> RD
    UI --> API
```

### Production Architecture (Recommended)

```mermaid
graph TB
    subgraph LoadBalancer[Load Balancer]
        LB[nginx/ALB]
    end
    
    subgraph WebTier[Web Tier]
        API1[API Instance 1]
        API2[API Instance 2]
    end
    
    subgraph DataTier[Data Tier]
        PG_PRIMARY[(PostgreSQL Primary)]
        PG_REPLICA[(PostgreSQL Replica)]
        REDIS_CLUSTER[Redis Cluster]
    end
    
    subgraph StaticAssets[Static Assets]
        CDN[CDN/Object Storage]
        UPLOADS[File Storage]
    end
    
    LB --> API1
    LB --> API2
    API1 --> PG_PRIMARY
    API2 --> PG_PRIMARY
    API1 --> REDIS_CLUSTER
    API2 --> REDIS_CLUSTER
    PG_PRIMARY --> PG_REPLICA
    API1 --> CDN
    API2 --> UPLOADS
```

## Performance Considerations

### Caching Strategy
- **Redis**: Session data, frequent queries, background job queue
- **Memory Cache**: Application-level caching for static data
- **Database**: Proper indexing on tenant_id, timestamps, lookup fields

### Scalability Patterns
- **Horizontal Scaling**: Multiple API instances behind load balancer
- **Database**: Read replicas for reporting queries
- **Background Jobs**: Redis-based job queue with multiple workers
- **File Storage**: Object storage (AWS S3, Azure Blob) for uploads

### Monitoring Points
- **API Response Times**: Critical endpoints performance
- **Database Performance**: Query execution times, connection pool
- **Cache Hit Ratios**: Redis and memory cache effectiveness
- **Background Jobs**: Queue length, job processing times
- **Resource Utilization**: CPU, memory, disk I/O

---

**Next**: [Data Model](data-model.md) | **Previous**: [Project Overview](project-overview.md)