# Deployment

This document covers deployment procedures, CI/CD pipelines, and infrastructure management for the Security & Visitor Management System.

## Deployment Overview

The VMS uses a modern CI/CD approach with containerized applications, infrastructure as code, and automated testing pipelines.

```mermaid
flowchart TD
    subgraph Development[Development Flow]
        DEV_CODE[Code Changes]
        DEV_TEST[Unit Tests]
        DEV_BUILD[Local Build]
        DEV_DEPLOY[Local Deploy]
    end
    
    subgraph CICD[CI/CD Pipeline]
        SCM[Source Control<br/>Git + GitHub]
        BUILD[Build Pipeline<br/>GitHub Actions]
        TEST[Test Suite<br/>Unit + Integration]
        SECURITY[Security Scan<br/>SAST + Dependency]
        ARTIFACT[Build Artifacts<br/>Docker Registry]
    end
    
    subgraph Staging[Staging Deployment]
        STAGE_DEPLOY[Auto Deploy]
        STAGE_TEST[Smoke Tests]
        STAGE_APPROVE[Manual Approval]
    end
    
    subgraph Production[Production Deployment]
        PROD_DEPLOY[Blue/Green Deploy]
        PROD_VERIFY[Health Checks]
        PROD_MONITOR[Monitoring]
    end
    
    DEV_CODE --> SCM
    SCM --> BUILD
    BUILD --> TEST
    TEST --> SECURITY
    SECURITY --> ARTIFACT
    ARTIFACT --> STAGE_DEPLOY
    STAGE_DEPLOY --> STAGE_TEST
    STAGE_TEST --> STAGE_APPROVE
    STAGE_APPROVE --> PROD_DEPLOY
    PROD_DEPLOY --> PROD_VERIFY
    PROD_VERIFY --> PROD_MONITOR
```

## CI/CD Pipeline

### GitHub Actions Workflow

#### Backend API Pipeline

```yaml
# .github/workflows/backend-ci-cd.yml
name: Backend CI/CD

on:
  push:
    branches: [main, develop]
    paths: ['src/Backend/**']
  pull_request:
    branches: [main]
    paths: ['src/Backend/**']

jobs:
  test:
    runs-on: ubuntu-latest
    services:
      postgres:
        image: postgres:16
        env:
          POSTGRES_PASSWORD: postgres
        options: >-
          --health-cmd pg_isready
          --health-interval 10s
          --health-timeout 5s
          --health-retries 5
      redis:
        image: redis:7
        options: >-
          --health-cmd "redis-cli ping"
          --health-interval 10s
          --health-timeout 5s
          --health-retries 5

    steps:
    - uses: actions/checkout@v4
    
    - name: Setup .NET 8
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore dependencies
      run: dotnet restore src/Backend/VMS.API/VMS.API.csproj
    
    - name: Build
      run: dotnet build src/Backend/VMS.API/VMS.API.csproj --configuration Release --no-restore
    
    - name: Run Unit Tests
      run: dotnet test tests/VMS.UnitTests/ --configuration Release --logger trx --collect:"XPlat Code Coverage"
    
    - name: Run Integration Tests
      run: dotnet test tests/VMS.IntegrationTests/ --configuration Release
      env:
        ConnectionStrings__DefaultConnection: Host=localhost;Database=vms_test;Username=postgres;Password=postgres
        ConnectionStrings__Redis: localhost:6379
    
    - name: Security Scan
      uses: securecodewarrior/github-action-add-sarif@v1
      with:
        sarif-file: 'security-scan.sarif'

  build-and-push:
    needs: test
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main' || github.ref == 'refs/heads/develop'
    
    steps:
    - uses: actions/checkout@v4
    
    - name: Build Docker Image
      run: |
        docker build -f infrastructure/docker/Dockerfile.api -t vms-api:${{ github.sha }} .
        docker tag vms-api:${{ github.sha }} vms-api:latest
    
    - name: Push to Registry
      run: |
        echo ${{ secrets.DOCKER_PASSWORD }} | docker login -u ${{ secrets.DOCKER_USERNAME }} --password-stdin
        docker push vms-api:${{ github.sha }}
        docker push vms-api:latest

  deploy-staging:
    needs: build-and-push
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/develop'
    environment: staging
    
    steps:
    - name: Deploy to Staging
      run: |
        # Kubernetes deployment
        kubectl set image deployment/vms-api vms-api=vms-api:${{ github.sha }} --namespace=staging
        kubectl rollout status deployment/vms-api --namespace=staging
    
    - name: Run Smoke Tests
      run: |
        # Wait for deployment
        sleep 60
        # Run basic health checks
        curl -f https://api-staging.vms.company.com/health || exit 1

  deploy-production:
    needs: build-and-push
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    environment: production
    
    steps:
    - name: Deploy to Production
      run: |
        # Blue-Green deployment
        kubectl apply -f k8s/production/blue-green-deployment.yaml
        kubectl patch service vms-api-service -p '{"spec":{"selector":{"version":"blue"}}}'
        kubectl rollout status deployment/vms-api-blue --namespace=production
```

