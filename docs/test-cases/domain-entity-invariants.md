# Test suite: Domain — Entity invariants

Base auditing.

---

### TC-DOM-BE-01: CreatedAt set on insert

- Layer: unit
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: CreatedAt set on insert
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-DOM-BE-02: `TenantEntity` lineage

- Layer: api-integration
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: `TenantEntity` lineage
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-DOM-BE-03: DOM-BE: extended coverage item 3

- Layer: manual-only
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 3
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-DOM-BE-04: DOM-BE: extended coverage item 4

- Layer: unit
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-DOM-BE-05: DOM-BE: extended coverage item 5

- Layer: api-integration
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-DOM-BE-06: DOM-BE: extended coverage item 6

- Layer: manual-only
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-DOM-BE-07: DOM-BE: extended coverage item 7

- Layer: unit
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-DOM-BE-08: DOM-BE: extended coverage item 8

- Layer: api-integration
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-DOM-BE-09: DOM-BE: extended coverage item 9

- Layer: manual-only
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-DOM-BE-10: DOM-BE: extended coverage item 10

- Layer: unit
- Priority: P2
- Type: validation
- Traces to: FR-027
- Source code under test: `BaseEntity`,`TenantEntity`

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
- Outcome matches requirement scope for: DOM-BE: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)

