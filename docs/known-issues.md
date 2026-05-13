# Known Issues

This document tracks current system limitations, known bugs, and temporary workarounds for the Security & Visitor Management System.

> **Accuracy note** (see [STATUS.md](STATUS.md)): Sections below may describe Kubernetes, Prometheus, or scale scenarios as **templates or forward-looking runbooks**. Your deployment may use single-node Docker Compose; verify each workaround applies to your environment before executing.

## Critical Issues

### 1. Database Connection Pool Exhaustion Under High Load

**Status**: 🔴 **Active**  
**Severity**: High  
**Affected Versions**: All versions  
**Date Reported**: 2026-04-15

#### Description
Under sustained high load (>1000 concurrent users), the PostgreSQL connection pool becomes exhausted, causing 503 errors and failed check-ins.

#### Impact
- Failed visitor check-ins during peak hours
- Admin dashboard becomes unresponsive
- Host notifications may be delayed

#### Root Cause
- Default connection pool size (50) insufficient for high concurrency
- Long-running queries not properly disposed
- Entity Framework context not being disposed correctly in some code paths

#### Symptoms
```
System.InvalidOperationException: Timeout expired. The timeout period elapsed prior to obtaining a connection from the pool.
```

#### Temporary Workaround
```bash
# Increase connection pool size temporarily
kubectl patch configmap vms-config --patch '
data:
  DB_MAX_POOL_SIZE: "200"
  DB_CONNECTION_TIMEOUT: "60"'

kubectl rollout restart deployment/vms-api
```

#### Permanent Fix (In Progress)
- [ ] Implement proper connection pool monitoring
- [ ] Refactor long-running operations to use async patterns
- [ ] Add connection pool health checks
- [ ] Implement circuit breaker pattern for database operations

---

### 2. QR Code Expiration Race Condition

**Status**: 🔴 **Active**  
**Severity**: Medium  
**Affected Versions**: v1.0.0 - v1.2.1  
**Date Reported**: 2026-04-22

#### Description
QR codes occasionally expire while visitor is in the middle of check-in process, causing confusion and requiring manual intervention.

#### Impact
- Visitors unable to complete check-in
- Increased reception desk workload
- Poor user experience

#### Root Cause
QR code expiration check doesn't account for grace period during active check-in flows.

#### Symptoms
```
{
  "error": "QR code has expired",
  "code": "EXPIRED_QR_CODE",
  "timestamp": "2026-05-12T14:30:00Z"
}
```

#### Temporary Workaround
```csharp
// Extended grace period for active check-ins
public bool IsQrCodeValid(string qrCode, DateTime checkInStartTime)
{
    var gracePeriod = TimeSpan.FromMinutes(15);
    return qrCode.ExpiresAt > DateTime.UtcNow.Subtract(gracePeriod);
}
```

#### Permanent Fix (Scheduled v1.3.0)
- [ ] Implement QR code extension for active sessions
- [ ] Add session-based QR code validation
- [ ] Improve expiration messaging in UI

---

## Medium Priority Issues

### 3. Email Notifications Delayed During Peak Hours

**Status**: 🟡 **Monitoring**  
**Severity**: Medium  
**Affected Versions**: All versions  
**Date Reported**: 2026-04-28

#### Description
Host notification emails experience delays of 5-15 minutes during peak visitor traffic hours (9 AM - 11 AM, 1 PM - 3 PM).

#### Impact
- Delayed host notifications
- Visitors waiting at reception
- Potential security gaps

#### Root Cause
- Hangfire background job queue processing bottleneck
- SMTP rate limiting from email provider
- Single-threaded email processing

#### Current Metrics
- Average delay during off-peak: <30 seconds
- Average delay during peak: 8-12 minutes
- Queue backlog during peak: 200-500 jobs

#### Temporary Workaround
```bash
# Scale Hangfire workers
kubectl scale deployment vms-api --replicas=6

# Monitor queue length
curl -u admin:$HANGFIRE_PASSWORD https://api.visitormanagement.com/hangfire/api/queues
```

#### Permanent Fix (Planned v1.4.0)
- [ ] Implement multi-threaded email processing
- [ ] Add priority queues for urgent notifications
- [ ] Implement backup email provider failover
- [ ] Add SMS notification fallback

---

### 4. Mobile Safari QR Scanner Performance

**Status**: 🟡 **Monitoring**  
**Severity**: Medium  
**Affected Versions**: Frontend v1.1.0+  
**Date Reported**: 2026-05-01

#### Description
QR code scanning on Mobile Safari (iOS 15-17) is significantly slower than other browsers, taking 5-10 seconds to recognize valid codes.

#### Impact
- Poor mobile user experience
- Increased check-in time
- User frustration with kiosk interface

#### Root Cause
- Safari's camera API implementation differences
- QR code library not optimized for Safari
- Frame rate limitations on iOS devices

#### Browser Compatibility
| Browser | Performance | Status |
|---------|-------------|---------|
| Chrome Mobile | ✅ Fast | Good |
| Samsung Internet | ✅ Fast | Good |
| Mobile Safari | ❌ Slow | Issue |
| Firefox Mobile | ✅ Fast | Good |