#### Frontend Pipeline

```yaml
# .github/workflows/frontend-ci-cd.yml
name: Frontend CI/CD

on:
  push:
    branches: [main, develop]
    paths: ['src/Frontend/**']

jobs:
  test-and-build:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v4
    
    - name: Setup Node.js
      uses: actions/setup-node@v3
      with:
        node-version: '18'
        cache: 'npm'
        cache-dependency-path: src/Frontend/vms-frontend/package-lock.json
    
    - name: Install dependencies
      run: npm ci
      working-directory: src/Frontend/vms-frontend
    
    - name: Run ESLint
      run: npm run lint
      working-directory: src/Frontend/vms-frontend
    
    - name: Run Tests
      run: npm run test:ci
      working-directory: src/Frontend/vms-frontend
    
    - name: Build for Production
      run: npm run build
      working-directory: src/Frontend/vms-frontend
      env:
        VITE_API_URL: ${{ secrets.VITE_API_URL }}
    
    - name: Upload Build Artifacts
      uses: actions/upload-artifact@v3
      with:
        name: frontend-build
        path: src/Frontend/vms-frontend/dist

  deploy:
    needs: test-and-build
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    
    steps:
    - name: Download Build Artifacts
      uses: actions/download-artifact@v3
      with:
        name: frontend-build
    
    - name: Deploy to CDN
      run: |
        # Deploy to S3 + CloudFront or similar CDN
        aws s3 sync . s3://${{ secrets.S3_BUCKET }} --delete
        aws cloudfront create-invalidation --distribution-id ${{ secrets.CLOUDFRONT_ID }} --paths "/*"
```

### Quality Gates

#### Pre-merge Requirements
- [ ] All unit tests pass (>80% code coverage)
- [ ] Integration tests pass
- [ ] Security scan shows no high/critical vulnerabilities
- [ ] Code review approval from senior developer
- [ ] No linting errors or warnings

#### Deployment Gates
- [ ] Staging deployment successful
- [ ] Smoke tests pass in staging
- [ ] Performance tests show no regression
- [ ] Product owner approval for production deployment

---

## Infrastructure as Code

### Docker Configuration

#### Backend API Dockerfile

```dockerfile
# Multi-stage build for production optimization
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Install runtime dependencies
RUN apt-get update && apt-get install -y \
    curl \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files for dependency resolution
COPY ["src/Backend/VMS.API/VMS.API.csproj", "src/Backend/VMS.API/"]
COPY ["src/Backend/VMS.Application/VMS.Application.csproj", "src/Backend/VMS.Application/"]
COPY ["src/Backend/VMS.Domain/VMS.Domain.csproj", "src/Backend/VMS.Domain/"]
COPY ["src/Backend/VMS.Infrastructure/VMS.Infrastructure.csproj", "src/Backend/VMS.Infrastructure/"]
COPY ["src/Backend/VMS.SharedKernel/VMS.SharedKernel.csproj", "src/Backend/VMS.SharedKernel/"]

# Restore dependencies
RUN dotnet restore "src/Backend/VMS.API/VMS.API.csproj"

# Copy source code and build
COPY . .
WORKDIR "/src/src/Backend/VMS.API"
RUN dotnet build "VMS.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "VMS.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app

# Create non-root user for security
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Copy published application
COPY --from=publish /app/publish .

# Health check configuration
HEALTHCHECK --interval=30s --timeout=3s --start-period=60s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "VMS.API.dll"]
```

