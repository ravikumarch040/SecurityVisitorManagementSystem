# VMS Master Test Plan

This document directs automated and manual QA for the Security Visitor Management System. Detailed step-driven cases live under [test-cases/](test-cases/) and are referenced by **TC-{AREA}-{NN}** identifiers.

---

## Test basis summary

Requirements are anchored in:

- `docs/requirements.md` (**FR-001**–**FR-052**, NFR performance/scalability/availability/security/usability/compliance/integration/technical)
- `docs/architecture.md`, `docs/api-reference.md`, `docs/data-model.md`
- Implemented code paths in **ASP.NET Core 8** (`VMS.API`), **MediatR** application layer (`~58` handlers across 12 feature areas), **EF Core / PostgreSQL**, **Redis** (Hangfire + cache), **MailKit SMTP**, QR generation (**QRCoder**), file storage, webhooks dispatch.

The **thin React frontend** currently implements **login**, **register**, routed **dashboard shell**, and **auth guards** only; remaining routes render “Coming soon” placeholders (tracked in [`test-cases/fe-out-of-scope.md`](test-cases/fe-out-of-scope.md)).

---

## Modules and components

| Layer | Areas |
|--------|--------|
| **Backend** | Auth & Identity • Visits lifecycle • Locations & tenants • Users & RBAC • Visitor types & workflow steps • Security (watchlist, alerts, evacuation) • Compliance (questionnaires, legal docs) • Notifications (templates, escalation, broadcast, user feed) • Deliveries • Reports • Dashboard aggregates • Admin (audit log, retention, export/import config) • Webhooks / integrations |
| **Infrastructure** | `AppDbContext` + Postgres mappers; `QrCodeService`; `TokenService` (JWT); `EmailService` (MailKit); `FileStorageService`; `WebhookDispatchService`; `AuditService` (registered); Redis / Hangfire |
| **Frontend** | `/login`, `/register`, `/` dashboard layout, Axios + Zustand auth, router guards |

---

## Key user journeys (to be automated where noted)

1. **Invite → Pre-register → QR check-in → check-out** (API + kiosk anonymous paths; QR validation and watchlist scenarios).
2. **Walk-in check-in** (anonymous kiosk; documents `tenant_id == Guid.Empty` when JWT has no tenant).
3. **Watchlist**: create entry → check-in triggers match → security alert surfaced.
4. **Broadcast notifications** + user notification queries.
5. **Admin retention / audit read** / **location config export-import** (handlers + API).
6. **Webhook subscriptions** CRUD + dispatch behavior (infra unit; dispatch not wired from handlers—gap).
7. **Frontend**: login/register, guarded routes, corrupted token → 401 clears session and redirects.

---

## External dependencies

| Dependency | Usage |
|---------------|--------|
| **PostgreSQL** | Primary store; tenancy via `TenantEntity` / global filters |
| **Redis** | Hangfire backing + distributed cache bindings |
| **SMTP (MailKit)** | Transactional mail (invite and related flows) |
| **QRCoder** | Visit QR content + PNG |
| **Filesystem / IFileStorageService** | Visitor photos etc. |
| **HttpClient** | Webhook delivery (infra) |
| Twilio / SSO / SAML | Documented roadmap; largely **gap** vs code |

---

## Risks, ambiguities, assumptions

| Topic | Observation |
|---------|--------------|
| **Kiosk anonymous tenant** | `WalkInCheckIn` uses `_currentUser.TenantId ?? Guid.Empty` (`VisitsController`). Anonymous callers persist visits under **`Guid.Empty`** tenant until multi-tenant resolution is redesigned. Integration tests **assert current behavior**. |
| **FluentValidation** | Pipeline (`ValidationBehavior`) exists; **`AbstractValidator<>` implementations are absent**—documented request validation in API docs is largely **not enforced** at runtime. Cases in [`test-cases/xc-validation-contract.md`](test-cases/xc-validation-contract.md) distinguish *documented* vs *actual*. |
| **`IWebhookDispatchService` / `IAuditService`** | Registered in DI; **not invoked** from handlers today—coverage is “registry + infra unit” until product wires events. |
| **Global exception handling** | No unified ProblemDetails/global handler; **`ValidationException` / failures** often surface as **500** depending on ASP.NET defaults. Cases in [`test-cases/xc-error-handling.md`](test-cases/xc-error-handling.md). |
| **`OnModelCreating` + scoped `ITenantContext`** | Global query filters are built once per context construction; **`TenantId`** changes inside a single DbContext lifetime can desync filters—risk for tests using shared context; mitigate with fresh contexts/factories per test. |
| **Refresh tokens** | `RefreshTokenRequest` DTO exists; **no refresh endpoint**—gap (`docs/requirements.md` vs API). |
| **Health readiness** | `Program.cs` maps **`GET /health`** returning JSON; **`/health/ready`** called out in product docs **is not implemented**—integration asserts `/health`; `/health/ready` marked **manual / gap**. |
| **`EmailService` concreteness** | Uses **`new SmtpClient()`**; production **unit-level** mocking is impractical without refactor. **`IEmailService` fake** (`FakeEmailService`) used in **`WebApplicationFactory` integration setup**; **`EmailService` production-type** assertions documented as **skipped in unit** with reason (see Coverage Summary). |

