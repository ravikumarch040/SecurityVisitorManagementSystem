# Test suite: NFR — Availability

resilience drills.

---

### TC-NFR-AVL-01: Redis outage behaviour

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: Redis outage behaviour
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-NFR-AVL-02: Postgres failover drill

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: Postgres failover drill
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-NFR-AVL-03: Hangfire backlog remediation

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: Hangfire backlog remediation
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-NFR-AVL-04: NFR-AVL: extended coverage item 4

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: NFR-AVL: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-NFR-AVL-05: NFR-AVL: extended coverage item 5

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: NFR-AVL: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-NFR-AVL-06: NFR-AVL: extended coverage item 6

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: NFR-AVL: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-NFR-AVL-07: NFR-AVL: extended coverage item 7

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: NFR-AVL: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-NFR-AVL-08: NFR-AVL: extended coverage item 8

- Layer: manual-only
- Priority: P2
- Type: manual-only
- Traces to: `docs/runbooks.md`
- Source code under test: `docs/runbooks.md`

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
- Outcome matches requirement scope for: NFR-AVL: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)

