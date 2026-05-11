# Data Model

This document describes the comprehensive data model for the Security & Visitor Management System, including core entities, relationships, and key constraints.

## Overview

The VMS data model is designed around a **multi-tenant architecture** with strong data isolation. All tenant-specific entities inherit from `TenantEntity`, which includes a `TenantId` field to ensure data separation. The model supports complex visitor workflows, configurable business rules, and comprehensive audit trails.

## Core Entity Relationships

```mermaid
erDiagram
    Tenant ||--o{ Location : owns
    Tenant ||--o{ AppUser : contains
    Location ||--o{ VisitorType : defines
    Location ||--o{ EntryPoint : has
    AppUser ||--o{ Visit : hosts
    Visitor ||--o{ Visit : makes
    Visit ||--o{ VisitDocument : includes
    Visit ||--o{ VisitLog : generates
    VisitorType ||--o{ WorkflowStep : configured_with
    VisitorType ||--o{ CustomField : has
    Location ||--o{ WatchlistEntry : manages
    Visit ||--o{ Notification : triggers
    
    Tenant {
        guid Id PK
        string Name
        string Subdomain
        string LogoUrl
        bool IsActive
    }
    
    Location {
        guid Id PK
        guid TenantId FK
        string Name
        string Address
        string TimeZone
        bool IsActive
    }
    
    Visitor {
        guid Id PK
        guid TenantId FK
        string FirstName
        string LastName
        string Email
        string Phone
        string Company
    }
    
    Visit {
        guid Id PK
        guid TenantId FK
        guid VisitorId FK
        guid LocationId FK
        string HostUserId FK
        VisitStatus Status
        datetime CheckInTime
        datetime CheckOutTime
        string QrCode
    }
    
    AppUser {
        string Id PK
        guid TenantId FK
        string FirstName
        string LastName
        string Email
        string Department
    }
```

## Entity Details

### 1. Multi-Tenancy Foundation

#### Tenant (Aggregate Root)
**Purpose**: Root entity for multi-tenant data isolation and branding

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `Id` | `Guid` | Primary key | Required, unique |
| `Name` | `string` | Organization name | Required, max 200 chars |
| `Subdomain` | `string?` | Custom subdomain | Optional, unique if provided |
| `LogoUrl` | `string?` | Brand logo URL | Optional |
| `PrimaryColor` | `string?` | Brand primary color (hex) | Optional, format: #RRGGBB |
| `SecondaryColor` | `string?` | Brand secondary color (hex) | Optional, format: #RRGGBB |
| `BackgroundImageUrl` | `string?` | Kiosk background image | Optional |
| `IsActive` | `bool` | Tenant status | Default: true |

**Relationships**:
- One-to-many with `Location`
- One-to-many with `AppUser`

#### AppUser (Identity-based Entity)
**Purpose**: Extends ASP.NET Identity for tenant-aware user management

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `Id` | `string` | Primary key (Identity) | Required, unique |
| `TenantId` | `Guid?` | Tenant association | Nullable for system admins |
| `FirstName` | `string` | User's first name | Required, max 100 chars |
| `LastName` | `string` | User's last name | Required, max 100 chars |
| `Department` | `string?` | Employee department | Optional, max 100 chars |
| `JobTitle` | `string?` | Employee job title | Optional, max 100 chars |
| `IsActive` | `bool` | User account status | Default: true |

**Inherited from IdentityUser**: `Email`, `PhoneNumber`, `UserName`, etc.

**Roles**: SystemAdmin, TenantAdmin, Receptionist, Security, Host

### 2. Location and Configuration

#### Location (Tenant Entity)
**Purpose**: Physical sites where visitor management occurs

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `Name` | `string` | Location name | Required, max 200 chars |
| `Address` | `string?` | Street address | Optional, max 500 chars |
| `City` | `string?` | City | Optional, max 100 chars |
| `State` | `string?` | State/Province | Optional, max 100 chars |
| `Country` | `string?` | Country | Optional, max 100 chars |
| `ZipCode` | `string?` | Postal code | Optional, max 20 chars |
| `PhoneNumber` | `string?` | Location phone | Optional, max 50 chars |
| `TimeZone` | `string?` | IANA time zone | Optional, default: UTC |
| `DefaultLanguage` | `string?` | Default UI language | Default: "en" |
| `AutoCheckoutTime` | `TimeOnly?` | Automatic checkout time | Optional |
| `IsActive` | `bool` | Location status | Default: true |

