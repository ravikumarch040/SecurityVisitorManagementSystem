# Security & Access Control

This document details the comprehensive security model, authentication mechanisms, authorization patterns, and multi-tenant access controls implemented in the VMS.

## Security Architecture Overview

The Security & Visitor Management System implements a **defense-in-depth** approach with multiple security layers:

```mermaid
graph TB
    subgraph ExternalLayer[External Layer]
        HTTPS[HTTPS/TLS 1.3]
        FIREWALL[Network Firewall]
        WAF[Web Application Firewall]
    end
    
    subgraph ApplicationLayer[Application Layer]
        AUTH[JWT Authentication]
        RBAC[Role-Based Authorization]
        TENANT[Multi-Tenant Isolation]
    end
    
    subgraph DataLayer[Data Layer] 
        ENCRYPT[Data Encryption at Rest]
        BACKUP[Encrypted Backups]
        AUDIT[Audit Logging]
    end
    
    subgraph ComplianceLayer[Compliance Layer]
        GDPR[GDPR Controls]
        RETENTION[Data Retention]
        PRIVACY[Privacy Controls]
    end
    
    ExternalLayer --> ApplicationLayer
    ApplicationLayer --> DataLayer
    DataLayer --> ComplianceLayer
```

## Authentication Model

### JWT-Based Authentication

The system uses **JSON Web Tokens (JWT)** with refresh tokens for secure, stateless authentication.

#### Token Structure

```json
{
  "header": {
    "alg": "HS256",
    "typ": "JWT"
  },
  "payload": {
    "sub": "user-id-123",
    "email": "user@company.com",
    "tenantId": "tenant-456", 
    "roles": ["TenantAdmin", "Host"],
    "iat": 1683909600,
    "exp": 1683913200,
    "iss": "VMS",
    "aud": "VMS-Client"
  }
}
```

#### Authentication Flow

```mermaid
sequenceDiagram
    participant U as User
    participant FE as Frontend
    participant API as API Gateway
    participant AUTH as Auth Service
    participant DB as Database
    participant REDIS as Redis Cache
    
    U->>FE: Login (email, password)
    FE->>API: POST /auth/login
    API->>AUTH: Validate credentials
    AUTH->>DB: Query user & verify password
    AUTH->>AUTH: Generate access & refresh tokens
    AUTH->>REDIS: Store refresh token (7 days TTL)
    AUTH->>API: Return tokens + user profile
    API->>FE: JWT tokens + user data
    
    Note over FE: Store access token (memory/secure storage)
    Note over FE: Store refresh token (httpOnly cookie)
    
    FE->>API: API call with Authorization header
    API->>API: Validate JWT signature & expiry
    API->>API: Extract user claims (userId, tenantId, roles)
    API->>FE: Protected resource response
    
    Note over API: When access token expires
    FE->>API: POST /auth/refresh (with refresh token)
    API->>REDIS: Validate refresh token
    API->>AUTH: Generate new access token
    API->>FE: New access token
```

#### Token Security Features

| Feature | Implementation | Purpose |
|---------|---------------|---------|
| **Access Token TTL** | 15 minutes | Short-lived for security |
| **Refresh Token TTL** | 7 days | Longer session without re-login |
| **Token Rotation** | New refresh token on each use | Prevent token replay attacks |
| **Secure Storage** | httpOnly cookies for refresh tokens | XSS protection |
| **CSRF Protection** | SameSite cookie attributes | Cross-site request forgery prevention |
| **Token Revocation** | Redis blacklist for compromised tokens | Immediate security response |

### Multi-Factor Authentication (MFA)

#### Implementation Status
- **Current**: Username/password authentication
- **Planned**: TOTP (Time-based One-Time Password) for admin roles
- **Future**: SMS and email-based 2FA options

#### MFA Enforcement Rules

| Role | MFA Requirement | Implementation |
|------|----------------|----------------|
| **SystemAdmin** | Mandatory | TOTP required |
| **TenantAdmin** | Mandatory | TOTP required |  
| **Security** | Recommended | Optional TOTP |
| **Receptionist** | Optional | Policy-based |
| **Host** | Optional | Tenant configurable |

## Authorization Model

### Role-Based Access Control (RBAC)

The system implements a hierarchical RBAC model with five primary roles:

