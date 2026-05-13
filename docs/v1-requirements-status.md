# V1 Requirements Freeze — Implementation Status

**Last updated**: Implementation pass (production-readiness plan).  
**Owner column**: T = Team / backlog owner (set at sprint planning).

This table maps [requirements.md](requirements.md) FR IDs to **current code status**. Status values: **Built** | **Partial** | **Missing** | **Planned** (in backlog).

## Functional requirements

| FR ID | Requirement (summary) | Status | Notes |
|-------|----------------------|--------|-------|
| FR-001 | Multi-tenant isolation | Partial | JWT tenant claim + filters; explicit runtime tenant filter fix applied; cross-tenant tests added |
| FR-002 | Multi-location per tenant | Built | Locations CRUD + seed |
| FR-003 | Multiple entry points per location | Partial | `EntryPoint` entity; seed/integration coverage |
| FR-004 | Tenant branding | Partial | Theme tokens + settings UI stub; logo storage TBD |
| FR-005 | RBAC | Partial | Identity roles; `[Authorize(Roles=...)]` on controllers; policy expansion ongoing |
| FR-006 | User provisioning UI/import | Partial | Users CRUD API; CSV/SCIM Partial/stub |
| FR-007 | SSO SAML/OIDC | Partial | OIDC + SAML stub endpoints / config model |
| FR-008 | Data isolation | Partial | See FR-001; integration tests |
| FR-009 | Visitor types | Built | API + UI |
| FR-010 | Custom fields & workflows | Partial | Entities + API; conditional flows Partial |
| FR-011 | Conditional workflows | Missing | Backlog |
| FR-012 | Required documentation per type | Partial | Compliance APIs |
| FR-013 | Host invitations | Built | Invite flow |
| FR-014 | Invitation email | Partial | Queued email job |
| FR-015 | Pre-registration | Built | API + visitor portal route |
| FR-016 | QR for pre-registered | Built | HMAC QR |
| FR-017 | Recurring invitations | Missing | Backlog |
| FR-018 | Kiosk branded UI | Partial | `/kiosk/*` routes + styling |
| FR-019 | QR / walk-in check-in | Built | + watchlist hook |
| FR-020 | Visitor photo | Partial | API + kiosk capture |
| FR-021 | Gov ID scanning | Partial | Upload + placeholder provider |
| FR-022 | Receptionist workflows | Partial | Admin UI |
| FR-023 | Approval workflows | Missing | Backlog |
| FR-024 | Check-out | Built | |
| FR-025 | Auto check-out | Partial | Hangfire job |
| FR-026 | Overstay alerts | Partial | Hangfire job |
| FR-027 | Audit trail | Partial | `IAuditService` wired via domain events |
| FR-028 | Physical badge print | Partial | CUPS/ZPL stub + admin stub |
| FR-029 | Digital badge | Partial | QR PNG + layout stub |
| FR-030 | ACS integration | Partial | `IAccessControlIntegration` stub implementation |
| FR-031 | Revoke access on complete | Partial | Stub hooks on checkout |
| FR-032 | Watchlist management | Built | API + UI |
| FR-033 | Watchlist check on check-in | Built | |
| FR-034 | Security alerts | Built | |
| FR-035 | Configurable alert responses | Partial | Policy JSON on tenant |
| FR-036–039 | Notifications | Partial | Dispatcher + templates |
| FR-040 | Real-time dashboard | Partial | API + dashboard UI |
| FR-041 | Historical visitor log | Built | |
| FR-042 | Standard reports | Built | |
| FR-043 | Scheduled reports | Partial | Hangfire |
| FR-044 | Multi-location analytics | Built | |
| FR-045–047 | Compliance | Partial | APIs + flows |
| FR-048 | Evacuation roll-call | Built | API + UI |
| FR-049 | Calendar integration | Partial | M365/Google stubs + ICS |
| FR-050 | Slack/Teams | Partial | Webhook adapters |
| FR-051 | REST API | Built | Swagger |
| FR-052 | Webhooks | Partial | Dispatch + retry queue |

## Non-functional

Tracked in CI (coverage gate, security scans) and [test-plan.md](test-plan.md).

## Sign-off

Product owner: _________________  Date: _________

Tech lead: _________________  Date: _________
