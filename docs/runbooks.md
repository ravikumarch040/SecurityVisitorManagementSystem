# Runbooks

This document provides step-by-step operational procedures for common maintenance tasks, troubleshooting, and incident response for the Security & Visitor Management System.

## Table of Contents

- [System Health Monitoring](#system-health-monitoring)
- [Database Operations](#database-operations)
- [Cache Management](#cache-management)
- [Backup and Recovery](#backup-and-recovery)
- [Common Issues and Troubleshooting](#common-issues-and-troubleshooting)
- [Emergency Procedures](#emergency-procedures)
- [Maintenance Tasks](#maintenance-tasks)
- [Monitoring and Alerting](#monitoring-and-alerting)

---

## System Health Monitoring

### Daily Health Check Procedure

**Frequency**: Daily (9 AM EST)  
**Estimated Time**: 15 minutes  
**Required Access**: Read-only monitoring access

#### 1. Check System Status Dashboard

```bash
# Access monitoring dashboard
curl -f https://api.visitormanagement.com/health

# Expected response
{
  "status": "healthy",
  "timestamp": "2026-05-12T14:00:00Z",
  "services": {
    "database": "healthy",
    "redis": "healthy",
    "email": "healthy"
  }
}
```

#### 2. Verify Key Metrics

| Metric | Healthy Range | Action if Outside Range |
|--------|---------------|------------------------|
| **API Response Time (P95)** | < 1000ms | Investigate performance issues |
| **Error Rate** | < 1% | Check error logs |
| **Active Visitors** | Varies by location | Validate against expected occupancy |
| **Database Connections** | < 80% of pool | Check for connection leaks |
| **Redis Memory Usage** | < 85% | Clear cache if necessary |

#### 3. Check Recent Alerts

```bash
# Query recent alerts (last 24 hours)
kubectl logs -n monitoring alertmanager-xxx --since=24h | grep -i "firing"

# Check Grafana dashboard
# Navigate to https://monitoring.visitormanagement.com/grafana
```

#### 4. Validate Critical Workflows

```bash
# Test authentication endpoint
curl -X POST https://api.visitormanagement.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"healthcheck@vms.local","password":"HealthCheck123!"}'

# Test visitor check-in flow (using test QR code)
curl -X POST https://api.visitormanagement.com/api/visits/kiosk/check-in/qr \
  -H "Content-Type: application/json" \
  -d '{"qrContent":"TEST_QR_123","entryPointId":"test-entry-point"}'
```

---

## Database Operations

### Database Health Check

**Frequency**: Daily  
**Estimated Time**: 10 minutes  
**Required Access**: Database read access

#### 1. Connection and Performance Check

```sql
-- Check active connections
SELECT count(*) as active_connections, 
       max_conn as max_connections,
       ROUND(100.0 * count(*) / max_conn, 2) as connection_usage_percent
FROM pg_stat_activity, 
     (SELECT setting::int as max_conn FROM pg_settings WHERE name = 'max_connections') s;

-- Check database size and growth
SELECT 
    schemaname,
    tablename,
    pg_size_pretty(pg_total_relation_size(schemaname||'.'||tablename)) as size,
    pg_total_relation_size(schemaname||'.'||tablename) as size_bytes
FROM pg_tables 
WHERE schemaname = 'public'
ORDER BY size_bytes DESC
LIMIT 10;

-- Check for long-running queries
SELECT 
    pid,
    now() - pg_stat_activity.query_start AS duration,
    query,
    state
FROM pg_stat_activity
WHERE (now() - pg_stat_activity.query_start) > interval '5 minutes'
  AND state != 'idle';
```

#### 2. Data Integrity Checks

```sql
-- Check for orphaned records
SELECT 
    'Visits without Visitors' as issue,
    COUNT(*) as count
FROM Visits v
LEFT JOIN Visitors vis ON v.VisitorId = vis.Id
WHERE vis.Id IS NULL

UNION ALL

SELECT 
    'Visits without Locations' as issue,
    COUNT(*) as count
FROM Visits v
LEFT JOIN Locations l ON v.LocationId = l.Id
WHERE l.Id IS NULL;

-- Check tenant data isolation
SELECT 
    TenantId,
    COUNT(*) as visit_count,
    COUNT(DISTINCT VisitorId) as unique_visitors
FROM Visits
WHERE CreatedAt >= CURRENT_DATE - INTERVAL '7 days'
GROUP BY TenantId
ORDER BY visit_count DESC;
```

### Database Backup Verification

**Frequency**: Daily (automated)  
**Verification**: Daily  
**Estimated Time**: 5 minutes

```bash
# Check latest backup status
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT 
    backup_date,
    backup_size_mb,
    backup_type,
    status
FROM backup_log 
ORDER BY backup_date DESC 
LIMIT 5;"

# Verify backup file exists and is recent
LATEST_BACKUP=$(find /backup/postgresql/ -name "*.sql.gz" -mtime -1 | head -1)
if [ -n "$LATEST_BACKUP" ]; then
    echo "✅ Recent backup found: $LATEST_BACKUP"
    ls -lh "$LATEST_BACKUP"
else
    echo "❌ No recent backup found!"
    # Alert operations team
fi

# Test backup integrity (on test database)
gunzip -c "$LATEST_BACKUP" | head -100 | grep -q "PostgreSQL database dump"
if [ $? -eq 0 ]; then
    echo "✅ Backup file appears valid"
else
    echo "❌ Backup file may be corrupted"
fi
```

### Database Migration

**When**: Before major releases  
**Estimated Time**: Varies  
**Required Access**: Database admin

#### Pre-Migration Checklist

- [ ] Full database backup completed
- [ ] Migration scripts tested on staging
- [ ] Maintenance window scheduled
- [ ] Rollback plan prepared
- [ ] Team notified

#### Migration Procedure

```bash
# 1. Create backup
pg_dump -h $DB_HOST -U $DB_USER -d $DB_NAME > backup_pre_migration_$(date +%Y%m%d_%H%M%S).sql

# 2. Verify backup
head -20 backup_pre_migration_*.sql

# 3. Apply migration (using Entity Framework)
cd src/Backend/VMS.API
dotnet ef database update --connection "$PRODUCTION_CONNECTION_STRING"

# 4. Verify migration success
dotnet ef migrations list --connection "$PRODUCTION_CONNECTION_STRING"

# 5. Test application connectivity
curl -f https://api.visitormanagement.com/health

# 6. Monitor for 15 minutes
watch -n 30 'curl -s https://api.visitormanagement.com/health | jq .status'
```

---

## Cache Management

### Redis Health Check

**Frequency**: Daily  
**Estimated Time**: 5 minutes

```bash
# Connect to Redis and check status
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD info

# Key metrics to check:
# - used_memory_human: Should be < 85% of maxmemory
# - connected_clients: Normal range varies
# - keyspace_hits/(keyspace_hits + keyspace_misses): Should be > 0.9

# Check for large keys that might cause issues
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --bigkeys

# Monitor real-time commands
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD monitor
```

### Cache Clearance Procedures

#### Clear All Cache (Emergency)

```bash
# ⚠️  WARNING: This will clear ALL cached data
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD flushdb

# Alternative: Clear specific patterns
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan --pattern "vms:*" | xargs redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD del
```

#### Clear Tenant-Specific Cache

```bash
# Clear cache for specific tenant
TENANT_ID="123e4567-e89b-12d3-a456-426614174000"
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan --pattern "vms:tenant:${TENANT_ID}:*" | \
xargs redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD del

echo "Cleared cache for tenant: $TENANT_ID"
```

#### Clear Configuration Cache

```bash
# Clear configuration cache (forces reload from database)
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan --pattern "vms:config:*" | \
xargs redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD del

echo "Configuration cache cleared. Applications will reload config from database."
```

---

## Backup and Recovery

### Emergency Database Recovery

**Scenario**: Database corruption or accidental data deletion  
**RTO**: 4 hours  
**RPO**: 1 hour

#### 1. Assess the Situation

```bash
# Check database connectivity
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "SELECT version();"

# If connection fails, check if it's a connection issue or data corruption
pg_isready -h $DB_HOST -p $DB_PORT

# Check PostgreSQL logs
tail -100 /var/log/postgresql/postgresql-*.log
```

#### 2. Initiate Recovery Mode

```bash
# 1. Put application in maintenance mode
kubectl patch deployment vms-api -p '{"spec":{"replicas":0}}'

# 2. Create maintenance page
kubectl apply -f k8s/maintenance-mode.yaml

# 3. Verify no active connections to database
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT pid, query FROM pg_stat_activity 
WHERE datname = '$DB_NAME' AND pid <> pg_backend_pid();"

# 4. Terminate active connections if any
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT pg_terminate_backend(pid) FROM pg_stat_activity 
WHERE datname = '$DB_NAME' AND pid <> pg_backend_pid();"
```

#### 3. Restore from Backup

```bash
# Find latest backup
LATEST_BACKUP=$(find /backup/postgresql/ -name "*.sql.gz" -mtime -1 | sort -r | head -1)
echo "Using backup: $LATEST_BACKUP"

# Drop and recreate database (⚠️ DESTRUCTIVE)
psql -h $DB_HOST -U $DB_USER -d postgres -c "DROP DATABASE IF EXISTS ${DB_NAME}_old;"
psql -h $DB_HOST -U $DB_USER -d postgres -c "ALTER DATABASE $DB_NAME RENAME TO ${DB_NAME}_old;"
psql -h $DB_HOST -U $DB_USER -d postgres -c "CREATE DATABASE $DB_NAME OWNER $DB_USER;"

# Restore from backup
gunzip -c "$LATEST_BACKUP" | psql -h $DB_HOST -U $DB_USER -d $DB_NAME

# Verify restoration
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
SELECT 
    schemaname, 
    tablename, 
    n_tup_ins as inserts,
    n_tup_upd as updates,
    n_tup_del as deletes
FROM pg_stat_user_tables 
ORDER BY n_tup_ins + n_tup_upd + n_tup_del DESC 
LIMIT 10;"
```

#### 4. Validate and Resume Service

```bash
# Run data integrity checks
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -f /scripts/data-integrity-check.sql

# Apply any migrations newer than backup
cd src/Backend/VMS.API
dotnet ef database update

# Start application
kubectl patch deployment vms-api -p '{"spec":{"replicas":3}}'

# Remove maintenance mode
kubectl delete -f k8s/maintenance-mode.yaml

# Monitor application startup
kubectl logs -f deployment/vms-api

# Verify functionality
curl -f https://api.visitormanagement.com/health
```

### File Storage Recovery

**Scenario**: Lost visitor photos, documents, or badges

```bash
# Check S3 backup (if using AWS)
aws s3 ls s3://vms-backup-bucket/uploads/ --recursive --human-readable | tail -20

# Restore specific files
aws s3 sync s3://vms-backup-bucket/uploads/ /local/restore/path/ --dryrun

# If restore looks correct, remove --dryrun
aws s3 sync s3://vms-backup-bucket/uploads/ /app/uploads/

# Update database paths if necessary
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
UPDATE Visitors 
SET PhotoPath = REPLACE(PhotoPath, '/old/path/', '/new/path/') 
WHERE PhotoPath IS NOT NULL;"
```

---

## Common Issues and Troubleshooting

### Issue: High API Response Times

**Symptoms**: API responses > 2 seconds, user complaints about slow loading

#### Diagnosis

```bash
# 1. Check application performance metrics
curl -s https://api.visitormanagement.com/metrics | grep http_request_duration

# 2. Check database performance
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
SELECT 
    query,
    calls,
    total_time,
    mean_time,
    rows
FROM pg_stat_statements 
ORDER BY mean_time DESC 
LIMIT 10;"

# 3. Check Redis performance
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD info stats | grep instantaneous

# 4. Check system resources
kubectl top nodes
kubectl top pods -n vms-production
```

#### Resolution

```bash
# Option 1: Scale application
kubectl scale deployment vms-api --replicas=6

# Option 2: Clear cache if hit rate is low
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD flushdb

# Option 3: Restart application (if memory leak suspected)
kubectl rollout restart deployment/vms-api

# Option 4: Check for slow queries and add indexes
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_visits_tenant_status 
ON Visits(TenantId, Status, CheckInTime);"
```

### Issue: Failed Email Notifications

**Symptoms**: Host notifications not being received, email queue backing up

#### Diagnosis

```bash
# Check Hangfire dashboard
curl -u admin:$HANGFIRE_PASSWORD https://api.visitormanagement.com/hangfire/api/jobs/failed

# Check SMTP connectivity
telnet $EMAIL_SMTP_HOST $EMAIL_SMTP_PORT

# Check email service logs
kubectl logs -l app=vms-api | grep -i "email\|smtp"

# Check notification table for failed sends
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
SELECT 
    Status, 
    COUNT(*) as count,
    ErrorMessage
FROM Notifications 
WHERE CreatedAt >= CURRENT_DATE - INTERVAL '1 day'
GROUP BY Status, ErrorMessage;"
```

#### Resolution

```bash
# Option 1: Retry failed jobs
curl -X POST -u admin:$HANGFIRE_PASSWORD \
  "https://api.visitormanagement.com/hangfire/api/jobs/failed/requeue"

# Option 2: Check and update SMTP credentials
kubectl get secret vms-email-secret -o yaml

# Option 3: Switch to backup email provider (if configured)
kubectl patch configmap vms-config --patch '
data:
  EMAIL_SMTP_HOST: "backup-smtp.example.com"
  EMAIL_SMTP_PORT: "587"'

kubectl rollout restart deployment/vms-api
```

### Issue: Database Connection Pool Exhaustion

**Symptoms**: "Connection pool exhausted" errors, 503 responses

#### Diagnosis

```bash
# Check current connections
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT 
    datname,
    numbackends,
    xact_commit,
    xact_rollback,
    blks_read,
    blks_hit
FROM pg_stat_database 
WHERE datname = '$DB_NAME';"

# Check for stuck connections
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT 
    pid,
    state,
    query_start,
    state_change,
    query
FROM pg_stat_activity 
WHERE datname = '$DB_NAME' 
  AND state_change < now() - interval '10 minutes';"
```

#### Resolution

```bash
# Option 1: Kill stuck connections
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT pg_terminate_backend(pid) 
FROM pg_stat_activity 
WHERE datname = '$DB_NAME' 
  AND state = 'idle in transaction'
  AND state_change < now() - interval '10 minutes';"

# Option 2: Restart application to reset connection pool
kubectl rollout restart deployment/vms-api

# Option 3: Increase connection pool size (temporary)
kubectl patch configmap vms-config --patch '
data:
  DB_MAX_POOL_SIZE: "100"'

kubectl rollout restart deployment/vms-api
```

### Issue: Redis Memory Usage High

**Symptoms**: Redis memory > 85%, slow cache responses

#### Diagnosis and Resolution

```bash
# Check memory usage and key distribution
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD info memory
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --bigkeys

# Find keys with no expiration
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan | \
while read key; do 
    ttl=$(redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD ttl "$key")
    if [ "$ttl" = "-1" ]; then
        echo "Key with no expiration: $key"
    fi
done

# Set expiration on keys without TTL (be careful!)
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan --pattern "vms:session:*" | \
while read key; do
    redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD expire "$key" 86400
done

# Clear old cache entries if necessary
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan --pattern "vms:cache:*" | \
head -1000 | \
xargs redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD del
```

---

## Emergency Procedures

### Complete System Outage

**Scenario**: Entire system is down, users cannot access application

#### Immediate Response (First 15 minutes)

1. **Verify Outage Scope**
   ```bash
   # Check external monitoring
   curl -I https://api.visitormanagement.com/health
   
   # Check DNS resolution
   nslookup api.visitormanagement.com
   
   # Check from multiple locations
   # Use tools like downdetector.com or status page
   ```

2. **Check Infrastructure Status**
   ```bash
   # Check Kubernetes cluster
   kubectl get nodes
   kubectl get pods -n vms-production
   
   # Check load balancer
   kubectl get ingress -n vms-production
   
   # Check external dependencies
   # Database, Redis, CDN, etc.
   ```

3. **Enable Maintenance Mode**
   ```bash
   # Deploy maintenance page
   kubectl apply -f k8s/maintenance-mode.yaml
   
   # Update status page
   curl -X POST "https://api.statuspage.io/v1/pages/$PAGE_ID/incidents" \
     -H "Authorization: OAuth $API_KEY" \
     -d "incident[name]=System Maintenance" \
     -d "incident[status]=investigating"
   ```

#### Recovery Actions

1. **Database Issues**
   ```bash
   # Check database connectivity
   kubectl exec -it deployment/vms-api -- pg_isready -h $DB_HOST
   
   # Check database pods (if self-hosted)
   kubectl get pods -l app=postgresql
   kubectl logs -l app=postgresql --tail=100
   
   # Restart database if necessary
   kubectl rollout restart statefulset/postgresql
   ```

2. **Application Issues**
   ```bash
   # Check application logs
   kubectl logs deployment/vms-api --tail=100
   
   # Check resource usage
   kubectl describe deployment/vms-api
   
   # Restart application
   kubectl rollout restart deployment/vms-api
   
   # Scale if needed
   kubectl scale deployment/vms-api --replicas=6
   ```

3. **Network Issues**
   ```bash
   # Check ingress controller
   kubectl get pods -n ingress-nginx
   kubectl logs -n ingress-nginx deployment/ingress-nginx-controller
   
   # Check DNS
   kubectl get services -n vms-production
   kubectl describe ingress vms-api-ingress
   ```

### Security Incident Response

**Scenario**: Suspicious activity or security breach detected

#### Immediate Actions (First 30 minutes)

1. **Assess Threat Level**
   ```bash
   # Check security alerts
   kubectl logs -l app=vms-api | grep -i "unauthorized\|failed\|security"
   
   # Check for unusual traffic patterns
   kubectl logs -n ingress-nginx deployment/ingress-nginx-controller | \
   grep -E "40[0-9]|50[0-9]" | tail -100
   
   # Check database for unusual activity
   psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
   SELECT 
       COUNT(*) as failed_logins,
       CreatedBy,
       DATE_TRUNC('hour', CreatedAt) as hour
   FROM AuditLogs 
   WHERE Action = 'login_failed'
     AND CreatedAt >= NOW() - INTERVAL '1 hour'
   GROUP BY CreatedBy, DATE_TRUNC('hour', CreatedAt)
   ORDER BY failed_logins DESC;"
   ```

2. **Isolate if Necessary**
   ```bash
   # Block suspicious IP addresses
   kubectl apply -f - <<EOF
   apiVersion: networking.k8s.io/v1
   kind: NetworkPolicy
   metadata:
     name: block-suspicious-ips
   spec:
     podSelector:
       matchLabels:
         app: vms-api
     policyTypes:
     - Ingress
     ingress:
     - from: []
       except:
       - ipBlock:
           cidr: $SUSPICIOUS_IP/32
   EOF
   
   # Disable affected user accounts
   psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
   UPDATE AspNetUsers 
   SET LockoutEnd = NOW() + INTERVAL '24 hours'
   WHERE Email = '$SUSPICIOUS_EMAIL';"
   ```

3. **Preserve Evidence**
   ```bash
   # Collect logs
   kubectl logs deployment/vms-api --since=2h > security-incident-$(date +%Y%m%d-%H%M%S).log
   
   # Database audit export
   psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
   COPY (
     SELECT * FROM AuditLogs 
     WHERE CreatedAt >= NOW() - INTERVAL '24 hours'
   ) TO STDOUT WITH CSV HEADER" > audit-logs-$(date +%Y%m%d).csv
   ```

### Data Breach Response

**Scenario**: Potential unauthorized access to visitor data

#### Critical Steps

1. **Immediate Containment** (0-1 hour)
   ```bash
   # Rotate all secrets immediately
   kubectl delete secret vms-jwt-secret
   kubectl create secret generic vms-jwt-secret --from-literal=secret=$(openssl rand -base64 32)
   
   # Force logout all users
   redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan --pattern "vms:session:*" | \
   xargs redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD del
   
   # Enable enhanced logging
   kubectl patch configmap vms-config --patch '
   data:
     LOG_LEVEL: "Debug"
     ENABLE_REQUEST_LOGGING: "true"'
   ```

2. **Assessment** (1-4 hours)
   ```bash
   # Identify affected data
   psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
   SELECT 
       TenantId,
       COUNT(DISTINCT VisitorId) as affected_visitors,
       MIN(CreatedAt) as earliest_record,
       MAX(CreatedAt) as latest_record
   FROM Visits 
   WHERE CreatedAt BETWEEN '$INCIDENT_START' AND '$INCIDENT_END'
   GROUP BY TenantId;"
   
   # Check for data exports
   psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
   SELECT 
       UserId,
       Action,
       EntityType,
       CreatedAt,
       IpAddress
   FROM AuditLogs 
   WHERE Action LIKE '%export%' 
     AND CreatedAt >= '$INCIDENT_START'
   ORDER BY CreatedAt DESC;"
   ```

---

## Maintenance Tasks

### Weekly Maintenance

**Schedule**: Every Sunday 2 AM EST  
**Estimated Time**: 2 hours

#### Database Maintenance

```bash
#!/bin/bash
# weekly-db-maintenance.sh

echo "Starting weekly database maintenance..."

# Update table statistics
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "ANALYZE;"

# Reindex heavily used tables
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "REINDEX INDEX CONCURRENTLY idx_visits_tenant_checkin;"
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "REINDEX INDEX CONCURRENTLY idx_visitors_email;"

# Clean up old audit logs (keep 90 days)
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "
DELETE FROM AuditLogs 
WHERE CreatedAt < NOW() - INTERVAL '90 days';"

# Vacuum tables to reclaim space
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "VACUUM ANALYZE;"

echo "Database maintenance completed."
```

#### Application Maintenance

```bash
#!/bin/bash
# weekly-app-maintenance.sh

echo "Starting weekly application maintenance..."

# Clear old cache entries
redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD --scan --pattern "vms:temp:*" | \
xargs -r redis-cli -h $REDIS_HOST -p $REDIS_PORT -a $REDIS_PASSWORD del

# Clean up old uploaded files (older than 1 year)
find /app/uploads -type f -mtime +365 -delete

# Update application secrets rotation
kubectl rollout restart deployment/vms-api

# Check for container image updates
kubectl get pods -n vms-production -o jsonpath='{.items[*].spec.containers[*].image}'

echo "Application maintenance completed."
```

### Monthly Maintenance

**Schedule**: First Sunday of each month  
**Estimated Time**: 4 hours

```bash
#!/bin/bash
# monthly-maintenance.sh

# Security updates
echo "Checking for security updates..."
kubectl get nodes -o json | jq '.items[].status.nodeInfo'

# Certificate renewals
echo "Checking certificate expiration..."
kubectl get certificates -n vms-production

# Capacity planning review
echo "Generating capacity report..."
kubectl top nodes --use-protocol-buffers
kubectl top pods -n vms-production --sort-by=memory

# Backup verification
echo "Verifying backup integrity..."
LATEST_BACKUP=$(find /backup/postgresql/ -name "*.sql.gz" -mtime -7 | head -1)
if [ -n "$LATEST_BACKUP" ]; then
    # Test restore on test database
    gunzip -c "$LATEST_BACKUP" | psql -h $TEST_DB_HOST -U $DB_USER -d test_restore
    echo "✅ Backup verification completed"
else
    echo "❌ No recent backup found for verification"
fi
```

---

## Monitoring and Alerting

### Alert Response Procedures

#### High Error Rate Alert

**Trigger**: Error rate > 5% for 5 minutes  
**Response Time**: 15 minutes

```bash
# 1. Check application logs
kubectl logs deployment/vms-api --tail=100 | grep -i error

# 2. Check database connectivity
kubectl exec -it deployment/vms-api -- pg_isready -h $DB_HOST

# 3. Check recent deployments
kubectl rollout history deployment/vms-api

# 4. If deployment-related, rollback
kubectl rollout undo deployment/vms-api

# 5. Monitor recovery
watch -n 30 'curl -s https://api.visitormanagement.com/health'
```

#### Database Connection Alert

**Trigger**: Database connections > 80%  
**Response Time**: 10 minutes

```bash
# 1. Identify connection sources
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT 
    client_addr,
    COUNT(*) as connections,
    state
FROM pg_stat_activity 
WHERE datname = '$DB_NAME'
GROUP BY client_addr, state
ORDER BY connections DESC;"

# 2. Kill idle connections if necessary
psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT pg_terminate_backend(pid)
FROM pg_stat_activity 
WHERE datname = '$DB_NAME'
  AND state = 'idle'
  AND state_change < now() - interval '30 minutes';"

# 3. Scale application if needed
kubectl scale deployment vms-api --replicas=4
```

#### Disk Space Alert

**Trigger**: Disk usage > 85%  
**Response Time**: 30 minutes

```bash
# 1. Check disk usage
df -h

# 2. Clean up old logs
find /var/log -name "*.log" -mtime +30 -delete
find /tmp -type f -mtime +7 -delete

# 3. Clean up old database backups (keep last 30 days)
find /backup/postgresql -name "*.sql.gz" -mtime +30 -delete

# 4. Vacuum database to reclaim space
psql -h $DB_HOST -U $DB_USER -d $DB_NAME -c "VACUUM FULL;"

# 5. Consider scaling storage if needed
kubectl patch pvc vms-uploads-pvc -p '{"spec":{"resources":{"requests":{"storage":"200Gi"}}}}'
```

---

**Next**: [Known Issues](known-issues.md) | **Previous**: [Testing Strategy](testing-strategy.md)