```mermaid
graph TB
    SYSADMIN[System Admin<br/>Global system management]
    TENANTADMIN[Tenant Admin<br/>Organization management]
    SECURITY[Security Officer<br/>Watchlist & alerts]
    RECEPTIONIST[Receptionist<br/>Daily operations]
    HOST[Host<br/>Visitor invitations]
    
    SYSADMIN --> TENANTADMIN
    TENANTADMIN --> SECURITY
    TENANTADMIN --> RECEPTIONIST
    RECEPTIONIST --> HOST
```

#### Role Definitions and Permissions

##### System Admin (Global)
**Scope**: Cross-tenant system administration

| Permission Category | Allowed Actions |
|-------------------|-----------------|
| **Tenant Management** | Create, update, disable tenants; view all tenant data |
| **User Management** | Manage users across all tenants; assign roles |
| **System Configuration** | Configure global settings, integrations, security policies |
| **Monitoring** | Access system-wide logs, analytics, performance metrics |
| **Data Management** | Export data, manage retention policies, audit logs |

##### Tenant Admin (Tenant-Scoped)
**Scope**: Full control within assigned tenant

| Permission Category | Allowed Actions |
|-------------------|-----------------|
| **Location Management** | Create, update, delete locations; configure entry points |
| **User Management** | Invite users, assign roles (except SystemAdmin) |
| **Configuration** | Visitor types, workflows, branding, notification templates |
| **Security** | Manage watchlists, view security alerts, access audit logs |
| **Reporting** | Generate all reports, export data, analytics dashboard |
| **Integration** | Configure webhooks, SSO, external service integrations |

##### Security Officer (Tenant-Scoped)
**Scope**: Security operations and incident management

| Permission Category | Allowed Actions |
|-------------------|-----------------|
| **Watchlist Management** | Create, update, delete watchlist entries |
| **Security Alerts** | View, investigate, resolve security incidents |
| **Visitor Oversight** | Override check-in decisions, emergency check-out |
| **Audit Review** | Access visitor logs, security events, compliance reports |
| **Emergency Response** | Initiate evacuation procedures, broadcast alerts |

##### Receptionist (Location-Scoped)
**Scope**: Daily visitor management operations

| Permission Category | Allowed Actions |
|-------------------|-----------------|
| **Visitor Management** | Manual check-in/out, edit visitor details, print badges |
| **Dashboard Access** | View current visitors, expected arrivals, basic analytics |
| **Host Support** | Assist with visitor issues, contact hosts, update visits |
| **Basic Reporting** | Generate daily visitor logs, occupancy reports |

##### Host (Self-Service)
**Scope**: Personal visitor invitations only

| Permission Category | Allowed Actions |
|-------------------|-----------------|
| **Invitations** | Create visitor invitations, send pre-registration links |
| **Visit Management** | View own hosted visits, check-out own visitors |
| **Notifications** | Receive visitor arrival alerts, respond to requests |
| **Profile** | Update personal information, notification preferences |

### Permission Matrix

| Action | System Admin | Tenant Admin | Security | Receptionist | Host |
|--------|-------------|-------------|----------|-------------|------|
| **Create tenant** | ✅ | ❌ | ❌ | ❌ | ❌ |
| **Manage locations** | ✅ | ✅ | ❌ | ❌ | ❌ |
| **Add watchlist entry** | ✅ | ✅ | ✅ | ❌ | ❌ |
| **Manual check-in** | ✅ | ✅ | ✅ | ✅ | ❌ |
| **Create invitation** | ✅ | ✅ | ✅ | ✅ | ✅ |
| **View all visitors** | ✅ | ✅ | ✅ | ✅ | ❌ |
| **Export data** | ✅ | ✅ | ❌ | ❌ | ❌ |
| **Configure webhooks** | ✅ | ✅ | ❌ | ❌ | ❌ |

## Multi-Tenant Security Model

### Data Isolation Strategy

#### Database-Level Isolation

```mermaid
erDiagram
    Tenant ||--o{ TenantEntity : owns
    TenantEntity {
        guid Id PK
        guid TenantId FK "ALWAYS REQUIRED"
        datetime CreatedAt
        string CreatedBy
    }
    
    Visit ||--|| Tenant : "belongs to"
    Visitor ||--|| Tenant : "belongs to"
    Location ||--|| Tenant : "belongs to"
```

