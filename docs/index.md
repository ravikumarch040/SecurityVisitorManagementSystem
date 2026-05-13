# Security & Visitor Management System - Project Wiki

Welcome to the comprehensive documentation for the Security & Visitor Management System (VMS). This wiki contains all essential information needed to understand, develop, deploy, and maintain the system.

## Quick Navigation

### 🚀 Getting Started
- **[Onboarding Guide](onboarding.md)** - Set up your development environment and run the system locally
- **[Project Overview](project-overview.md)** - Goals, scope, and success criteria
- **[V1 requirements status](v1-requirements-status.md)** - FR traceability vs code (living document)
- **[Documentation STATUS](STATUS.md)** - Which docs are aspirational vs implemented
- **[Architecture](architecture.md)** - System design and technology stack

### 📋 Requirements & Design
- **[Requirements](requirements.md)** - Business, functional, and non-functional requirements
- **[Data Model](data-model.md)** - Core entities, relationships, and constraints
- **[API Reference](api-reference.md)** - REST endpoints and contracts

### 🔐 Security & Operations
- **[Security & Access](security-access.md)** - Authentication, authorization, and multi-tenancy
- **[Environments](environments.md)** - Development, staging, and production setup
- **[Deployment](deployment.md)** - How to deploy and CI/CD processes
- **[Configuration](configuration.md)** - Environment variables and secrets management

### 🧪 Testing & Quality
- **[Testing Strategy](testing-strategy.md)** - Test coverage and quality assurance
- **[Known Issues](known-issues.md)** - Current limitations and workarounds

### 🛠️ Operations & Maintenance
- **[Runbooks](runbooks.md)** - Critical procedures and troubleshooting
- **[Risks & Decisions](risks-decisions.md)** - Architecture decisions and risk assessment
- **[Ownership](ownership.md)** - Team responsibilities and contacts

## System Overview

The Security & Visitor Management System is a modern, cloud-native application designed to digitize and streamline visitor management processes. Built with .NET 8 and React, it provides:

- **Contactless Check-in**: QR code-based visitor registration
- **Real-time Notifications**: Instant host alerts via multiple channels
- **Digital Badges**: Automated badge generation and printing
- **Multi-tenant Architecture**: Support for multiple organizations
- **Comprehensive Analytics**: Visitor tracking and compliance reporting
- **Mobile Support**: Responsive design for tablets and mobile devices

## Technology Stack

| Component | Technology |
|-----------|------------|
| **Backend API** | .NET 8, ASP.NET Core, Clean Architecture |
| **Frontend** | React 18, TypeScript, Material-UI, Vite |
| **Database** | PostgreSQL 16 with Entity Framework Core |
| **Caching** | Redis 7 |
| **Background Jobs** | Hangfire with Redis storage |
| **Authentication** | ASP.NET Identity + JWT tokens |
| **Email** | SMTP via MailKit |
| **Infrastructure** | Docker, Docker Compose |

## Key Features

### Visitor Lifecycle Management
- Pre-registration via email invites or web portal
- Walk-in registration at kiosk or reception
- QR code generation for contactless check-in
- Automated check-out with overstay alerts
- Digital and physical badge printing

### Host & Administrative Features
- Real-time visitor notifications (email, SMS, in-app)
- Centralized dashboard with live visitor status
- Multi-location management for enterprise deployments
- Comprehensive reporting and audit logs
- Legal document management (NDAs, waivers)

### Security & Compliance
- Identity verification with photo capture
- Watchlist/blacklist management
- Role-based access control
- Audit trail for all actions
- GDPR compliance features

## Support & Maintenance

For technical issues or questions:
- Check the **[Known Issues](known-issues.md)** for common problems
- Refer to **[Runbooks](runbooks.md)** for operational procedures
- Contact the development team (see **[Ownership](ownership.md)**)

## Document Status

This wiki was last updated: **{{ current_date }}**

All documents are maintained by the development team and updated as the system evolves.

---

**Navigation**: [📋 Requirements](requirements.md) | [🏗️ Architecture](architecture.md) | [🚀 Getting Started](onboarding.md)