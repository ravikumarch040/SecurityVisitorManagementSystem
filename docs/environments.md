# Environments

This document describes the different environments used for the Security & Visitor Management System, their configurations, and access patterns.

## Environment Overview

The VMS supports multiple deployment environments with different configurations and access controls:

```mermaid
graph TB
    subgraph DEV[Development Environment]
        DEV_API[API: localhost:5000]
        DEV_UI[UI: localhost:5173]
        DEV_DB[(PostgreSQL: localhost:5432)]
        DEV_REDIS[(Redis: localhost:6379)]
    end
    
    subgraph STAGING[Staging Environment]
        STAGE_LB[Load Balancer]
        STAGE_API[API Cluster]
        STAGE_UI[Static Hosting]
        STAGE_DB[(PostgreSQL Primary)]
        STAGE_REDIS[(Redis Cluster)]
    end
    
    subgraph PROD[Production Environment]
        PROD_CDN[CDN]
        PROD_LB[Load Balancer + WAF]
        PROD_API[API Cluster - Multi-AZ]
        PROD_DB[(PostgreSQL HA)]
        PROD_REDIS[(Redis HA Cluster)]
        PROD_BACKUP[(Backup Storage)]
    end
    
    DEV_API --> DEV_DB
    DEV_API --> DEV_REDIS
    STAGE_API --> STAGE_DB
    STAGE_API --> STAGE_REDIS
    PROD_API --> PROD_DB
    PROD_API --> PROD_REDIS
    PROD_DB --> PROD_BACKUP
```

## Development Environment

### Configuration
- **Purpose**: Local development and testing
- **Access**: Developer machines only
- **Data**: Synthetic test data, no real PII
- **Uptime**: On-demand (developer-controlled)

### Service Endpoints

| Service | URL | Port | Notes |
|---------|-----|------|-------|
| **Backend API** | `http://localhost:5000` | 5000 | ASP.NET Core Kestrel |
| **Frontend** | `http://localhost:5173` | 5173 | Vite dev server |
| **PostgreSQL** | `localhost:5432` | 5432 | Docker container |
| **Redis** | `localhost:6379` | 6379 | Docker container |
| **Swagger UI** | `http://localhost:5000/swagger` | 5000 | API documentation |
| **Hangfire Dashboard** | `http://localhost:5000/hangfire` | 5000 | Background jobs |

### Docker Compose Setup

```yaml
# Development docker-compose.yml
services:
  postgres:
    image: postgres:16-alpine
    environment:
      POSTGRES_DB: vms_db
      POSTGRES_USER: vms_user
      POSTGRES_PASSWORD: vms_password
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data
```

### Environment Variables

```bash
# .env.development
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=vms_db;Username=vms_user;Password=vms_password
ConnectionStrings__Redis=localhost:6379
JWT_SECRET=development-secret-key-32-chars-min
JWT_ISSUER=VMS-Dev
JWT_AUDIENCE=VMS-Dev-Client
EMAIL_SMTP_HOST=localhost
EMAIL_SMTP_PORT=1025
FILE_STORAGE_BASE_PATH=./uploads
CORS_ORIGINS=http://localhost:5173,http://localhost:3000
```

### Development Features
- **Hot Reload**: Enabled for both backend and frontend
- **Debug Logging**: Verbose logging to console and files
- **Swagger UI**: Interactive API documentation
- **Test Data Seeding**: Automatic population of sample data
- **Email Testing**: Local SMTP server (MailHog) for email testing

---

## Staging Environment

### Configuration
- **Purpose**: Integration testing, QA validation, demo environment
- **Access**: Development team, QA team, stakeholders
- **Data**: Anonymized production-like data
- **Uptime**: Business hours (8 AM - 6 PM EST)

### Service Endpoints

| Service | URL | Notes |
|---------|-----|-------|
| **Frontend** | `https://staging.vms.company.com` | Static hosting (Cloudflare/Netlify) |
| **Backend API** | `https://api-staging.vms.company.com` | Load-balanced API cluster |
| **Admin Portal** | `https://admin-staging.vms.company.com` | Management interface |

### Infrastructure

#### Application Tier
- **API Instances**: 2x containers (Docker/Kubernetes)
- **Load Balancer**: Application Load Balancer with health checks
- **Auto-scaling**: CPU > 70% triggers scale-out (max 4 instances)
- **SSL/TLS**: Let's Encrypt certificates with auto-renewal