**Implementation Rules:**
1. **Mandatory TenantId**: All tenant-scoped entities MUST include TenantId field
2. **Query Filtering**: ALL queries MUST include WHERE TenantId = @currentTenantId
3. **Foreign Key Constraints**: Cross-tenant references are forbidden at DB level
4. **Audit Compliance**: All operations log tenant context for audit trails

#### Application-Level Enforcement

```csharp
// Example: Automatic tenant filtering in repository pattern
public class TenantRepository<T> where T : TenantEntity
{
    public async Task<List<T>> GetAllAsync()
    {
        var tenantId = _currentUserService.TenantId;
        return await _context.Set<T>()
            .Where(e => e.TenantId == tenantId)
            .ToListAsync();
    }
}
```

#### Multi-Tenant Query Patterns

```sql
-- ✅ CORRECT: Tenant-safe query
SELECT * FROM Visitors 
WHERE TenantId = @currentTenantId 
  AND Email = @email;

-- ❌ INCORRECT: Missing tenant filter
SELECT * FROM Visitors 
WHERE Email = @email;

-- ✅ CORRECT: Cross-entity join with tenant safety
SELECT v.*, l.Name as LocationName
FROM Visits v
JOIN Locations l ON v.LocationId = l.Id 
WHERE v.TenantId = @currentTenantId 
  AND l.TenantId = @currentTenantId;
```

### Tenant Context Management

#### Request Context Flow

```mermaid
sequenceDiagram
    participant Client
    participant Middleware
    participant Controller
    participant Service
    participant Repository
    participant Database
    
    Client->>Middleware: Request with JWT
    Middleware->>Middleware: Extract tenantId from JWT
    Middleware->>Controller: Request + tenant context
    Controller->>Service: Business logic call
    Service->>Repository: Data operation
    Repository->>Repository: Add tenantId filter
    Repository->>Database: Tenant-safe query
    Database->>Repository: Filtered results
    Repository->>Service: Tenant data only
    Service->>Controller: Business result
    Controller->>Client: Response
```

#### Current User Service Implementation

```csharp
public interface ICurrentUserService
{
    string? UserId { get; }
    Guid? TenantId { get; }
    IEnumerable<string> Roles { get; }
    bool IsSystemAdmin { get; }
    bool HasRole(string role);
}
```

## Access Control Implementation

### Authorization Attributes

#### Role-Based Authorization

```csharp
[Authorize(Roles = "TenantAdmin,Security")]
public async Task<IActionResult> GetWatchlist() { ... }

[Authorize(Roles = "SystemAdmin")]
public async Task<IActionResult> CreateTenant() { ... }
```

#### Custom Authorization Policies

```csharp
// Policy-based authorization for complex scenarios
[Authorize(Policy = "CanManageVisitors")]
public async Task<IActionResult> ManualCheckIn() { ... }

// Policy definition
services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageVisitors", policy =>
        policy.RequireRole("TenantAdmin", "Security", "Receptionist"));
        
    options.AddPolicy("TenantDataAccess", policy =>
        policy.Requirements.Add(new TenantAccessRequirement()));
});
```

#### Resource-Based Authorization

```csharp
// Example: Host can only manage their own invitations
public async Task<IActionResult> UpdateInvitation(Guid id)
{
    var visit = await _visitRepository.GetByIdAsync(id);
    if (visit.HostUserId != _currentUser.UserId && !_currentUser.HasRole("TenantAdmin"))
    {
        return Forbid();
    }
    // ... update logic
}
```

### API Security Patterns

#### Controller Base Class

```csharp
[ApiController]
[Authorize] // Default: all endpoints require authentication
public abstract class TenantControllerBase : ControllerBase
{
    protected Guid TenantId => _currentUser.TenantId ?? throw new UnauthorizedAccessException();
    protected string UserId => _currentUser.UserId ?? throw new UnauthorizedAccessException();
    
    protected IActionResult TenantForbid() => Forbid("Access denied for current tenant");
}
```

#### Public Endpoint Security

