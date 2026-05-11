# Test suite: Admin - Tenant export

Snapshots.

---

### TC-ADM-EXP-01: Export payload non-empty seeded

- Layer: unit
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #1 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: Export payload non-empty seeded
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-ADM-EXP-02: Authz gated

- Layer: api-integration
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #2 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: Authz gated
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-ADM-EXP-03: ADM-EXP: extended coverage item 3

- Layer: manual-only
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #3 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: ADM-EXP: extended coverage item 3
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-ADM-EXP-04: ADM-EXP: extended coverage item 4

- Layer: unit
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #4 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: ADM-EXP: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-ADM-EXP-05: ADM-EXP: extended coverage item 5

- Layer: api-integration
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #5 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: ADM-EXP: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-ADM-EXP-06: ADM-EXP: extended coverage item 6

- Layer: manual-only
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #6 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: ADM-EXP: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-ADM-EXP-07: ADM-EXP: extended coverage item 7

- Layer: unit
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #7 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: ADM-EXP: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-ADM-EXP-08: ADM-EXP: extended coverage item 8

- Layer: api-integration
- Priority: P3
- Type: happy
- Traces to: FR-042 backlog export
- Source code under test: `ExportTenantDataCommandHandler`

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #8 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: ADM-EXP: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)