#### Data Tier
- **PostgreSQL**: Single instance with daily backups
- **Redis**: Single instance with persistence enabled
- **File Storage**: AWS S3 compatible object storage
- **Backup Schedule**: Daily at 2 AM EST, 7-day retention

#### Monitoring
- **Uptime Monitoring**: External service (UptimeRobot)
- **Application Logs**: Centralized logging (ELK stack)
- **Performance Metrics**: Application Insights/New Relic
- **Error Tracking**: Sentry for exception monitoring

### Environment Variables

```bash
# Staging environment configuration
ASPNETCORE_ENVIRONMENT=Staging
ConnectionStrings__DefaultConnection=Host=staging-db.internal;Database=vms_staging;Username=vms_app;Password=${DB_PASSWORD}
ConnectionStrings__Redis=staging-redis.internal:6379
JWT_SECRET=${JWT_SECRET_STAGING}
EMAIL_SMTP_HOST=smtp.sendgrid.net
EMAIL_SMTP_PORT=587
FILE_STORAGE_BASE_PATH=https://staging-files.s3.amazonaws.com/vms
CORS_ORIGINS=https://staging.vms.company.com
```

### Access Control
- **VPN Required**: All staging services behind VPN
- **Authentication**: Company SSO integration
- **Team Access**:
  - Developers: Full admin access
  - QA Team: Test data management
  - Product Team: Read-only dashboard access

---

## Production Environment

### Configuration
- **Purpose**: Live system serving actual customers
- **Access**: Operations team, on-call engineers only
- **Data**: Real customer data with full privacy controls
- **Uptime**: 99.9% SLA (< 8.76 hours downtime/year)

### Service Endpoints

| Service | URL | Notes |
|---------|-----|-------|
| **Primary Frontend** | `https://app.visitormanagement.com` | Global CDN distribution |
| **API Gateway** | `https://api.visitormanagement.com` | Multi-region load balancer |
| **Admin Portal** | `https://admin.visitormanagement.com` | Restricted admin access |
| **Status Page** | `https://status.visitormanagement.com` | Public system status |

### High Availability Architecture

#### Multi-Region Setup
- **Primary Region**: US-East-1 (Virginia)
- **Secondary Region**: US-West-2 (Oregon)  
- **Failover**: Automatic DNS failover with 60-second RTO
- **Data Replication**: Cross-region database replication

#### Application Tier
```yaml
# Production Kubernetes deployment
apiVersion: apps/v1
kind: Deployment
metadata:
  name: vms-api
spec:
  replicas: 6
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxSurge: 2
      maxUnavailable: 1
  template:
    spec:
      containers:
      - name: api
        image: vms-api:latest
        resources:
          requests:
            memory: "512Mi"
            cpu: "250m"
          limits:
            memory: "1Gi"
            cpu: "500m"
        readinessProbe:
          httpGet:
            path: /health
            port: 8080
          initialDelaySeconds: 30
          periodSeconds: 10
```

#### Data Tier Production Setup

**PostgreSQL Cluster**:
- **Primary**: RDS PostgreSQL 16 (Multi-AZ)
- **Read Replicas**: 2x instances for read-heavy workloads
- **Backup**: Automated daily snapshots + point-in-time recovery
- **Monitoring**: CloudWatch + custom performance dashboards

**Redis Configuration**:
- **Setup**: ElastiCache Redis cluster (6 nodes across 3 AZs)
- **Memory**: 64GB total capacity with automatic failover
- **Persistence**: Daily snapshots to S3
- **Security**: VPC isolation + encryption in transit/at rest

### Production Environment Variables

```bash
# Production configuration (managed via secret management)
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=${RDS_CONNECTION_STRING}
ConnectionStrings__Redis=${ELASTICACHE_ENDPOINT}
JWT_SECRET=${VAULT_JWT_SECRET}
JWT_ISSUER=VMS-Production
EMAIL_SMTP_HOST=smtp.sendgrid.net
FILE_STORAGE_BASE_PATH=${S3_BUCKET_URL}
CORS_ORIGINS=https://app.visitormanagement.com
```

### Security Configuration

#### Network Security
- **WAF**: AWS WAF with OWASP Top 10 rules
- **DDoS Protection**: CloudFlare DDoS mitigation
- **VPC**: Isolated network with private subnets
- **NAT Gateway**: Outbound internet access for updates