```csharp
[AllowAnonymous] // Explicitly allow public access
[HttpPost("kiosk/check-in")]
[RateLimit(100, PerHour)] // Rate limiting for public endpoints
public async Task<IActionResult> KioskCheckIn([FromBody] QrCheckInRequest request)
{
    // Additional security: validate kiosk location
    var entryPoint = await _entryPointService.ValidateAsync(request.EntryPointId);
    if (!entryPoint.IsActive)
        return BadRequest("Entry point not available");
        
    // ... check-in logic
}
```

## Data Security

### Encryption Standards

#### Data at Rest
- **Database**: PostgreSQL with TDE (Transparent Data Encryption)
- **File Storage**: AES-256 encryption for uploaded files
- **Backups**: Encrypted backup files with separate key management
- **Configuration**: Sensitive config values encrypted with Azure Key Vault/HashiCorp Vault

#### Data in Transit
- **API Communication**: TLS 1.3 minimum, perfect forward secrecy
- **Internal Services**: mTLS for service-to-service communication
- **Database Connections**: SSL/TLS enforced with certificate validation
- **File Uploads**: Encrypted multipart uploads

#### Personal Data Protection

```csharp
// Example: PII encryption for GDPR compliance
public class VisitorRepository
{
    public async Task<Visitor> CreateAsync(Visitor visitor)
    {
        // Encrypt sensitive fields before storage
        visitor.Email = await _encryptionService.EncryptAsync(visitor.Email);
        visitor.Phone = await _encryptionService.EncryptAsync(visitor.Phone);
        visitor.IdNumber = await _encryptionService.EncryptAsync(visitor.IdNumber);
        
        return await _context.Visitors.AddAsync(visitor);
    }
}
```

### Audit Logging

#### Comprehensive Activity Tracking

All security-sensitive operations are logged with immutable audit trails:

| Event Category | Logged Actions | Retention Period |
|---------------|---------------|------------------|
| **Authentication** | Login, logout, MFA events, failed attempts | 1 year |
| **Authorization** | Role changes, permission grants/revokes | 3 years |
| **Data Access** | Visitor PII views, exports, deletions | 7 years |
| **Security Events** | Watchlist hits, alerts, incident responses | Indefinite |
| **Configuration** | System config changes, integrations | 3 years |

#### Audit Log Schema

```json
{
  "id": "audit-123e4567-e89b-12d3-a456-426614174000",
  "timestamp": "2026-05-12T14:05:00Z",
  "tenantId": "tenant-456", 
  "userId": "user-789",
  "userEmail": "admin@company.com",
  "action": "visitor.pii_accessed",
  "entityType": "Visitor",
  "entityId": "visitor-abc123",
  "oldValues": null,
  "newValues": {"email": "***encrypted***"},
  "ipAddress": "192.168.1.100",
  "userAgent": "Mozilla/5.0...",
  "severity": "Medium",
  "riskScore": 3,
  "metadata": {
    "dataCategory": "PII",
    "legalBasis": "legitimate_interest"
  }
}
```

## GDPR and Privacy Compliance

### Data Protection Controls

#### Right to Access
```csharp
[HttpGet("privacy/data-export")]
[Authorize(Policy = "DataSubjectRights")]
public async Task<IActionResult> ExportPersonalData(string email)
{
    var personalData = await _privacyService.ExportPersonalDataAsync(email);
    return File(personalData, "application/json", "personal-data.json");
}
```

#### Right to Erasure
```csharp
[HttpDelete("privacy/forget/{visitorId}")]
[Authorize(Roles = "TenantAdmin")]
public async Task<IActionResult> ForgetVisitor(Guid visitorId)
{
    await _privacyService.AnonymizeVisitorAsync(visitorId);
    return Ok(new { message = "Visitor data anonymized successfully" });
}
```

#### Data Retention Policies

| Data Type | Retention Period | Auto-Deletion | Legal Basis |
|-----------|-----------------|---------------|-------------|
| **Visitor Photos** | 30 days | Yes | Legitimate interest |
| **Visit Records** | 2 years | Configurable | Legal obligation |
| **Audit Logs** | 7 years | No | Legal obligation |
| **ID Documents** | 24 hours | Yes | Consent |
| **Signed NDAs** | 5 years | No | Contract performance |

### Privacy by Design Features

1. **Data Minimization**: Collect only necessary visitor information
2. **Consent Management**: Clear opt-in/opt-out for non-essential data
3. **Anonymization**: Automatic PII scrambling after retention period
4. **Access Controls**: Role-based access to personal data
5. **Breach Notification**: Automated GDPR breach reporting workflows