**Relationships**:
- Many-to-one with `Tenant`
- One-to-many with `EntryPoint`
- One-to-many with `VisitorType`

#### EntryPoint (Tenant Entity)
**Purpose**: Physical entry points (kiosks, reception desks) within locations

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `LocationId` | `Guid` | Parent location | Required FK |
| `Name` | `string` | Entry point name | Required, max 100 chars |
| `Description` | `string?` | Entry point description | Optional, max 500 chars |
| `IsKiosk` | `bool` | Is self-service kiosk | Default: false |
| `IsActive` | `bool` | Entry point status | Default: true |

### 3. Visitor Management

#### Visitor (Tenant Entity)
**Purpose**: Visitor personal information and identity

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `FirstName` | `string` | Visitor's first name | Required, max 100 chars |
| `LastName` | `string` | Visitor's last name | Required, max 100 chars |
| `Email` | `string?` | Visitor's email | Optional, valid email format |
| `Phone` | `string?` | Visitor's phone | Optional, max 50 chars |
| `Company` | `string?` | Visitor's company | Optional, max 200 chars |
| `PhotoPath` | `string?` | Path to visitor photo | Optional |
| `IdDocumentPath` | `string?` | Path to ID document scan | Optional |
| `IdNumber` | `string?` | Government ID number | Optional, max 50 chars |

**Computed Properties**:
- `FullName`: Concatenation of `FirstName` and `LastName`

**Relationships**:
- One-to-many with `Visit`

#### Visit (Tenant Entity - Aggregate Root)
**Purpose**: Central entity representing a visitor's interaction with a location

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `VisitorId` | `Guid` | Associated visitor | Required FK |
| `LocationId` | `Guid` | Visit location | Required FK |
| `EntryPointId` | `Guid?` | Entry point used | Optional FK |
| `VisitorTypeId` | `Guid` | Type of visit | Required FK |
| `HostUserId` | `string?` | Host employee | Optional FK |
| `Status` | `VisitStatus` | Current visit status | Required enum |
| `Purpose` | `string?` | Visit purpose | Optional, max 500 chars |
| `ExpectedArrival` | `DateTime?` | Expected arrival time | Optional |
| `ExpectedDeparture` | `DateTime?` | Expected departure time | Optional |
| `CheckInTime` | `DateTime?` | Actual check-in time | Set when status = CheckedIn |
| `CheckOutTime` | `DateTime?` | Actual check-out time | Set when status = CheckedOut |
| `QrCode` | `string?` | Unique QR code | Generated, unique |
| `BadgePath` | `string?` | Path to generated badge | Optional |
| `Notes` | `string?` | Additional notes | Optional, max 1000 chars |
| `InvitationToken` | `string?` | Pre-registration token | Generated, unique |
| `IsPreRegistered` | `bool` | Pre-registration status | Default: false |
| `CustomFieldValues` | `string?` | JSON of custom field values | Optional JSON |

**Visit Status Enum**:
- `Invited`: Host has sent invitation
- `PreRegistered`: Visitor completed pre-registration
- `CheckedIn`: Visitor is on-site
- `CheckedOut`: Visit completed normally
- `Cancelled`: Visit was cancelled
- `Denied`: Visit was denied (security)
- `Overstayed`: Visitor exceeded expected duration

**Relationships**:
- Many-to-one with `Visitor`, `Location`, `VisitorType`, `AppUser` (Host)
- One-to-many with `VisitDocument`, `VisitLog`, `Notification`

#### VisitorType (Tenant Entity)
**Purpose**: Configurable visitor categories with custom workflows

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `LocationId` | `Guid` | Parent location | Required FK |
| `Name` | `string` | Type name (e.g., "Guest", "Contractor") | Required, max 100 chars |
| `Description` | `string?` | Type description | Optional, max 500 chars |
| `IsActive` | `bool` | Type status | Default: true |
| `SortOrder` | `int` | Display order | Default: 0 |

**Relationships**:
- Many-to-one with `Location`
- One-to-many with `WorkflowStep`, `CustomField`

### 4. Security and Compliance