#### Docker Compose for Production

```yaml
# docker-compose.prod.yml
version: '3.8'

services:
  vms-api:
    image: vms-api:latest
    deploy:
      replicas: 3
      restart_policy:
        condition: on-failure
        delay: 5s
        max_attempts: 3
      resources:
        limits:
          cpus: '0.5'
          memory: 1G
        reservations:
          cpus: '0.25'
          memory: 512M
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=${DB_CONNECTION_STRING}
      - ConnectionStrings__Redis=${REDIS_CONNECTION_STRING}
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health"]
      interval: 30s
      timeout: 10s
      retries: 3
      start_period: 60s
    networks:
      - vms-network

  nginx:
    image: nginx:alpine
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./nginx/ssl:/etc/nginx/ssl:ro
    depends_on:
      - vms-api
    networks:
      - vms-network

networks:
  vms-network:
    driver: overlay
    attachable: true
```

### Kubernetes Deployment

#### Production Deployment Manifest

```yaml
# k8s/production/api-deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: vms-api
  namespace: vms-production
  labels:
    app: vms-api
    version: v1
spec:
  replicas: 6
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxSurge: 2
      maxUnavailable: 1
  selector:
    matchLabels:
      app: vms-api
  template:
    metadata:
      labels:
        app: vms-api
        version: v1
    spec:
      serviceAccountName: vms-api-sa
      securityContext:
        runAsNonRoot: true
        runAsUser: 1000
        fsGroup: 1000
      containers:
      - name: vms-api
        image: vms-api:latest
        ports:
        - containerPort: 8080
          name: http
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: vms-db-secret
              key: connection-string
        - name: JWT_SECRET
          valueFrom:
            secretKeyRef:
              name: vms-jwt-secret
              key: secret
        resources:
          requests:
            memory: "512Mi"
            cpu: "250m"
          limits:
            memory: "1Gi"
            cpu: "500m"
        livenessProbe:
          httpGet:
            path: /health
            port: 8080
          initialDelaySeconds: 30
          periodSeconds: 30
          timeoutSeconds: 5
          failureThreshold: 3
        readinessProbe:
          httpGet:
            path: /health/ready
            port: 8080
          initialDelaySeconds: 10
          periodSeconds: 10
          timeoutSeconds: 3
          failureThreshold: 3
        volumeMounts:
        - name: uploads-volume
          mountPath: /app/uploads
      volumes:
      - name: uploads-volume
        persistentVolumeClaim:
          claimName: vms-uploads-pvc

---
apiVersion: v1
kind: Service
metadata:
  name: vms-api-service
  namespace: vms-production
spec:
  selector:
    app: vms-api
  ports:
  - name: http
    port: 80
    targetPort: 8080
    protocol: TCP
  type: ClusterIP

---
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: vms-api-ingress
  namespace: vms-production
  annotations:
    kubernetes.io/ingress.class: nginx
    cert-manager.io/cluster-issuer: letsencrypt-prod
    nginx.ingress.kubernetes.io/rate-limit: "100"
    nginx.ingress.kubernetes.io/ssl-redirect: "true"
spec:
  tls:
  - hosts:
    - api.visitormanagement.com
    secretName: vms-api-tls
  rules:
  - host: api.visitormanagement.com
    http:
      paths:
      - path: /
        pathType: Prefix
        backend:
          service:
            name: vms-api-service
            port:
              number: 80
```

---

## Database Deployment

### Migration Strategy

#### Entity Framework Migrations

```csharp
// Production migration deployment
public class DatabaseMigrator
{
    public static async Task MigrateAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<VmsDbContext>();
        
        // Apply pending migrations
        await context.Database.MigrateAsync();
        
        // Seed essential data
        await SeedDataAsync(context);
    }
    
    private static async Task SeedDataAsync(VmsDbContext context)
    {
        // Seed system roles
        if (!await context.Roles.AnyAsync())
        {
            var roles = new[]
            {
                new IdentityRole { Name = "SystemAdmin", NormalizedName = "SYSTEMADMIN" },
                new IdentityRole { Name = "TenantAdmin", NormalizedName = "TENANTADMIN" },
                new IdentityRole { Name = "Security", NormalizedName = "SECURITY" },
                new IdentityRole { Name = "Receptionist", NormalizedName = "RECEPTIONIST" },
                new IdentityRole { Name = "Host", NormalizedName = "HOST" }
            };
            
            context.Roles.AddRange(roles);
            await context.SaveChangesAsync();
        }
    }
}
```