## Security Monitoring and Incident Response

### Real-Time Security Monitoring

#### Automated Threat Detection

```mermaid
graph TB
    subgraph Monitoring[Security Monitoring]
        SIEM[SIEM Platform]
        ALERTS[Alert System]
        METRICS[Security Metrics]
    end
    
    subgraph Threats[Threat Detection]
        BRUTE[Brute Force Detection]
        ANOMALY[Behavioral Anomalies]
        INJECTION[Injection Attempts]
        WATCHLIST[Watchlist Violations]
    end
    
    subgraph Response[Incident Response]
        AUTO[Automated Response]
        NOTIFY[Security Team Notification]
        MANUAL[Manual Investigation]
    end
    
    SIEM --> ALERTS
    ALERTS --> AUTO
    ALERTS --> NOTIFY
    NOTIFY --> MANUAL
```

#### Security Metrics Dashboard

| Metric | Threshold | Action |
|--------|-----------|--------|
| **Failed Login Rate** | >10 per minute per IP | Auto-block IP for 15 minutes |
| **Watchlist Hits** | Any match | Immediate security alert |
| **Admin Role Changes** | Any change | Email notification to all admins |
| **Data Export Volume** | >1000 records | Require additional approval |
| **API Error Rate** | >5% | Scale infrastructure, investigate |

### Incident Response Procedures

#### Security Alert Classifications

| Severity | Examples | Response Time | Actions |
|----------|----------|---------------|---------|
| **Critical** | Data breach, system compromise | Immediate | Auto-lock system, call security team |
| **High** | Watchlist hit, privilege escalation | 15 minutes | Security alert, supervisor notification |
| **Medium** | Failed MFA, suspicious API usage | 1 hour | Log review, user notification |
| **Low** | Password reset, configuration change | 24 hours | Audit log entry, weekly review |

#### Automated Response Actions

```csharp
public class SecurityIncidentHandler
{
    public async Task HandleWatchlistHitAsync(VisitorWatchlistEvent evt)
    {
        // 1. Immediate actions
        await _visitService.DenyEntryAsync(evt.VisitId);
        await _securityAlertService.CreateAlertAsync(AlertSeverity.High, evt);
        
        // 2. Notifications
        await _notificationService.NotifySecurityTeamAsync(evt);
        await _notificationService.NotifyReceptionAsync(evt.LocationId);
        
        // 3. Logging and compliance
        await _auditService.LogSecurityEventAsync(evt);
    }
}
```

---

## Security Configuration and Best Practices

### Development Security Guidelines

#### Secure Coding Standards
1. **Input Validation**: All user inputs validated and sanitized
2. **Output Encoding**: HTML, JavaScript, and SQL injection prevention
3. **Error Handling**: No sensitive information in error messages
4. **Dependency Management**: Regular security updates, vulnerability scanning
5. **Secret Management**: No hardcoded secrets, use secure key stores

#### Security Testing Requirements
1. **Static Analysis**: SonarQube security rules enforcement
2. **Dependency Scanning**: Automated vulnerability checks in CI/CD
3. **Penetration Testing**: Annual third-party security assessment
4. **Code Review**: Security-focused peer reviews for critical changes

### Production Security Checklist

#### Infrastructure Security
- [ ] TLS 1.3 configured with strong cipher suites
- [ ] WAF rules configured for common attack patterns
- [ ] Network segmentation between tiers
- [ ] Database access restricted to application tier
- [ ] Regular security patches applied
- [ ] Monitoring and alerting configured

#### Application Security
- [ ] JWT signing keys rotated quarterly
- [ ] Rate limiting enabled on all public endpoints
- [ ] CORS policies configured restrictively
- [ ] File upload restrictions and virus scanning
- [ ] SQL injection prevention through parameterized queries
- [ ] XSS protection via Content Security Policy

#### Data Security
- [ ] Database encryption enabled (TDE)
- [ ] Backup encryption configured
- [ ] PII encryption for sensitive fields
- [ ] Data retention policies implemented
- [ ] Audit logging enabled and protected

---

**Next**: [Environments](environments.md) | **Previous**: [API Reference](api-reference.md)