# Test suite: Authentication — Roles

User provisioning RBAC.

---

### TC-AUTH-Z-01: Receptionist role assigned

- Layer: unit
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: Receptionist role assigned
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-AUTH-Z-02: Host limited rights

- Layer: api-integration
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: Host limited rights
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-AUTH-Z-03: API denial matrix spot

- Layer: manual-only
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: API denial matrix spot
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-AUTH-Z-04: Duplicate role tolerated

- Layer: unit
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: Duplicate role tolerated
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-AUTH-Z-05: Remove role backlog manual-only

- Layer: api-integration
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: Remove role backlog manual-only
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-AUTH-Z-06: Custom claims gap

- Layer: manual-only
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: Custom claims gap
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-AUTH-Z-07: AUTH-Z: extended coverage item 7

- Layer: unit
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: AUTH-Z: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-AUTH-Z-08: AUTH-Z: extended coverage item 8

- Layer: api-integration
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: AUTH-Z: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-AUTH-Z-09: AUTH-Z: extended coverage item 9

- Layer: manual-only
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: AUTH-Z: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-AUTH-Z-10: AUTH-Z: extended coverage item 10

- Layer: unit
- Priority: P1
- Type: authz
- Traces to: FR-005, FR-006
- Source code under test: CreateUserCommandHandler, ASP.NET Identity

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
- Outcome matches requirement scope for: AUTH-Z: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)