#### Temporary Workaround
Display manual entry option prominently for Safari users:
```typescript
const isSafari = /^((?!chrome|android).)*safari/i.test(navigator.userAgent);
if (isSafari) {
  showManualEntryOption();
}
```

#### Permanent Fix (Researching)
- [ ] Evaluate alternative QR scanning libraries
- [ ] Implement Safari-specific optimizations
- [ ] Add progressive enhancement for camera features

---

## Low Priority Issues

### 5. Dashboard Chart Rendering Delays

**Status**: 🟢 **Acknowledged**  
**Severity**: Low  
**Affected Versions**: Frontend v1.0.0+  
**Date Reported**: 2026-04-10

#### Description
Analytics charts on the admin dashboard take 3-5 seconds to render with large datasets (>10,000 visitors).

#### Impact
- Slower dashboard loading
- Minor UX degradation
- No functional impact

#### Root Cause
- Large dataset processing in browser
- Lack of data virtualization
- Inefficient chart rendering

#### Workaround
Implement data pagination and lazy loading:
```typescript
const useVisitorAnalytics = (dateRange: DateRange) => {
  return useInfiniteQuery({
    queryKey: ['analytics', dateRange],
    queryFn: ({ pageParam = 0 }) => 
      fetchAnalytics(dateRange, pageParam, 1000),
    getNextPageParam: (lastPage) => lastPage.nextCursor,
  });
};
```

#### Permanent Fix (Nice to Have)
- [ ] Implement chart data virtualization
- [ ] Add server-side aggregation for large datasets
- [ ] Optimize chart rendering performance

---

### 6. Audit Log Export Memory Usage

**Status**: 🟢 **Acknowledged**  
**Severity**: Low  
**Affected Versions**: All versions  
**Date Reported**: 2026-04-05

#### Description
Exporting large audit logs (>100k records) causes temporary memory spikes that may trigger auto-scaling.

#### Impact
- Temporary performance degradation during exports
- Unnecessary resource scaling
- Increased infrastructure costs

#### Root Cause
- In-memory processing of large datasets
- Lack of streaming export functionality

#### Current Limits
- Small exports (<10k records): No issues
- Medium exports (10k-50k): Minor delays
- Large exports (>50k): Memory spikes, auto-scaling triggers

#### Workaround
Implement batched processing:
```csharp
public async Task<Stream> ExportAuditLogsAsync(ExportRequest request)
{
    var batchSize = 5000;
    var stream = new MemoryStream();
    
    for (int offset = 0; ; offset += batchSize)
    {
        var batch = await GetAuditLogBatch(request, offset, batchSize);
        if (!batch.Any()) break;
        
        await WriteBatchToCsv(stream, batch);
        
        // Allow garbage collection
        GC.Collect();
    }
    
    return stream;
}
```

#### Permanent Fix (Future Enhancement)
- [ ] Implement streaming CSV export
- [ ] Add background job for large exports
- [ ] Email download links instead of direct download

---

## Resolved Issues (Recent)

### ✅ Fixed: Concurrent Visit Creation Race Condition

**Status**: ✅ **Resolved in v1.2.1**  
**Date Resolved**: 2026-04-30

#### Issue
Multiple simultaneous check-ins for the same visitor could create duplicate visit records.

#### Solution
```csharp
// Added database constraint and application-level locking
[Index(nameof(VisitorId), nameof(Status), IsUnique = true, 
       Filter = "Status IN ('Invited', 'PreRegistered', 'CheckedIn')")]
public class Visit : TenantEntity { ... }

// Application-level distributed lock
public async Task<Result<Visit>> CheckInAsync(CheckInCommand command)
{
    var lockKey = $"checkin:{command.VisitorId}";
    await using var lockHandle = await _distributedLock.AcquireAsync(lockKey);
    
    // Existing check-in logic...
}
```

---

### ✅ Fixed: Visitor Photo Upload Corruption

**Status**: ✅ **Resolved in v1.1.8**  
**Date Resolved**: 2026-04-18

#### Issue
Visitor photos occasionally corrupted during upload due to improper stream handling.

#### Solution
```csharp
public async Task<string> SaveVisitorPhotoAsync(Stream photoStream, string fileName)
{
    using var memoryStream = new MemoryStream();
    await photoStream.CopyToAsync(memoryStream);
    
    // Reset position before processing
    memoryStream.Position = 0;
    
    // Process and save...
}
```

---

## Workarounds and Mitigation Strategies

### General Performance Optimization

#### 1. Database Query Optimization

```sql
-- Add missing indexes for common queries
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_visits_checkin_tenant_date 
ON Visits(TenantId, CheckInTime DESC) 
WHERE Status = 'CheckedIn';

CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_notifications_recipient_unread 
ON Notifications(RecipientUserId, ReadAt) 
WHERE ReadAt IS NULL;
```

#### 2. Cache Warming Strategy

```bash
#!/bin/bash
# Pre-warm cache during low traffic periods
curl -s "https://api.visitormanagement.com/api/locations" > /dev/null
curl -s "https://api.visitormanagement.com/api/visitor-types" > /dev/null
curl -s "https://api.visitormanagement.com/api/dashboard/summary" > /dev/null

echo "Cache warming completed"
```

