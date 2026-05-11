# API Reference

This document provides comprehensive documentation for the Security & Visitor Management System REST API. The API follows RESTful principles and uses JSON for data exchange.

## Base Information

- **Base URL**: `https://api.vms.local` (production) / `http://localhost:5000` (development)
- **API Version**: v1
- **Content Type**: `application/json`
- **Authentication**: JWT Bearer tokens
- **Documentation**: Interactive Swagger UI available at `/swagger`

## Authentication

### Authentication Flow

The API uses JWT (JSON Web Token) based authentication with refresh tokens.

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant Auth Service
    participant Database
    
    Client->>API: POST /api/auth/login
    API->>Auth Service: Validate credentials
    Auth Service->>Database: Query user & roles
    Auth Service->>API: Generate JWT tokens
    API->>Client: Access token + Refresh token
    
    Note over Client: Store tokens securely
    
    Client->>API: GET /api/visits (with Authorization header)
    API->>API: Validate JWT & extract claims
    API->>Client: Protected resource response
```

### Auth Endpoints

#### POST `/api/auth/login`
Authenticate user and receive access tokens.

**Request Body:**
```json
{
  "email": "admin@vms.local",
  "password": "Admin@123!"
}
```

**Response:** `200 OK`
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "def50200a1b2c3d4e5f6...",
  "expiresAt": "2026-05-12T10:07:00Z",
  "userId": "123e4567-e89b-12d3-a456-426614174000",
  "email": "admin@vms.local",
  "fullName": "John Doe",
  "roles": ["TenantAdmin"]
}
```

**Error Responses:**
- `400 Bad Request`: Invalid request format
- `401 Unauthorized`: Invalid credentials

#### POST `/api/auth/register`
Register new user account (tenant admin during signup).

**Request Body:**
```json
{
  "email": "admin@newcompany.com",
  "password": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe",
  "tenantName": "New Company Inc"
}
```

**Response:** `200 OK` - Same as login response

---

## Core Visitor Management APIs

### Visitor Invitations

#### POST `/api/visits/invite`
Create a visitor invitation (authenticated hosts).

**Authorization:** Required (Host role or above)

**Request Body:**
```json
{
  "visitorFirstName": "Jane",
  "visitorLastName": "Smith",
  "visitorEmail": "jane.smith@external.com",
  "visitorPhone": "+1-555-123-4567",
  "visitorCompany": "External Corp",
  "locationId": "123e4567-e89b-12d3-a456-426614174000",
  "visitorTypeId": "987fcdeb-51a2-43d5-b123-456789abcdef",
  "purpose": "Business meeting",
  "expectedArrival": "2026-05-12T14:00:00Z",
  "expectedDeparture": "2026-05-12T16:00:00Z"
}
```

**Response:** `200 OK`
```json
{
  "visitId": "456e7890-e89b-12d3-a456-426614174000",
  "invitationToken": "inv_abc123def456",
  "qrCode": "VMS_456e7890-e89b-12d3-a456-426614174000",
  "preRegistrationUrl": "https://vms.local/pre-register/inv_abc123def456",
  "message": "Invitation created successfully"
}
```

#### GET `/api/visits/invite/{token}`
Retrieve visit details by invitation token (public access).

**Authorization:** None required

**Response:** `200 OK`
```json
{
  "visitId": "456e7890-e89b-12d3-a456-426614174000",
  "visitor": {
    "firstName": "Jane",
    "lastName": "Smith",
    "email": "jane.smith@external.com",
    "company": "External Corp"
  },
  "host": {
    "fullName": "John Doe",
    "department": "Sales"
  },
  "location": {
    "name": "Main Office",
    "address": "123 Business St, City, State"
  },
  "purpose": "Business meeting",
  "expectedArrival": "2026-05-12T14:00:00Z",
  "status": "Invited"
}
```

### Pre-Registration

#### POST `/api/visits/pre-register/{token}`
Complete visitor pre-registration (public access).

**Authorization:** None required