#### Migration Deployment Process

1. **Pre-deployment**:
   ```bash
   # Create database backup
   pg_dump -h $DB_HOST -U $DB_USER -d $DB_NAME > backup_$(date +%Y%m%d_%H%M%S).sql
   
   # Validate migration scripts
   dotnet ef migrations script --startup-project VMS.API --project VMS.Infrastructure --output migration.sql
   ```

2. **Deployment**:
   ```bash
   # Run migrations in production
   kubectl create job db-migration-$(date +%Y%m%d-%H%M%S) --from=cronjob/db-migration --namespace=vms-production
   ```

3. **Post-deployment**:
   ```bash
   # Verify migration success
   kubectl logs job/db-migration-latest --namespace=vms-production
   
   # Test application connectivity
   curl -f https://api.visitormanagement.com/health
   ```

### Zero-Downtime Deployment

#### Blue-Green Database Strategy

```yaml
# Blue-Green deployment for database changes
apiVersion: batch/v1
kind: Job
metadata:
  name: db-migration-blue-green
spec:
  template:
    spec:
      containers:
      - name: migration
        image: vms-migration:latest
        env:
        - name: MIGRATION_MODE
          value: "blue-green"
        - name: DB_BLUE_CONNECTION
          valueFrom:
            secretKeyRef:
              name: db-blue-secret
              key: connection-string
        - name: DB_GREEN_CONNECTION
          valueFrom:
            secretKeyRef:
              name: db-green-secret
              key: connection-string
        command: ["/bin/sh"]
        args:
        - -c
        - |
          # Apply migrations to green database
          dotnet ef database update --connection "$DB_GREEN_CONNECTION"
          
          # Sync data from blue to green
          pg_dump "$DB_BLUE_CONNECTION" | psql "$DB_GREEN_CONNECTION"
          
          # Switch application to green database
          kubectl patch configmap vms-config -p '{"data":{"connection-string":"$DB_GREEN_CONNECTION"}}'
          
          # Restart application pods
          kubectl rollout restart deployment/vms-api
      restartPolicy: OnFailure
```

---

## Rollout Procedures

### Blue-Green Deployment

#### Process Flow

```mermaid
sequenceDiagram
    participant Ops as Operations
    participant LB as Load Balancer
    participant Blue as Blue Environment
    participant Green as Green Environment
    participant Monitor as Monitoring
    
    Ops->>Green: Deploy new version
    Green->>Green: Run health checks
    Green->>Ops: Deployment successful
    
    Ops->>Monitor: Start monitoring green
    Monitor->>Green: Validate metrics
    Monitor->>Ops: Green environment healthy
    
    Ops->>LB: Switch 10% traffic to green
    Monitor->>Monitor: Monitor error rates
    
    Ops->>LB: Switch 50% traffic to green
    Monitor->>Monitor: Validate performance
    
    Ops->>LB: Switch 100% traffic to green
    Blue->>Blue: Mark as standby
    
    Note over Blue: Keep blue for quick rollback
```

#### Implementation Script

