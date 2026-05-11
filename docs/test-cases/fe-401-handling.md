# Test suite: FE — 401

Interceptor logout.

---

### TC-FE-401-01: Corrupt token clears storage

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: Security UX
- Source code under test: `axios` interceptor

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
- Outcome matches requirement scope for: Corrupt token clears storage
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-401-02: Redirect `/login` after 401 dashboard fetch

- Layer: manual-only
- Priority: P0
- Type: e2e
- Traces to: Security UX
- Source code under test: `axios` interceptor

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
- Outcome matches requirement scope for: Redirect `/login` after 401 dashboard fetch
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-FE-401-03: FE-401: extended coverage item 3

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: Security UX
- Source code under test: `axios` interceptor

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
- Outcome matches requirement scope for: FE-401: extended coverage item 3
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-401-04: FE-401: extended coverage item 4

- Layer: manual-only
- Priority: P0
- Type: e2e
- Traces to: Security UX
- Source code under test: `axios` interceptor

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
- Outcome matches requirement scope for: FE-401: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-FE-401-05: FE-401: extended coverage item 5

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: Security UX
- Source code under test: `axios` interceptor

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
- Outcome matches requirement scope for: FE-401: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-401-06: FE-401: extended coverage item 6

- Layer: manual-only
- Priority: P0
- Type: e2e
- Traces to: Security UX
- Source code under test: `axios` interceptor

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
- Outcome matches requirement scope for: FE-401: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)