**Request Body:**
```json
{
  "visitorPhone": "+1-555-123-4567",
  "visitorCompany": "Updated Company Name",
  "customFieldValues": {
    "emergencyContact": "John Smith +1-555-987-6543",
    "vehiclePlate": "ABC-123"
  }
}
```

**Response:** `200 OK`
```json
{
  "visitId": "456e7890-e89b-12d3-a456-426614174000",
  "qrCode": "VMS_456e7890-e89b-12d3-a456-426614174000",
  "status": "PreRegistered",
  "message": "Pre-registration completed successfully"
}
```

### Check-In/Check-Out (Kiosk APIs)

#### POST `/api/visits/kiosk/check-in/qr`
Check in visitor using QR code (kiosk access).

**Authorization:** None required

**Request Body:**
```json
{
  "qrContent": "VMS_456e7890-e89b-12d3-a456-426614174000",
  "entryPointId": "789e0123-e89b-12d3-a456-426614174000"
}
```

**Response:** `200 OK`
```json
{
  "visitId": "456e7890-e89b-12d3-a456-426614174000",
  "visitorName": "Jane Smith",
  "hostName": "John Doe",
  "badgeUrl": "/uploads/badges/badge_456e7890.png",
  "checkInTime": "2026-05-12T14:05:00Z",
  "message": "Check-in successful"
}
```

#### POST `/api/visits/kiosk/check-in/walk-in`
Walk-in visitor check-in (kiosk access).

**Authorization:** None required

**Request Body:**
```json
{
  "visitorFirstName": "Walk",
  "visitorLastName": "In",
  "visitorEmail": "walkin@example.com",
  "visitorPhone": "+1-555-000-0000",
  "visitorCompany": "Unscheduled Company",
  "locationId": "123e4567-e89b-12d3-a456-426614174000",
  "visitorTypeId": "987fcdeb-51a2-43d5-b123-456789abcdef",
  "entryPointId": "789e0123-e89b-12d3-a456-426614174000",
  "hostUserId": "host-user-id-456",
  "purpose": "Urgent meeting"
}
```

#### POST `/api/visits/kiosk/check-out`
Check out visitor (kiosk or staff access).

**Authorization:** None required

**Request Body:**
```json
{
  "visitId": "456e7890-e89b-12d3-a456-426614174000"
}
```

**Response:** `200 OK`
```json
{
  "visitId": "456e7890-e89b-12d3-a456-426614174000",
  "checkOutTime": "2026-05-12T16:15:00Z",
  "visitDuration": "2h 10m",
  "message": "Check-out successful"
}
```

### Visitor Management

#### GET `/api/visits/current`
Get current on-site visitors (authenticated staff).

**Authorization:** Required (Receptionist role or above)

**Query Parameters:**
- `locationId` (optional): Filter by specific location

**Response:** `200 OK`
```json
{
  "visitors": [
    {
      "visitId": "456e7890-e89b-12d3-a456-426614174000",
      "visitor": {
        "fullName": "Jane Smith",
        "company": "External Corp",
        "photoUrl": "/uploads/photos/jane_smith.jpg"
      },
      "host": {
        "fullName": "John Doe",
        "department": "Sales"
      },
      "checkInTime": "2026-05-12T14:05:00Z",
      "duration": "2h 5m",
      "location": "Main Office",
      "purpose": "Business meeting",
      "status": "CheckedIn"
    }
  ],
  "totalCount": 1,
  "lastUpdated": "2026-05-12T16:10:00Z"
}
```

#### GET `/api/visits/{id}/qr`
Generate QR code image for a visit.

**Authorization:** Required

**Response:** `200 OK` (image/png binary data)

#### POST `/api/visits/{id}/photo`
Upload visitor photo.

**Authorization:** Required

**Request:** Multipart form data with photo file

**Response:** `200 OK`
```json
{
  "photoUrl": "/uploads/photos/visitor_456e7890.jpg"
}
```

---

## Dashboard and Analytics

### Dashboard Summary

#### GET `/api/dashboard/summary`
Get dashboard summary statistics.

**Authorization:** Required

