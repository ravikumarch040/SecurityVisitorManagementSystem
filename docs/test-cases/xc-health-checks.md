# Test suite: XC — Health

Liveness readiness.

---

### TC-XC-HLTH-01: GET `/health` 200 OK json

- Layer: unit
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: GET `/health` 200 OK json
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-XC-HLTH-02: `/health/ready` missing gap expectation manual

- Layer: api-integration
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: `/health/ready` missing gap expectation manual
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-XC-HLTH-03: XC-HLTH: extended coverage item 3

- Layer: manual-only
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: XC-HLTH: extended coverage item 3
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-XC-HLTH-04: XC-HLTH: extended coverage item 4

- Layer: unit
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: XC-HLTH: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-XC-HLTH-05: XC-HLTH: extended coverage item 5

- Layer: api-integration
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: XC-HLTH: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-XC-HLTH-06: XC-HLTH: extended coverage item 6

- Layer: manual-only
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: XC-HLTH: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-XC-HLTH-07: XC-HLTH: extended coverage item 7

- Layer: unit
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: XC-HLTH: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-XC-HLTH-08: XC-HLTH: extended coverage item 8

- Layer: api-integration
- Priority: P2
- Type: happy
- Traces to: Ops
- Source code under test: `Program.cs MapGet(/health)`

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
- Outcome matches requirement scope for: XC-HLTH: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)

