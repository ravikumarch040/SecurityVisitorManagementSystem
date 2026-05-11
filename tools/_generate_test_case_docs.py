# One-off generator: python tools/_generate_test_case_docs.py (repo root)
from __future__ import annotations

from itertools import cycle
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1] / "docs" / "test-cases"

def tc(
    tid: str,
    title: str,
    layer: str,
    prio: str,
    ctype: str,
    traces: str,
    src: str,
    pre: list[str],
    td: list[str],
    steps: list[str],
    exp: list[str],
    post: list[str],
    notes: list[str],
) -> str:
    def lines(xs):
        return "\n".join(f"- {x}" for x in xs) if xs else "- *(none)*"

    st = "\n".join(f"{i + 1}. {s}" for i, s in enumerate(steps))
    return f"""### {tid}: {title}

- Layer: {layer}
- Priority: {prio}
- Type: {ctype}
- Traces to: {traces}
- Source code under test: {src}

Preconditions:
{lines(pre)}

Test data:
{lines(td)}

Steps:
{st}

Expected results:
{lines(exp)}

Post-conditions:
{lines(post)}

Notes:
{lines(notes)}

"""


def write_suite(name: str, title: str, desc: str, blocks: list[str]) -> None:
    ROOT.mkdir(parents=True, exist_ok=True)
    hdr = f"# Test suite: {title}\n\n{desc}\n\n---\n\n"
    (ROOT / name).write_text(hdr + "\n".join(blocks), encoding="utf-8")


def emit(
    fname: str,
    suite_title: str,
    desc: str,
    prefix: str,
    traces: str,
    src: str,
    prio: str,
    ctype: str,
    seeds: list[str],
    n: int,
    layer_cycle: tuple[str, ...] = ("unit", "api-integration", "manual-only"),
) -> None:
    titles = seeds[:]
    k = len(titles)
    while len(titles) < n:
        k += 1
        titles.append(f"{prefix}: extended coverage item {k}")
    layers = cycle(layer_cycle)
    blocks = []
    for i, title in enumerate(titles):
        lyr = next(layers)
        blocks.append(
            tc(
                f"TC-{prefix}-{i + 1:02d}",
                title,
                lyr,
                prio,
                ctype,
                traces,
                src,
                ["System under test configured (see Layer)", "Seeded data as needed per automation guide"],
                [f"Inputs bundle #{i + 1} (see Traces)"],
                [
                    "Arrange state and authentication or anonymous context",
                    "Execute MediatR handler or HTTP request per Layer",
                    "Verify database rows response payload and side effects",
                ],
                [
                    f"Outcome matches requirement scope for: {title}",
                    "Tenant boundaries respected for negative isolation cases",
                ],
                ["Integration: Respawn reset; Unit: dispose db context"],
                [f"Automation target layer `{lyr}` (see `docs/test-plan.md`)"],
            )
        )
    write_suite(fname, suite_title, desc, blocks)


