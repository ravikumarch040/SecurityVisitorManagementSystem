# Test suite: XC — Tenant isolation

Matrix spot checks.

---

### TC-XC-ISOL-01: tenant A JWT cannot GET tenant B visit

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: tenant A JWT cannot GET tenant B visit
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-XC-ISOL-02: location cross deny

- Layer: api-integration
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: location cross deny
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-XC-ISOL-03: user cross deny

- Layer: manual-only
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: user cross deny
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-XC-ISOL-04: XC-ISOL: extended coverage item 4

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-XC-ISOL-05: XC-ISOL: extended coverage item 5

- Layer: api-integration
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-XC-ISOL-06: XC-ISOL: extended coverage item 6

- Layer: manual-only
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-XC-ISOL-07: XC-ISOL: extended coverage item 7

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-XC-ISOL-08: XC-ISOL: extended coverage item 8

- Layer: api-integration
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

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
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-XC-ISOL-09: XC-ISOL: extended coverage item 9

- Layer: manual-only
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #9 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-XC-ISOL-10: XC-ISOL: extended coverage item 10

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #10 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-XC-ISOL-11: XC-ISOL: extended coverage item 11

- Layer: api-integration
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #11 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 11
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-XC-ISOL-12: XC-ISOL: extended coverage item 12

- Layer: manual-only
- Priority: P0
- Type: security
- Traces to: FR-008
- Source code under test: All controllers with tenant_id claim

Preconditions:
- System under test configured (see Layer)
- Seeded data as needed per automation guide

Test data:
- Inputs bundle #12 (see Traces)

Steps:
1. Arrange state and authentication or anonymous context
2. Execute MediatR handler or HTTP request per Layer
3. Verify database rows response payload and side effects

Expected results:
- Outcome matches requirement scope for: XC-ISOL: extended coverage item 12
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)