**Response:** `200 OK`
```json
{
  "currentVisitors": 15,
  "todayCheckIns": 47,
  "expectedArrivals": 12,
  "overdueCheckouts": 2,
  "locations": [
    {
      "locationId": "123e4567-e89b-12d3-a456-426614174000",
      "locationName": "Main Office",
      "currentVisitors": 8,
      "todayCheckIns": 23
    }
  ],
  "recentAlerts": [
    {
      "alertId": "alert-123",
      "type": "WatchlistHit",
      "severity": "High",
      "message": "Visitor matched watchlist entry",
      "timestamp": "2026-05-12T15:30:00Z"
    }
  ],
  "lastUpdated": "2026-05-12T16:10:00Z"
}
```

---

## Tenant and Location Management

### Locations

#### GET `/api/locations`
Get tenant locations.

**Authorization:** Required

**Response:** `200 OK`
```json
{
  "locations": [
    {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "name": "Main Office",
      "address": "123 Business St",
      "city": "Business City",
      "state": "BC",
      "country": "USA",
      "timeZone": "America/New_York",
      "isActive": true,
      "entryPointsCount": 3,
      "visitorTypesCount": 5
    }
  ]
}
```

#### POST `/api/locations`
Create new location.

**Authorization:** Required (TenantAdmin role)

**Request Body:**
```json
{
  "name": "Branch Office",
  "address": "456 Branch Ave",
  "city": "Branch City", 
  "state": "BC",
  "country": "USA",
  "timeZone": "America/New_York",
  "phoneNumber": "+1-555-BRANCH"
}
```

### Visitor Types

#### GET `/api/visitor-types`
Get visitor types for a location.

**Query Parameters:**
- `locationId`: Required location filter

**Response:** `200 OK`
```json
{
  "visitorTypes": [
    {
      "id": "987fcdeb-51a2-43d5-b123-456789abcdef",
      "name": "Guest",
      "description": "General business visitors",
      "isActive": true,
      "sortOrder": 1,
      "workflowSteps": [
        {
          "stepType": "PhotoCapture",
          "name": "Take Photo",
          "isRequired": true
        }
      ]
    }
  ]
}
```

---

## Security Features

### Watchlist Management

#### GET `/api/security/watchlist`
Get watchlist entries.

**Authorization:** Required (Security role)

**Response:** `200 OK`
```json
{
  "entries": [
    {
      "id": "watch-123",
      "fullName": "John Blocked",
      "email": "blocked@example.com", 
      "reason": "Security violation",
      "isBlocked": true,
      "isActive": true,
      "addedBy": "security-admin",
      "createdAt": "2026-05-01T09:00:00Z"
    }
  ]
}
```

#### POST `/api/security/watchlist`
Add watchlist entry.

**Authorization:** Required (Security role)

**Request Body:**
```json
{
  "fullName": "Suspicious Person",
  "email": "suspicious@example.com",
  "phone": "+1-555-BAD-GUY",
  "reason": "Previous security incident",
  "notes": "Banned from premises until further notice",
  "isBlocked": true
}
```

### Security Alerts

#### GET `/api/security/alerts`
Get security alerts.

**Authorization:** Required (Security role)

**Query Parameters:**
- `severity`: Filter by severity (Low, Medium, High, Critical)
- `isResolved`: Filter by resolution status
- `limit`: Result limit (default: 50)

---

## Notifications and Communication

### Notifications

#### GET `/api/notifications`
Get user notifications.

**Authorization:** Required

**Response:** `200 OK`
```json
{
  "notifications": [
    {
      "id": "notif-123",
      "subject": "Visitor Arrival",
      "body": "Jane Smith has arrived for your 2:00 PM meeting",
      "channel": "Email",
      "status": "Delivered",
      "sentAt": "2026-05-12T14:05:00Z",
      "readAt": null,
      "visit": {
        "visitId": "456e7890-e89b-12d3-a456-426614174000",
        "visitorName": "Jane Smith"
      }
    }
  ],
  "unreadCount": 3
}
```

#### POST `/api/notifications/broadcast`
Send broadcast message to on-site visitors.