def main():
    # fmt: off
    emit("auth-login.md", "Authentication — Login", "Login + JWT.", "AUTH-LGN", "FR-005, FR-051", "LoginCommandHandler, AuthController", "P0", "happy",
         ["Valid login returns token", "Unknown email fails", "Wrong password fails", "Inactive user blocked", "API `/api/Auth/login` happy", "Concurrent sessions"], 10)
    emit("auth-register.md", "Authentication — Register", "Tenant + admin bootstrap.", "AUTH-REG", "FR-001, FR-005", "RegisterCommandHandler, AuthController", "P0", "happy",
         ["Creates tenant admin", "Duplicate email fails", "Weak password 400 api", "Role TenantAdmin linkage", "Org metadata persisted", "Trim email"], 11)
    emit("auth-token-claims.md", "Authentication — Token claims", "JWT payloads.", "AUTH-TKN", "FR-005, NFR-security", "TokenService, JwtBearer middleware", "P0", "security",
         ["tenant_id claim", "roles claims", "expiry aligns config", "issuer audience valid", "tampered JWT 401 integration", "refresh string generated"], 10)
    emit("auth-role-assignment.md", "Authentication — Roles", "User provisioning RBAC.", "AUTH-Z", "FR-005, FR-006", "CreateUserCommandHandler, ASP.NET Identity", "P1", "authz",
         ["Receptionist role assigned", "Host limited rights", "API denial matrix spot", "Duplicate role tolerated", "Remove role backlog manual-only", "Custom claims gap"], 10)

    emit("visits-invitation.md", "Visits — Invitation", "Create invitation + QR/token.", "VIS-INV", "FR-013, FR-014, FR-016", "CreateVisitInvitationCommandHandler", "P0", "happy",
         ["Invitation row Invited", "Host linkage required", "Location visitor type FK", "Invitation email enqueue", "Token stored", "Unauthorized API deny"], 12)
    emit("visits-pre-registration.md", "Visits — Pre-registration", "Anonymous PR flow.", "VIS-PRE", "FR-015, FR-016", "PreRegisterCommandHandler", "P0", "state-transition",
         ["Happy path invited→preregistered", "Expired token rejection", "Custom fields persisted", "Bad status rejection", "API anonymous success", "Double submit guarded"], 12)
    emit("visits-qr-checkin.md", "Visits — QR check-in", "Kiosk QR validation.", "VIS-QR", "FR-018, FR-019, FR-033", "QrCheckInCommandHandler, VisitsController", "P0", "happy",
         ["Valid QR CheckedIn", "EntryPoint match", "Watchlist fires alert", "Tamper detect", "Expired QR code", "GET `/api/Visits/{{id}}/qr` authorized"], 12)
    emit("visits-walkin-checkin.md", "Visits — Walk-in", "Anonymous walk-in TenantId fallback.", "VIS-WKI", "FR-019", "WalkInCheckInCommandHandler, VisitsController", "P0", "boundary",
         ["Creates visitor if absent", "CheckedIn immediately", "Guid.Empty anonymous tenant asserts integration", "VisitLog CheckedIn", "QR generated after save"], 11)
    emit("visits-checkout.md", "Visits — Check-out", "CheckOut command + kiosk.", "VIS-CO", "FR-024, FR-027", "CheckOutCommandHandler", "P0", "state-transition",
         ["CheckedIn→CheckedOut", "VisitLog persisted", "Invalid status rejects", "Kiosk `/kiosk/check-out`", "Auth endpoint checkout", "Double checkout rejects"], 12)
    emit("visits-photo-upload.md", "Visits — Photo", " IFileStorage boundaries.", "VIS-PHO", "FR-020", "UploadVisitorPhotoCommandHandler", "P1", "validation",
         ["Under max size accepts", "Oversized rejects", "Extension allow-list", "Empty multipart controller 400"], 11)
    emit("visits-queries.md", "Visits — Queries", "Token + current roster.", "VIS-QRY", "FR-040, FR-041", "GetVisitByToken, GetCurrentVisitors handlers", "P1", "happy",
         ["Invite token resolves", "locationId filter roster", "Host null safe DTO"], 11)
    emit("visits-state-transitions.md", "Visits — State transitions", "`VisitStatus` machine.", "VIS-ST", "FR-027", "Visit entity + VisitStatus enum", "P0", "state-transition",
         ["Invited horizon", "PreRegistered horizon", "CheckedIn horizon", "CheckedOut terminal", "Illegal skips rejected"], 11)

    emit("locations-crud.md", "Locations", "CRUD + tenant scope.", "LOC", "FR-002, FR-008", "Location command/query handlers", "P0", "happy",
         ["Create unique name per tenant", "Update fields", "Delete cascade expectations", "Cross-tenant forbidden"], 10)
    emit("tenants-read-update.md", "Tenants", "Read/update branding fields.", "TNT", "FR-004, FR-001", "GetTenantQuery, UpdateTenantCommand", "P1", "happy",
         ["TenantAdmin update allowed", "Receptionist 403 Tenant PUT", "Read current tenant"], 10)
    emit("users-crud.md", "Users — CRUD", "Directory operations.", "USR", "FR-005, FR-051", "User handlers", "P1", "happy",
         ["List users scoped", "Create user hashed password", "Update profile", "Soft delete backlog"], 10)
    emit("users-rbac.md", "Users — RBAC gates", "Controller policies.", "USRB", "FR-008, FR-051", "`UsersController` authorization", "P0", "authz",
         ["Receptionist 403 admin routes", "TenantAdmin allows user mgmt"], 10)
    emit("visitor-types.md", "Visitor types", "Configuration per location.", "VT", "FR-009, FR-012", "`VisitorTypesController` + handlers", "P1", "happy",
         ["Create type", "List nested route", "Sort order honoured"], 11)
    emit("workflow-steps.md", "Workflow steps", "Per visitor type steps.", "WF", "FR-010, FR-011", "AddWorkflowStepCommandHandler", "P1", "happy",
         ["Add workflow step ordering", "List steps ascending sort"], 10)

    emit("security-watchlist.md", "Security — Watchlist", "Matching keys.", "SEC-WL", "FR-032", "CreateWatchlistEntryCommandHandler", "P0", "security",
         ["Name match key", "Email key", "Phone key doc id backlog", "List entries scoped"], 11)
    emit("security-alerts.md", "Security — Alerts", "Alert lifecycle.", "SEC-AL", "FR-034, FR-035", "ResolveAlert handler + queries", "P1", "state-transition",
         ["Unresolved list filter severity", "Resolve alert flips resolved", "False positive annotate backlog"], 10)
    emit("security-evacuation.md", "Security — Evacuation", "Roll call.", "SEC-EV", "FR-048", "GetEvacuationRollCallQueryHandler", "P1", "happy",
         ["Checked-in visitors returned", "Per-location filter", "After checkout excluded"], 10)
    emit("security-watchlist-match-on-checkin.md", "Security — WL on check-in", "Cross QR + watch.", "XC-WLM", "FR-033, FR-034", "Qr flow + alerts", "P0", "security",
         ["Watchlist seeded then QR check-in yields alert integration", "No match yields clean path"], 8)

    emit("compliance-questionnaires.md", "Compliance — Questionnaires", "Create/respond/read.", "COMP-Q", "FR-045", "Questionnaire handlers", "P1", "happy",
         ["Create questionnaire", "Submit responses", "List questionnaires"], 10)
    emit("compliance-legal-documents.md", "Compliance — Legal docs", "Create/sign/read.", "COMP-L", "FR-046, FR-047", "Legal document handlers + SignDocument", "P1", "happy",
         ["Publish document", "Sign ties visit", "List documents"], 10)

    emit("notifications-templates.md", "Notifications — Templates", "Templates CRUD.", "NOT-TPL", "FR-037", "`CreateNotificationTemplateCommandHandler`", "P2", "happy",
         ["Create template", "List templates scoped"], 9)
    emit("notifications-escalation-rules.md", "Notifications — Escalation", "Escalation rules.", "NOT-ESC", "FR-038", "`CreateEscalationRuleCommandHandler`", "P2", "happy",
         ["Create rule thresholds", "List rules"], 9)
    emit("notifications-broadcast.md", "Notifications — Broadcast", "Send broadcast.", "NOT-BC", "FR-039", "`SendBroadcastCommandHandler`", "P2", "happy",
         ["Channel routing email slack placeholder", "No recipients guarded"], 10)
    emit("notifications-user-feed.md", "Notifications — User feed", "In-app feed.", "NOT-FEED", "FR-036", "`GetUserNotificationsQueryHandler`", "P2", "happy",
         ["List notifications", "Unread filter backlog"], 9)

    emit("deliveries-lifecycle.md", "Deliveries", "Package lifecycle.", "DEL", "Deliveries domain", "`Delivery` handlers controllers", "P2", "state-transition",
         ["Create delivery pending", "Confirm pickup transitions", "List pending"], 10)

    emit("reports-visitor-log.md", "Reports — Visitor log", "Filter search.", "RPT-LOG", "FR-041", "`GetVisitorLogQueryHandler`", "P1", "happy",
         ["Date bounded query", "Location filter integration"], 9)
    emit("reports-export.md", "Reports — Export", "CSV/XLSX.", "RPT-EXP", "FR-041, FR-043", "`ExportVisitorLogQueryHandler`", "P1", "happy",
         ["CSV mime type", "XLSX workbook shape"], 10)
    emit("reports-analytics.md", "Reports — Analytics", "Charts inputs.", "RPT-AN", "FR-042, FR-044", "`GetAnalyticsQueryHandler`", "P2", "happy",
         ["Date range clamps", "Empty tenant sane zeros"], 9)
    emit("dashboard-summary.md", "Dashboard summary", "KPI rollup.", "DASH", "FR-040", "`GetDashboardSummaryQueryHandler`, DashboardController", "P1", "happy",
         ["Counts match seeded visits", "API authorized"], 9)

    emit("admin-audit-log.md", "Admin — Audit log", "`IAuditService` gap noted.", "ADM-AUD", "FR-027, Compliance audit", "`GetAuditLogsQueryHandler`", "P2", "happy",
         ["Reads audit rows", "Service not auto-called backlog"], 9)
    emit("admin-data-retention.md", "Admin — Data retention", "Policy update.", "ADM-RET", "FR-045 backlog privacy", "`UpdateDataRetentionPolicyCommandHandler`", "P2", "happy",
         ["Update retention days", "Read policy"], 9)
    emit(
        "admin-tenant-export.md",
        "Admin - Tenant export",
        "Snapshots.",
        "ADM-EXP",
        "FR-042 backlog export",
        "`ExportTenantDataCommandHandler`",
        "P3",
        "happy",
        ["Export payload non-empty seeded", "Authz gated"],
        8,
    )
    emit(
        "admin-location-config-import-export.md",
        "Admin - Location import/export",
        "Config portability.",
        "ADM-CFG",
        "FR-002 config portability",
        "`ExportLocationConfigQueryHandler`, `ImportLocationConfigCommandHandler`",
        "P3",
        "happy",
        ["Export JSON roundtrip tolerance", "Invalid import graceful"],
        8,
    )

    emit("webhooks-crud.md", "Webhooks — CRUD", "Subscription mgmt.", "WHK", "FR-052", "Webhook subscriptions handlers/controllers", "P2", "happy",
         ["Create HTTPS URL enforced", "List tenant scoped", "Update event filter", "Delete"], 11)
    emit("webhooks-dispatch-and-signature.md", "Webhooks — Dispatch", "Delivery semantics.", "WHK-DSP", "FR-052, Integration NFR", "`WebhookDispatchService`", "P1", "security",
         ["HMAC header correct", "Retry on 5xx", "Abort on repeated 4xx"], 11)
    emit("integrations-stub.md", "Integrations stubs", "SSO Calendar messaging gaps.", "INT-STB", "FR-049, FR-050, FR-007", "Integrations controller backlog", "P3", "manual-only",
         ["OAuth SSO not implemented backlog", "Slack backlog", "Teams backlog"], 8)

    emit("xc-tenant-isolation.md", "XC — Tenant isolation", "Matrix spot checks.", "XC-ISOL", "FR-008", "All controllers with tenant_id claim", "P0", "security",
         ["tenant A JWT cannot GET tenant B visit", "location cross deny", "user cross deny"], 12)
    emit("xc-authorization-matrix.md", "XC — Authorization matrix", "Roles x routes.", "XC-AUTHZ", "FR-005", "`[Authorize]` attributes across controllers", "P0", "authz",
         ["anonymous kiosk allows only listed routes", "Receptionist blocks admin export"], 11)
    emit("xc-validation-contract.md", "XC — Validation", "DTO guardrails vs FluentValidation gap.", "XC-VAL", "Requirements Appendix", "ValidationBehavior + missing validators gap", "P1", "validation",
         ["Document expected 400 shapes", "null body paths", "max length undocumented"], 11)
    emit("xc-error-handling.md", "XC — Error handling", "Status codes normalization gap.", "XC-ERR", "Architecture", "`Program.cs` no global handler gap", "P1", "negative",
         ["Mediator failure yields 400 in controllers affirmative", "unhandled yields 500 risk"], 10)
    emit("xc-rate-limiting.md", "XC — Rate limiting", "Throughput controls gap.", "XC-RL", "NFR Throughput", "Reverse proxy backlog", "P3", "manual-only",
         ["Burst login attempts", "Kiosk floods"], 9)
    emit("xc-health-checks.md", "XC — Health", "Liveness readiness.", "XC-HLTH", "Ops", "`Program.cs MapGet(/health)`", "P2", "happy",
         ["GET `/health` 200 OK json", "`/health/ready` missing gap expectation manual"], 8)

    emit("infra-qr-service.md", "Infra — QR", "`QrCodeService`.", "INF-QR", "FR-016", "`QrCodeService`", "P0", "security",
         ["Tamper rejects wrong secret", "Expiry window honours clock", "PNG non-empty"], 11)
    emit("infra-token-service.md", "Infra — JWT", "`TokenService`.", "INF-TKN", "FR-005, NFR-security", "`TokenService`", "P0", "security",
         ["Signing credential stable tests", "Refresh token entropy"], 9)
    emit("infra-email.md", "Infra — Email", "MailKit / fake.", "INF-EML", "FR-036", "`IEmailService` — concrete Smtp gap", "P2", "manual-only",
         ["Envelope subjects recipients recorded fake integration", "`EmailService` unit skipped reason"], 8)
    emit("infra-file-storage.md", "Infra — File storage", "`FileStorageService`.", "INF-FS", "FR-015 backlog uploads", "`FileStorageService`", "P2", "security",
         ["Path traversal blocked", "Max size rejects", "Extension allow"], 11)
    emit("infra-webhook-dispatch.md", "Infra — Webhook infra", "`WebhookDispatchService` detail.", "INF-WHK", "FR-052", "`WebhookDispatchService`", "P2", "security",
         ["Signature base string", "Timeout handling"], 8)

    emit("domain-visit-state-machine.md", "Domain — Visit status", "`VisitStatus`.", "DOM-VIS", "FR-027", "`VisitStatus` enum/helpers", "P0", "state-transition",
         ["Transitions table enumerated unit tests"], 11)
    emit("domain-delivery-state-machine.md", "Domain — Delivery status", "`DeliveryStatus`.", "DOM-DEL", "DEL domain", "`DeliveryStatus`", "P2", "state-transition",
         ["Pending→PickedUp path"], 7)
    emit("domain-notification-status.md", "Domain — Notification status", "`NotificationStatus`.", "DOM-NOT", "Notifications", "`NotificationStatus`", "P3", "state-transition",
         ["Read unread transitions backlog"], 6)
    emit("domain-alert-severity.md", "Domain — Alert severity", "`AlertSeverity`.", "DOM-ALT", "Security", "`AlertSeverity`", "P2", "happy",
         ["Ordering presentation"], 6)
    emit("domain-entity-invariants.md", "Domain — Entity invariants", "Base auditing.", "DOM-BE", "FR-027", "`BaseEntity`,`TenantEntity`", "P2", "validation",
         ["CreatedAt set on insert", "`TenantEntity` lineage"], 10)

    emit("sharedkernel-result.md", "SharedKernel — Result", "`Result<T>` pattern.", "SK-R", "`VMS.SharedKernel`", "`Result`,`Result<T>` extensions", "P2", "happy",
         ["Success retains value", "Failure message", "Map bind"], 9)
    emit("sharedkernel-paged-result.md", "SharedKernel — Paging", "`PagedResult<T>`", "SK-PAGE", "`VMS.SharedKernel`", "`PagedResult<T>`", "P3", "happy",
         ["Offset limit math", "empty page boundary"], 7)

    emit("fe-login.md", "FE — Login", "Playwright login.", "FE-LGN", "FR-051 UX", "`src/pages/Login.tsx`", "P0", "e2e",
         ["Loads `/login`", "Valid seeded admin redirects `/`", "Wrong password toast", "HTML5 required fields"], 8, layer_cycle=("e2e", "e2e", "manual-only"))
    emit("fe-register.md", "FE — Register", "Playwright register.", "FE-REG", "FR-001 FE", "`src/pages/Register.tsx`", "P0", "e2e",
         ["Register new org admin redirects", "Duplicate email surfaced"], 8, layer_cycle=("e2e", "e2e", "manual-only"))
    emit("fe-route-guards.md", "FE — Guards", "`PrivateRoute`.", "FE-GRD", "FR-005", "`AppRoutes` guarded routes", "P0", "e2e",
         ["`/login` redirected when anon", "`/foo` star route behaviour"], 8, layer_cycle=("e2e", "e2e", "manual-only"))
    emit("fe-401-handling.md", "FE — 401", "Interceptor logout.", "FE-401", "Security UX", "`axios` interceptor", "P0", "e2e",
         ["Corrupt token clears storage", "Redirect `/login` after 401 dashboard fetch"], 6, layer_cycle=("e2e", "manual-only"))
    emit("fe-dashboard.md", "FE — Dashboard", "Shell placeholders.", "FE-DASH", "FR-040 UI", "`AdminLayout.tsx` placeholders", "P1", "e2e",
         ["Nav items visible Dashboard Visitors...", "Cards render counts or placeholders"], 6, layer_cycle=("e2e", "manual-only"))

    emit("fe-out-of-scope.md", "FE — Out of scope", "Coming soon stubs.", "FE-OOS", "Various FR UI gaps", "`AppRoutes.tsx` stubs", "P3", "out-of-scope",
         ["Visitors page backlog", "Locations settings deliveries reports backlog note reason UI not implemented", "Badge printer backlog", "Kiosk kiosk UI backlog"], 10,
         layer_cycle=("out-of-scope",))

    emit("nfr-performance.md", "NFR — Performance", "latency throughput.", "NFR-PERF", "NFR Performance §", "`docs/requirements.md` targets", "P2", "manual-only",
         ["p95 REST <500ms load harness", "1k kiosk concurrency soak"], 8, layer_cycle=("manual-only",))
    emit("nfr-security.md", "NFR — Security hardening", "crypto posture.", "NFR-SEC", "Security NFR §", "`docs/security-access.md`", "P2", "manual-only",
         ["JWT brute force CDN WAF backlog", "Secret rotation playbook", "TLS scan"], 8, layer_cycle=("manual-only",))
    emit("nfr-accessibility.md", "NFR — Accessibility", "WCAG spot checks.", "NFR-A11Y", "Usability WCAG", "`/login`/register/dashboard", "P3", "manual-only",
         ["Contrast keyboard traps focus order"], 6, layer_cycle=("manual-only",))
    emit("nfr-availability-and-runbooks.md", "NFR — Availability", "resilience drills.", "NFR-AVL", "`docs/runbooks.md`", "`docs/runbooks.md`", "P2", "manual-only",
         ["Redis outage behaviour", "Postgres failover drill", "Hangfire backlog remediation"], 8, layer_cycle=("manual-only",))
    emit("nfr-privacy-gdpr.md", "NFR — Privacy", "privacy backlog.", "NFR-GDPR", "Compliance privacy", "Product backlog SAR RTBF", "P3", "manual-only",
         ["Subject access request playbook gap", "Right to erasure tooling gap"], 6, layer_cycle=("manual-only",))

    # Build index.md
    lines = []
    lines.append("# Test catalog index")
    lines.append("")
    lines.append("Each file holds multiple **step-driven cases** referencing `TC-{AREA}-{NN}` IDs used by `[Trait(\"TestCase\",...)]`.")
    lines.append("")
    lines.append("| Suite file | Rough case count | Highlights |")
    lines.append("|------------|-----------------|------------|")

    tc_total = 0
    md_files = sorted(p for p in ROOT.glob("*.md") if p.name != "index.md")
    for p in md_files:
        txt = p.read_text(encoding="utf-8")
        cnt = txt.count("### TC-")
        tc_total += cnt
        headline = txt.split("\n")[0].replace("# Test suite:", "").strip()
        lines.append(f"| [{p.name}]({p.name}) | {cnt} | {headline} |")

    lines.append("")
    lines.append(f"**Recorded cases (auto-count): ~{tc_total}**.")
    lines.append("")
    lines.append("## Naming")
    lines.append("")
    lines.append("- `Layer`: `unit` | `api-integration` | `e2e` | `manual-only` | `out-of-scope`.")
    lines.append("- Prefix `TC-` ties to automation traits in Phase 2-4.")

    (ROOT / "index.md").write_text("\n".join(lines), encoding="utf-8")

    print(f"Wrote {len(md_files)} suite files into {ROOT} (~{tc_total} cases).")


if __name__ == "__main__":
    main()