```bash
#!/bin/bash
# Blue-Green deployment script

set -e

NAMESPACE="vms-production"
APP_NAME="vms-api"
NEW_IMAGE="$1"
HEALTH_CHECK_URL="https://api.visitormanagement.com/health"

if [ -z "$NEW_IMAGE" ]; then
    echo "Usage: $0 <new-image-tag>"
    exit 1
fi

# Step 1: Deploy to green environment
echo "Deploying $NEW_IMAGE to green environment..."
kubectl set image deployment/${APP_NAME}-green ${APP_NAME}=${NEW_IMAGE} --namespace=${NAMESPACE}

# Step 2: Wait for rollout to complete
echo "Waiting for green deployment to be ready..."
kubectl rollout status deployment/${APP_NAME}-green --namespace=${NAMESPACE} --timeout=600s

# Step 3: Health check
echo "Performing health check on green environment..."
for i in {1..10}; do
    if curl -f ${HEALTH_CHECK_URL}; then
        echo "Health check passed"
        break
    else
        echo "Health check failed, attempt $i/10"
        sleep 10
    fi
    
    if [ $i -eq 10 ]; then
        echo "Health check failed, rolling back..."
        kubectl rollout undo deployment/${APP_NAME}-green --namespace=${NAMESPACE}
        exit 1
    fi
done

# Step 4: Switch traffic gradually
echo "Switching traffic to green environment..."

# Switch service to green
kubectl patch service ${APP_NAME}-service -p '{"spec":{"selector":{"version":"green"}}}' --namespace=${NAMESPACE}

# Monitor for 5 minutes
echo "Monitoring green environment for 5 minutes..."
sleep 300

# Step 5: Verify deployment
RESPONSE=$(curl -s -o /dev/null -w "%{http_code}" ${HEALTH_CHECK_URL})
if [ "$RESPONSE" -eq 200 ]; then
    echo "Deployment successful! Green environment is now active."
    
    # Mark blue as standby
    kubectl scale deployment ${APP_NAME}-blue --replicas=1 --namespace=${NAMESPACE}
    
    echo "Blue environment scaled down to 1 replica for quick rollback capability."
else
    echo "Deployment verification failed, rolling back..."
    kubectl patch service ${APP_NAME}-service -p '{"spec":{"selector":{"version":"blue"}}}' --namespace=${NAMESPACE}
    exit 1
fi
```

### Canary Deployment

#### Traffic Splitting Configuration

```yaml
# Istio VirtualService for canary deployment
apiVersion: networking.istio.io/v1beta1
kind: VirtualService
metadata:
  name: vms-api-canary
  namespace: vms-production
spec:
  hosts:
  - api.visitormanagement.com
  http:
  - match:
    - headers:
        canary:
          exact: "true"
    route:
    - destination:
        host: vms-api-service
        subset: canary
  - route:
    - destination:
        host: vms-api-service
        subset: stable
      weight: 95
    - destination:
        host: vms-api-service
        subset: canary
      weight: 5

---
apiVersion: networking.istio.io/v1beta1
kind: DestinationRule
metadata:
  name: vms-api-destination
  namespace: vms-production
spec:
  host: vms-api-service
  subsets:
  - name: stable
    labels:
      version: stable
  - name: canary
    labels:
      version: canary
```

### Rollback Procedures

#### Automated Rollback Triggers

```yaml
# Prometheus alerting rules for automated rollback
groups:
- name: deployment.rules
  rules:
  - alert: HighErrorRate
    expr: rate(http_requests_total{status=~"5.."}[5m]) > 0.05
    for: 2m
    labels:
      severity: critical
    annotations:
      summary: "High error rate detected"
      description: "Error rate is {{ $value }} which is above the 5% threshold"
      
  - alert: ResponseTimeHigh
    expr: histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m])) > 2
    for: 3m
    labels:
      severity: warning
    annotations:
      summary: "High response time detected"
      description: "95th percentile response time is {{ $value }}s"
```

#### Manual Rollback Script

```bash
#!/bin/bash
# Emergency rollback script

NAMESPACE="vms-production"
APP_NAME="vms-api"

echo "Initiating emergency rollback for ${APP_NAME}..."

# Switch traffic back to blue (previous version)
kubectl patch service ${APP_NAME}-service -p '{"spec":{"selector":{"version":"blue"}}}' --namespace=${NAMESPACE}

# Scale up blue environment if needed
kubectl scale deployment ${APP_NAME}-blue --replicas=6 --namespace=${NAMESPACE}

# Wait for blue to be ready
kubectl rollout status deployment/${APP_NAME}-blue --namespace=${NAMESPACE}

# Verify rollback
HEALTH_CHECK=$(curl -s -o /dev/null -w "%{http_code}" https://api.visitormanagement.com/health)
if [ "$HEALTH_CHECK" -eq 200 ]; then
    echo "Rollback successful! Blue environment is now active."
    
    # Scale down green environment
    kubectl scale deployment ${APP_NAME}-green --replicas=0 --namespace=${NAMESPACE}
else
    echo "Rollback verification failed! Manual intervention required."
    exit 1
fi

# Notify team
curl -X POST -H 'Content-type: application/json' \
    --data '{"text":"🚨 Emergency rollback completed for VMS API"}' \
    $SLACK_WEBHOOK_URL
```

