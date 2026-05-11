# Test suite: Visits — Queries

Token + current roster.

---

### TC-VIS-QRY-01: Invite token resolves

- Layer: unit
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: Invite token resolves
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QRY-02: locationId filter roster

- Layer: api-integration
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: locationId filter roster
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-QRY-03: Host null safe DTO

- Layer: manual-only
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: Host null safe DTO
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-QRY-04: VIS-QRY: extended coverage item 4

- Layer: unit
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QRY-05: VIS-QRY: extended coverage item 5

- Layer: api-integration
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-QRY-06: VIS-QRY: extended coverage item 6

- Layer: manual-only
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-QRY-07: VIS-QRY: extended coverage item 7

- Layer: unit
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QRY-08: VIS-QRY: extended coverage item 8

- Layer: api-integration
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-QRY-09: VIS-QRY: extended coverage item 9

- Layer: manual-only
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-QRY-10: VIS-QRY: extended coverage item 10

- Layer: unit
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QRY-11: VIS-QRY: extended coverage item 11

- Layer: api-integration
- Priority: P1
- Type: happy
- Traces to: FR-040, FR-041
- Source code under test: GetVisitByToken, GetCurrentVisitors handlers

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
- Outcome matches requirement scope for: VIS-QRY: extended coverage item 11
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)

