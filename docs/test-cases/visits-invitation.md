# Test suite: Visits — Invitation

Create invitation + QR/token.

---

### TC-VIS-INV-01: Invitation row Invited

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: Invitation row Invited
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-INV-02: Host linkage required

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: Host linkage required
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-INV-03: Location visitor type FK

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: Location visitor type FK
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-INV-04: Invitation email enqueue

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: Invitation email enqueue
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-INV-05: Token stored

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: Token stored
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-INV-06: Unauthorized API deny

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: Unauthorized API deny
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-INV-07: VIS-INV: extended coverage item 7

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: VIS-INV: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-INV-08: VIS-INV: extended coverage item 8

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: VIS-INV: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-INV-09: VIS-INV: extended coverage item 9

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: VIS-INV: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-INV-10: VIS-INV: extended coverage item 10

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: VIS-INV: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-INV-11: VIS-INV: extended coverage item 11

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: VIS-INV: extended coverage item 11
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-INV-12: VIS-INV: extended coverage item 12

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-013, FR-014, FR-016
- Source code under test: CreateVisitInvitationCommandHandler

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
- Outcome matches requirement scope for: VIS-INV: extended coverage item 12
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)