---

## Requirement traceability matrix (FR/NFR → TC-ID files)

Functional requirements map to suites under [`docs/test-cases/`](test-cases/). Each FR row lists representative **TC-** prefixes whose full definitions appear in linked files.

| Req | Representative TC coverage (primary files) | Layer emphasis |
|-----|---------------------------------------------|----------------|
| FR-001 | TC-TNT-*, TC-XC-ISOL-*, TC-AUTHREG-* | Unit + API |
| FR-002 | TC-LOC-*, TC-WF-* | Unit + API |
| FR-003 | TC-LOC-*, TC-VST-KIOSK-* | API |
| FR-004 | TC-TNT-*, TC-FE-* (branding FE partial) | API + Manual |
| FR-005 | TC-USER-RBAC-*, TC-AUTH-* | Unit + API |
| FR-006 | TC-USER-* (UI import/dir sync gaps) | API + Manual |
| FR-007 | SSO gap — TC-GAP-* in `integrations-stub.md` | Manual-only |
| FR-008 | TC-XC-ISOL-*, TC-XC-AUTHZ-* | API |
| FR-009 | TC-VT-* | Unit + API |
| FR-010 | TC-VT-*, TC-WF-* | Unit + API |
| FR-011 | TC-WF-* (conditional — partial) | Unit + Manual |
| FR-012 | TC-COMP-Q*, TC-VT-* | API |
| FR-013 | TC-VIS-INV-* | Unit + API |
| FR-014 | TC-VIS-INV-*, TC-INFRA-EMAIL-* | Unit (mock/fake patterns) + API |
| FR-015 | TC-VIS-PRE-* | Unit + API |
| FR-016 | TC-VIS-QR-*, TC-INFRA-QR-* | Unit + API |
| FR-017 | recurring invite gap — `integrations-stub.md` TC-GAP | Manual |
| FR-018 | TC-FE-* kiosk UI out-of-scope; TC-VIS-KIOSK-* API | API + Gap |
| FR-019 | TC-VIS-WALK*, TC-VIS-QR-* | Unit + API |
| FR-020 | TC-VIS-PHOTO-* | Unit + API |
| FR-021 | Govt ID scanning gap — `integrations-stub.md` | Manual |
| FR-022 | Receptionist workflows — TC-USER-RBAC-*, TC-VIS-* | API |
| FR-023 | Approval workflow partial — TC-SEC-*, TC-VIS-ST-* | Mixed |
| FR-024 | TC-VIS-CO-* | Unit + API |
| FR-025 | Auto-checkout gap — TC-ADMIN-* / GAP rows | Manual |
| FR-026 | Overstay alerts gap — TC-SEC-ALERT-* partial | Manual |
| FR-027 | TC-ADMIN-AUDIT-*, TC-DOM-* (audit fields) — service invocation gap | Unit + Gap |
| FR-028 | Badge print gap — `integrations-stub.md` | Manual |
| FR-029 | Digital badge partial — QR PNG TC-VIS-QR-* | API |
| FR-030 | ACS integration gap | Manual |
| FR-031 | Revoke credential gap | Manual |
| FR-032 | TC-SEC-WL-* | Unit + API |
| FR-033 | TC-VIS-QR-* (watch match), TC-XC-WLCHK-* | Unit + API |
| FR-034 | TC-SEC-AL-* | Unit + API |
| FR-035 | TC-SEC-EVAC-*, configurable response gap rows | Mixed |
| FR-036 | TC-NOT-* | Unit + API |
| FR-037 | TC-NOT-TPL-* | Unit + API |
| FR-038 | TC-NOT-ESC-* | Unit + API |
| FR-039 | TC-NOT-BC-* | Unit + API |
| FR-040 | TC-RPT-DASH-* | Unit + API |
| FR-041 | TC-RPT-LOG-* | Unit + API |
| FR-042 | TC-RPT-AN-* | Unit + API |
| FR-043 | Scheduled delivery gap | Manual |
| FR-044 | TC-RPT-AN-* | API |
| FR-045 | TC-COMP-Q* | Unit + API |
| FR-046 | TC-COMP-L-* | Unit + API |
| FR-047 | TC-COMP-L-* | API |
| FR-048 | TC-SEC-EVAC-* | Unit + API |
| FR-049 | Calendar integration stub — `integrations-stub.md` | Manual |
| FR-050 | Slack/Teams gap | Manual |
| FR-051 | REST API completeness — TC-XC-* + per-controller suites | Integration |
| FR-052 | TC-WHK-* TC-INFRA-WHK-* — dispatch wiring gap noted | Mixed |