#### 3. Connection Pool Monitoring

```bash
#!/bin/bash
# Monitor connection pool usage
watch -n 30 'psql -h $DB_HOST -U $DB_USER -d postgres -c "
SELECT 
    datname,
    numbackends as active_connections,
    (SELECT setting::int FROM pg_settings WHERE name = \"max_connections\") as max_connections,
    ROUND(100.0 * numbackends / (SELECT setting::int FROM pg_settings WHERE name = \"max_connections\"), 2) as usage_percent
FROM pg_stat_database 
WHERE datname = \"'$DB_NAME'\";
"'
```

### Error Handling Improvements

#### 1. Circuit Breaker Pattern

```csharp
public class EmailService
{
    private readonly CircuitBreaker _circuitBreaker;
    
    public async Task<Result> SendNotificationAsync(Notification notification)
    {
        try
        {
            return await _circuitBreaker.ExecuteAsync(async () =>
            {
                // Email sending logic
                return await SendEmailAsync(notification);
            });
        }
        catch (CircuitBreakerOpenException)
        {
            // Fallback to SMS or in-app notification
            return await _fallbackNotificationService.SendAsync(notification);
        }
    }
}
```

#### 2. Graceful Degradation

```typescript
// Frontend graceful degradation
const VisitorCheckIn: React.FC = () => {
  const [qrScannerEnabled, setQrScannerEnabled] = useState(true);
  
  const handleQrScanError = useCallback(() => {
    console.warn('QR scanner unavailable, falling back to manual entry');
    setQrScannerEnabled(false);
  }, []);
  
  return (
    <div>
      {qrScannerEnabled ? (
        <QrScanner onError={handleQrScanError} />
      ) : (
        <ManualEntryForm />
      )}
    </div>
  );
};
```

---

## Issue Reporting Process

### For Development Team

1. **Create Issue in GitHub**
   - Use appropriate labels: `bug`, `performance`, `security`
   - Include reproduction steps
   - Add severity assessment

2. **Document in Known Issues**
   - Add entry to this document
   - Include workaround if available
   - Update status as investigation progresses

3. **Monitor and Track**
   - Regular status updates
   - Impact assessment updates
   - Resolution timeline estimates

### For Operations Team

1. **Immediate Assessment**
   - Determine severity and impact
   - Implement temporary workaround if available
   - Alert development team if critical

2. **Documentation**
   - Log in incident tracking system
   - Update runbooks if new workaround discovered
   - Share lessons learned with team

### Issue Priority Matrix

| Severity | User Impact | Business Impact | Response Time |
|----------|-------------|-----------------|---------------|
| **Critical** | System unusable | Revenue loss | 1 hour |
| **High** | Major functionality broken | Customer complaints | 4 hours |
| **Medium** | Minor functionality issues | Slight UX degradation | 24 hours |
| **Low** | Cosmetic or performance | No significant impact | 1 week |

---

## Monitoring and Prevention

### Automated Issue Detection

```yaml
# Prometheus alerting rules for known issues
groups:
- name: vms-known-issues
  rules:
  - alert: DatabaseConnectionPoolHigh
    expr: postgres_connection_pool_usage > 0.8
    for: 5m
    annotations:
      summary: "Database connection pool usage high"
      description: "Connection pool at {{ $value }}% - may lead to exhaustion"
      
  - alert: QrCodeExpirationErrors
    expr: rate(vms_qr_expiration_errors_total[5m]) > 0.1
    for: 2m
    annotations:
      summary: "High rate of QR code expiration errors"
      description: "{{ $value }} QR expiration errors per second"
      
  - alert: EmailQueueBacklog
    expr: hangfire_queue_length{queue="email"} > 100
    for: 10m
    annotations:
      summary: "Email notification queue backing up"
      description: "{{ $value }} emails queued for sending"
```

### Regular Health Audits

```bash
#!/bin/bash
# Weekly known issues audit script
echo "=== Known Issues Health Audit ==="
echo "Date: $(date)"
echo

# Check connection pool usage
echo "1. Database Connection Pool:"
psql -h $DB_HOST -U $DB_USER -d postgres -t -c "
SELECT ROUND(100.0 * numbackends / 
  (SELECT setting::int FROM pg_settings WHERE name = 'max_connections'), 2) 
FROM pg_stat_database WHERE datname = '$DB_NAME';"

# Check QR expiration error rate
echo "2. QR Code Expiration Errors (last 24h):"
curl -s "http://prometheus:9090/api/v1/query?query=sum(rate(vms_qr_expiration_errors_total[24h]))"

# Check email queue status
echo "3. Email Queue Length:"
curl -s -u admin:$HANGFIRE_PASSWORD "https://api.visitormanagement.com/hangfire/api/queues" | \
jq -r '.[] | select(.Name == "email") | .Length'

echo
echo "Audit completed."
```

---

**Next**: [Risks & Decisions](risks-decisions.md) | **Previous**: [Runbooks](runbooks.md)