#### Access Control
- **Bastion Host**: Secure SSH access for emergency maintenance
- **IAM Roles**: Least-privilege access for all services
- **Audit Logging**: All administrative actions logged
- **MFA**: Required for all production system access

### Monitoring and Alerting

#### System Monitoring
```yaml
# Key production alerts
alerts:
  - name: High API Response Time
    condition: avg_response_time > 2s for 5 minutes
    action: Page on-call engineer
  
  - name: Database Connection Pool Exhaustion
    condition: active_connections > 80% of max_connections
    action: Auto-scale read replicas
  
  - name: Redis Memory Usage
    condition: memory_usage > 90% for 10 minutes
    action: Alert ops team + scale cluster
  
  - name: Failed Authentication Rate
    condition: failed_auth_rate > 10/minute
    action: Security alert + potential IP blocking
```

#### Performance Metrics
- **Response Time**: P95 < 500ms, P99 < 1000ms
- **Throughput**: 10,000+ requests/minute peak capacity
- **Error Rate**: < 0.1% server errors
- **Availability**: 99.9% uptime measured over rolling 30 days

---

## Environment Management

### Promotion Pipeline

```mermaid
flowchart LR
    DEV[Development] --> REVIEW{Code Review}
    REVIEW --> STAGE[Staging Deploy]
    STAGE --> QA{QA Validation}
    QA --> UAT{User Acceptance}
    UAT --> PROD[Production Deploy]
    
    REVIEW -->|Failed| DEV
    QA -->|Failed| DEV  
    UAT -->|Failed| DEV
```

### Deployment Process

#### Staging Deployment (Automated)
1. **Trigger**: Push to `develop` branch
2. **Build**: Docker images built and pushed to registry
3. **Database**: Migration scripts run against staging DB
4. **Deploy**: Rolling deployment with health checks
5. **Verification**: Automated smoke tests
6. **Notification**: Team notified of deployment status

#### Production Deployment (Manual Approval)
1. **Trigger**: Manual promotion from staging
2. **Approval**: Required approvals from tech lead + product owner
3. **Pre-deployment**: Database backup + maintenance window notification
4. **Deploy**: Blue-green deployment with gradual traffic shift
5. **Verification**: Comprehensive health checks + business metric validation
6. **Rollback**: Automatic rollback if health checks fail

### Configuration Management

#### Environment-Specific Settings

| Setting | Development | Staging | Production |
|---------|------------|---------|------------|
| **Database Pool Size** | 5 | 20 | 50 |
| **JWT Expiry** | 24 hours | 15 minutes | 15 minutes |
| **File Upload Max Size** | 10MB | 5MB | 5MB |
| **Rate Limiting** | Disabled | 1000/hour | 100/hour (public) |
| **Logging Level** | Debug | Information | Warning |
| **CORS Origins** | `*` | Staging domain only | Production domains only |

#### Secret Management

**Development**:
- `.env` files (not committed to source control)
- Local environment variables
- Docker secrets for containers

**Staging/Production**:
- HashiCorp Vault / Azure Key Vault
- Kubernetes secrets with encryption at rest
- AWS Systems Manager Parameter Store
- Rotation policies for sensitive credentials

### Environment Access Matrix

| Role | Development | Staging | Production |
|------|------------|---------|------------|
| **Developer** | Full access | Full access | Read-only logs |
| **QA Engineer** | Full access | Full access | No access |
| **DevOps Engineer** | Full access | Full access | Full access |
| **Product Manager** | Dashboard only | Dashboard only | Dashboard only |
| **Security Team** | Audit access | Audit access | Full audit access |
| **On-call Engineer** | Full access | Full access | Emergency access |

### Disaster Recovery

#### Backup Strategy
- **Database**: 
  - Development: No backups (recreatable)
  - Staging: Daily snapshots, 7-day retention
  - Production: Hourly snapshots, 30-day retention + yearly archives

- **File Storage**:
  - Development: Local filesystem
  - Staging: Weekly S3 backups
  - Production: Real-time S3 replication + cross-region backup

#### Recovery Procedures
- **RTO (Recovery Time Objective)**: 4 hours for production
- **RPO (Recovery Point Objective)**: 1 hour for production
- **Automated Failover**: Database and Redis clusters
- **Manual Failover**: Application tier and DNS switching

---

**Next**: [Deployment](deployment.md) | **Previous**: [Security & Access](security-access.md)