#### WatchlistEntry (Tenant Entity)
**Purpose**: Security watchlist for visitor screening

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `FullName` | `string` | Person's full name | Required, max 200 chars |
| `Email` | `string?` | Email address | Optional |
| `Phone` | `string?` | Phone number | Optional |
| `IdNumber` | `string?` | Government ID number | Optional |
| `Company` | `string?` | Company name | Optional |
| `Reason` | `string` | Watchlist reason | Required, max 500 chars |
| `Notes` | `string?` | Additional notes | Optional, max 1000 chars |
| `IsBlocked` | `bool` | Block entry if matched | Default: true |
| `IsActive` | `bool` | Entry is active | Default: true |
| `ExpiresAt` | `DateTime?` | Entry expiration | Optional |
| `AddedBy` | `string?` | User who added entry | Optional FK |

#### SecurityAlert (Tenant Entity)
**Purpose**: Security incidents and alerts

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `AlertType` | `AlertType` | Type of alert | Required enum |
| `Severity` | `AlertSeverity` | Alert severity level | Required enum |
| `Title` | `string` | Alert title | Required, max 200 chars |
| `Description` | `string` | Alert description | Required, max 1000 chars |
| `VisitorId` | `Guid?` | Associated visitor | Optional FK |
| `VisitId` | `Guid?` | Associated visit | Optional FK |
| `LocationId` | `Guid` | Alert location | Required FK |
| `IsResolved` | `bool` | Resolution status | Default: false |
| `ResolvedAt` | `DateTime?` | Resolution timestamp | Optional |
| `ResolvedBy` | `string?` | User who resolved | Optional FK |

### 5. Workflow and Configuration

#### WorkflowStep (Tenant Entity)
**Purpose**: Configurable steps in visitor check-in process

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `VisitorTypeId` | `Guid` | Associated visitor type | Required FK |
| `StepType` | `WorkflowStepType` | Type of step | Required enum |
| `Name` | `string` | Step name | Required, max 100 chars |
| `Description` | `string?` | Step description | Optional |
| `IsRequired` | `bool` | Step is mandatory | Default: true |
| `SortOrder` | `int` | Step sequence | Required |
| `Configuration` | `string?` | JSON configuration | Optional |

**Workflow Step Types**:
- `PhotoCapture`: Take visitor photo
- `IdScan`: Scan government ID
- `DocumentSigning`: Sign legal documents
- `Questionnaire`: Complete forms
- `HostApproval`: Require host approval
- `CustomField`: Collect custom data

#### CustomField (Tenant Entity)
**Purpose**: User-defined fields for visitor types

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `VisitorTypeId` | `Guid` | Associated visitor type | Required FK |
| `Name` | `string` | Field name | Required, max 100 chars |
| `Label` | `string` | Display label | Required, max 200 chars |
| `FieldType` | `CustomFieldType` | Data type | Required enum |
| `IsRequired` | `bool` | Field is mandatory | Default: false |
| `SortOrder` | `int` | Display order | Default: 0 |
| `Options` | `string?` | JSON options for select fields | Optional |
| `ValidationRules` | `string?` | JSON validation rules | Optional |

### 6. Communications and Notifications

#### Notification (Tenant Entity)
**Purpose**: System notifications and communication log

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `RecipientUserId` | `string` | Notification recipient | Required FK |
| `VisitId` | `Guid?` | Associated visit | Optional FK |
| `Channel` | `NotificationChannel` | Delivery channel | Required enum |
| `Status` | `NotificationStatus` | Delivery status | Required enum |
| `Subject` | `string` | Notification subject | Required, max 200 chars |
| `Body` | `string` | Notification content | Required, max 2000 chars |
| `SentAt` | `DateTime?` | Send timestamp | Set when sent |
| `ReadAt` | `DateTime?` | Read timestamp | Optional |
| `RetryCount` | `int` | Retry attempts | Default: 0 |
| `ErrorMessage` | `string?` | Delivery error | Optional |

**Notification Channels**: Email, SMS, InApp, Slack, Teams, Push

**Notification Status**: Pending, Sent, Delivered, Failed, Read

#### NotificationTemplate (Tenant Entity)
**Purpose**: Reusable notification templates

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `Name` | `string` | Template name | Required, max 100 chars |
| `Channel` | `NotificationChannel` | Target channel | Required |
| `Subject` | `string` | Subject template | Required, max 200 chars |
| `Body` | `string` | Body template (supports variables) | Required |
| `IsSystem` | `bool` | System-defined template | Default: false |
| `IsActive` | `bool` | Template is active | Default: true |

### 7. Audit and Compliance

