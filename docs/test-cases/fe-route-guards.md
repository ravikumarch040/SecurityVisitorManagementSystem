# Test suite: FE — Guards

`PrivateRoute`.

---

### TC-FE-GRD-01: `/login` redirected when anon

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: `/login` redirected when anon
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-GRD-02: `/foo` star route behaviour

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: `/foo` star route behaviour
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-GRD-03: FE-GRD: extended coverage item 3

- Layer: manual-only
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: FE-GRD: extended coverage item 3
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-FE-GRD-04: FE-GRD: extended coverage item 4

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: FE-GRD: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-GRD-05: FE-GRD: extended coverage item 5

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: FE-GRD: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-GRD-06: FE-GRD: extended coverage item 6

- Layer: manual-only
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: FE-GRD: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-FE-GRD-07: FE-GRD: extended coverage item 7

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: FE-GRD: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)


### TC-FE-GRD-08: FE-GRD: extended coverage item 8

- Layer: e2e
- Priority: P0
- Type: e2e
- Traces to: FR-005
- Source code under test: `AppRoutes` guarded routes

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
- Outcome matches requirement scope for: FE-GRD: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `e2e` (see `docs/test-plan.md`)