**Authorization:** Required (Security role)

**Request Body:**
```json
{
  "subject": "Emergency Alert",
  "message": "Please proceed to the nearest exit immediately",
  "locationId": "123e4567-e89b-12d3-a456-426614174000",
  "channel": "InApp"
}
```

---

## Integration and Webhooks

### Webhooks

#### GET `/api/webhooks`
Get webhook subscriptions.

**Authorization:** Required (TenantAdmin role)

#### POST `/api/webhooks`
Create webhook subscription.

**Request Body:**
```json
{
  "url": "https://your-api.com/vms-webhooks",
  "events": ["visitor.checkedin", "visitor.checkedout", "security.alert"],
  "secret": "your-webhook-secret",
  "isActive": true
}
```

### Webhook Events

The system sends webhooks for key events:

#### Visitor Check-In Event
```json
{
  "eventType": "visitor.checkedin",
  "timestamp": "2026-05-12T14:05:00Z",
  "tenantId": "123e4567-e89b-12d3-a456-426614174000",
  "data": {
    "visitId": "456e7890-e89b-12d3-a456-426614174000",
    "visitor": {
      "fullName": "Jane Smith",
      "company": "External Corp"
    },
    "location": {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "name": "Main Office"
    },
    "host": {
      "fullName": "John Doe",
      "email": "john.doe@company.com"
    },
    "checkInTime": "2026-05-12T14:05:00Z"
  }
}
```

---

## Error Handling

### Standard Error Response Format

All API errors follow a consistent format:

```json
{
  "error": "Detailed error message",
  "code": "ERROR_CODE",
  "timestamp": "2026-05-12T16:10:00Z",
  "path": "/api/visits/invite"
}
```

### Common HTTP Status Codes

| Code | Description | When Used |
|------|-------------|-----------|
| `200` | OK | Successful request |
| `201` | Created | Resource created successfully |
| `400` | Bad Request | Invalid request data or format |
| `401` | Unauthorized | Invalid or missing authentication |
| `403` | Forbidden | Insufficient permissions |
| `404` | Not Found | Resource does not exist |
| `409` | Conflict | Business rule violation (e.g., duplicate email) |
| `422` | Unprocessable Entity | Validation errors |
| `429` | Too Many Requests | Rate limit exceeded |
| `500` | Internal Server Error | Unexpected server error |

### Validation Errors

For validation failures, detailed field-level errors are provided:

```json
{
  "error": "Validation failed",
  "code": "VALIDATION_ERROR",
  "errors": {
    "visitorEmail": ["Invalid email format"],
    "expectedArrival": ["Date must be in the future"],
    "locationId": ["Location not found"]
  }
}
```

---

## Rate Limiting

- **Authenticated requests**: 1000 requests per hour per user
- **Kiosk endpoints**: 100 requests per hour per IP
- **Webhook endpoints**: 10 requests per second

Rate limit headers are included in responses:
```
X-RateLimit-Limit: 1000
X-RateLimit-Remaining: 999
X-RateLimit-Reset: 1683909600
```

---

## Data Models Summary

### Key DTOs

#### VisitDto
```json
{
  "id": "456e7890-e89b-12d3-a456-426614174000",
  "visitor": {
    "fullName": "Jane Smith",
    "email": "jane@example.com",
    "company": "External Corp"
  },
  "host": {
    "fullName": "John Doe",
    "department": "Sales"
  },
  "location": {
    "name": "Main Office"
  },
  "status": "CheckedIn",
  "purpose": "Business meeting",
  "checkInTime": "2026-05-12T14:05:00Z",
  "expectedDeparture": "2026-05-12T16:00:00Z",
  "qrCode": "VMS_456e7890-e89b-12d3-a456-426614174000"
}
```

#### UserDto
```json
{
  "id": "user-123",
  "email": "john.doe@company.com",
  "fullName": "John Doe",
  "department": "Sales",
  "roles": ["Host"],
  "isActive": true
}
```

---

**Next**: [Security & Access](security-access.md) | **Previous**: [Data Model](data-model.md)