---

## Monitoring and Health Checks

### Application Health Endpoints

```csharp
// Health check implementation
public class HealthController : ControllerBase
{
    [HttpGet("/health")]
    public async Task<IActionResult> Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
    
    [HttpGet("/health/ready")]
    public async Task<IActionResult> Ready([FromServices] IServiceProvider services)
    {
        var checks = new List<HealthCheck>();
        
        // Database connectivity
        try
        {
            var dbContext = services.GetRequiredService<VmsDbContext>();
            await dbContext.Database.CanConnectAsync();
            checks.Add(new HealthCheck("database", "healthy"));
        }
        catch (Exception ex)
        {
            checks.Add(new HealthCheck("database", "unhealthy", ex.Message));
        }
        
        // Redis connectivity
        try
        {
            var redis = services.GetRequiredService<IConnectionMultiplexer>();
            var db = redis.GetDatabase();
            await db.PingAsync();
            checks.Add(new HealthCheck("redis", "healthy"));
        }
        catch (Exception ex)
        {
            checks.Add(new HealthCheck("redis", "unhealthy", ex.Message));
        }
        
        var isHealthy = checks.All(c => c.Status == "healthy");
        var statusCode = isHealthy ? 200 : 503;
        
        return StatusCode(statusCode, new { 
            status = isHealthy ? "ready" : "not ready",
            checks = checks,
            timestamp = DateTime.UtcNow 
        });
    }
}

public record HealthCheck(string Name, string Status, string? Details = null);
```

### Deployment Verification

#### Post-Deployment Tests

```bash
#!/bin/bash
# Post-deployment verification script

API_URL="https://api.visitormanagement.com"
TIMEOUT=30

echo "Running post-deployment verification tests..."

# Test 1: Health check
echo "1. Testing health endpoint..."
HEALTH_RESPONSE=$(curl -s -w "%{http_code}" -o /tmp/health_response "${API_URL}/health" --max-time $TIMEOUT)
if [ "${HEALTH_RESPONSE: -3}" == "200" ]; then
    echo "✅ Health check passed"
else
    echo "❌ Health check failed (HTTP ${HEALTH_RESPONSE: -3})"
    exit 1
fi

# Test 2: Authentication endpoint
echo "2. Testing authentication..."
AUTH_RESPONSE=$(curl -s -w "%{http_code}" -o /tmp/auth_response \
    -X POST "${API_URL}/api/auth/login" \
    -H "Content-Type: application/json" \
    -d '{"email":"test@example.com","password":"TestPassword123!"}' \
    --max-time $TIMEOUT)

if [ "${AUTH_RESPONSE: -3}" == "200" ] || [ "${AUTH_RESPONSE: -3}" == "401" ]; then
    echo "✅ Authentication endpoint responding"
else
    echo "❌ Authentication endpoint failed (HTTP ${AUTH_RESPONSE: -3})"
    exit 1
fi

# Test 3: Database connectivity (via API)
echo "3. Testing database connectivity..."
DB_RESPONSE=$(curl -s -w "%{http_code}" -o /tmp/db_response \
    "${API_URL}/health/ready" --max-time $TIMEOUT)

if [ "${DB_RESPONSE: -3}" == "200" ]; then
    echo "✅ Database connectivity verified"
else
    echo "❌ Database connectivity failed (HTTP ${DB_RESPONSE: -3})"
    cat /tmp/db_response
    exit 1
fi

# Test 4: Performance baseline
echo "4. Testing response time baseline..."
RESPONSE_TIME=$(curl -s -w "%{time_total}" -o /dev/null "${API_URL}/health" --max-time $TIMEOUT)
if (( $(echo "$RESPONSE_TIME < 2.0" | bc -l) )); then
    echo "✅ Response time acceptable (${RESPONSE_TIME}s)"
else
    echo "⚠️ Response time high (${RESPONSE_TIME}s)"
fi

echo "All verification tests completed successfully! 🎉"
```

---

**Next**: [Configuration](configuration.md) | **Previous**: [Environments](environments.md)