### NFR categories → suites

| NFR bucket | Suites |
|------------|--------|
| Performance / scalability | [`nfr-performance.md`](test-cases/nfr-performance.md) |
| Security (JWT, secrets, webhook HMAC) | [`nfr-security.md`](test-cases/nfr-security.md) |
| Accessibility | [`nfr-accessibility.md`](test-cases/nfr-accessibility.md) |
| Availability / resilience | [`nfr-availability-and-runbooks.md`](test-cases/nfr-availability-and-runbooks.md) |
| Privacy / GDPR | [`nfr-privacy-gdpr.md`](test-cases/nfr-privacy-gdpr.md) |

---

## Recommended automation split with counts

| Layer | Estimated cases | Notes |
|---------|-----------------|--------|
| **Unit** (~195) | Handlers across 12 modules, domain enums/invariants, SharedKernel Result/PagedResult, infra services (QR/token/file/webhook/token; email exercised via Fake in integration — see summary) |
| **API integration** (~115) | `WebApplicationFactory` + Postgres 16 + Redis 7 (**Testcontainers**), Respawn resets, seeded two tenants |
| **E2E (Playwright)** (~11) | Login, register, route guards, 401 handling, dashboard load only |
| **Manual-only / blocked** (~42) | NFR/load, kiosk branding UI, SSO, ACS, refresh token API, validators until implemented |

**Totals in catalog:** ~647 explicit TC markdown entries across 69 suite files (see [`test-cases/index.md`](test-cases/index.md)).

---

## Execution plans by layer

### Unit plan (Phase 2)

- Scope: handler contracts, auth flows, enum/domain invariants, SharedKernel `Result`/`PagedResult`, and core infra helpers (QR/token/file/webhook boundaries).
- Command: `dotnet test tests/VMS.UnitTests`
- Current baseline: **17/17 passing**.
- Cadence: run on each backend PR and before merge to `main`.

### API integration plan (Phase 3)

- Scope: auth endpoints, visits lifecycle (invite -> pre-register -> QR check-in -> check-out), health endpoint, and controller coverage matrix auth gates.
- Infra: `WebApplicationFactory` with Testcontainers (`postgres:16-alpine`, `redis:7-alpine`) and deterministic seed helpers.
- Command: `dotnet test tests/VMS.IntegrationTests`
- Current baseline: **9/9 passing**.

### E2E plan (Phase 4 frontend)

- Scope: login/register happy paths, anonymous route guards, and 401 redirect/session-expiry behavior.
- Tooling: Playwright (`playwright.config.ts` + `tests/e2e/*.spec.ts`) with Vite web server orchestration.
- Commands:
  - `npm install`
  - `npx playwright install --with-deps chromium`
  - `npm run test:e2e`
- Current baseline: **5/5 passing** (Chromium).

## Final coverage summary

- Test documentation is now fully materialized under `docs/test-cases/` with generated FR/NFR/XC/infra/domain/FE suites plus catalog index.
- Backend automation now includes unit + integration coverage with explicit controller auth/access matrix checks across representative routes.
- Frontend Phase 4 coverage is in place with Playwright config, scripts, and stable `data-testid` hooks for auth/dashboard guard flows.

---

## Gaps requiring clarification or product backlog

- Refresh-token endpoint absent.
- FluentValidation rules absent despite pipeline.
- Hangfire/recurring/auto-checkout/overstay alerting partially specified only.
- `IAuditService` / `IWebhookDispatchService` not invoked in domain flows.
- `/health/ready` not mapped in `Program.cs`.
- Frontend pages beyond dashboard shell are placeholders.

---