#### AuditLog (Tenant Entity)
**Purpose**: Immutable audit trail for all system actions

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `UserId` | `string?` | User performing action | Optional FK |
| `Action` | `string` | Action performed | Required, max 100 chars |
| `EntityType` | `string` | Entity type affected | Required, max 100 chars |
| `EntityId` | `string` | Entity ID affected | Required, max 100 chars |
| `OldValues` | `string?` | JSON of old values | Optional |
| `NewValues` | `string?` | JSON of new values | Optional |
| `IpAddress` | `string?` | Client IP address | Optional |
| `UserAgent` | `string?` | Client user agent | Optional |
| `Timestamp` | `DateTime` | Action timestamp | Required, UTC |

#### VisitLog (Tenant Entity)
**Purpose**: Detailed visitor activity log

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `VisitId` | `Guid` | Associated visit | Required FK |
| `Action` | `string` | Visitor action | Required, max 100 chars |
| `Details` | `string?` | Action details | Optional, max 500 chars |
| `PerformedBy` | `string?` | User who performed action | Optional FK |
| `Timestamp` | `DateTime` | Action timestamp | Required, UTC |

### 8. Document Management

#### LegalDocument (Tenant Entity)
**Purpose**: Legal documents for visitor compliance

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `Name` | `string` | Document name | Required, max 200 chars |
| `Content` | `string` | Document content (HTML/text) | Required |
| `Version` | `int` | Document version | Default: 1 |
| `IsRequired` | `bool` | Document is mandatory | Default: false |
| `IsActive` | `bool` | Document is active | Default: true |
| `VisitorTypes` | `string?` | JSON array of applicable visitor type IDs | Optional |

#### VisitDocument (Tenant Entity)
**Purpose**: Documents signed/uploaded during visits

| Field | Type | Description | Constraints |
|-------|------|-------------|-------------|
| `VisitId` | `Guid` | Associated visit | Required FK |
| `DocumentId` | `Guid?` | Legal document template | Optional FK |
| `DocumentType` | `string` | Document type | Required, max 100 chars |
| `FileName` | `string` | Original file name | Required, max 255 chars |
| `FilePath` | `string` | Storage path | Required |
| `ContentType` | `string` | MIME type | Required |
| `FileSize` | `long` | File size in bytes | Required |
| `IsSigned` | `bool` | Document has signature | Default: false |
| `SignedAt` | `DateTime?` | Signature timestamp | Optional |

## Key Constraints and Business Rules

### Multi-Tenancy Data Isolation

1. **Tenant Separation**: All tenant entities MUST include `TenantId` and queries MUST filter by tenant
2. **Cross-Tenant Access**: System admins can access multiple tenants; all others restricted to their tenant
3. **Data Integrity**: Foreign keys MUST respect tenant boundaries (no cross-tenant references)

### Visitor Lifecycle Rules

1. **Visit Status Transitions**: 
   - `Invited` → `PreRegistered` → `CheckedIn` → `CheckedOut`
   - `Invited` → `CheckedIn` → `CheckedOut` (walk-ins)
   - Any status → `Cancelled` or `Denied`

2. **QR Code Uniqueness**: Each visit MUST have a unique QR code for identification

3. **Check-in Requirements**: 
   - Visitor photo MUST be captured during first check-in
   - Watchlist check MUST be performed before allowing check-in
   - Required workflow steps MUST be completed

### Security and Compliance

1. **Audit Trail**: ALL CRUD operations on sensitive entities MUST be logged
2. **Data Retention**: Visitor data subject to configurable retention policies
3. **Watchlist Matching**: Multiple criteria matching (name, email, phone, ID number)
4. **Access Control**: Role-based permissions enforced at entity level

### Performance Considerations

1. **Indexing Strategy**:
   ```sql
   -- Critical indexes for multi-tenant queries
   INDEX IX_TenantEntity_TenantId ON [TenantEntities] (TenantId)
   INDEX IX_Visit_Status_CheckIn ON Visits (TenantId, Status, CheckInTime)
   INDEX IX_Visitor_Email ON Visitors (TenantId, Email)
   INDEX IX_WatchlistEntry_Identifiers ON WatchlistEntries (TenantId, FullName, Email, Phone, IdNumber)
   ```

2. **Query Patterns**:
   - Always include `TenantId` in WHERE clauses
   - Use composite indexes for common filter combinations
   - Implement soft deletes for audit requirements

3. **Caching Strategy**:
   - Cache tenant configuration data (locations, visitor types)
   - Cache notification templates and workflow steps
   - Use Redis for session data and temporary tokens

---

**Next**: [API Reference](api-reference.md) | **Previous**: [Requirements](requirements.md)