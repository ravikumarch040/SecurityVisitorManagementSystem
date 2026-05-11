# Test suite: Visits — QR check-in

Kiosk QR validation.

---

### TC-VIS-QR-01: Valid QR CheckedIn

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: Valid QR CheckedIn
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QR-02: EntryPoint match

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: EntryPoint match
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-QR-03: Watchlist fires alert

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: Watchlist fires alert
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-QR-04: Tamper detect

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: Tamper detect
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QR-05: Expired QR code

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: Expired QR code
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-QR-06: GET `/api/Visits/{{id}}/qr` authorized

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: GET `/api/Visits/{{id}}/qr` authorized
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-QR-07: VIS-QR: extended coverage item 7

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: VIS-QR: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QR-08: VIS-QR: extended coverage item 8

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: VIS-QR: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-QR-09: VIS-QR: extended coverage item 9

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: VIS-QR: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-VIS-QR-10: VIS-QR: extended coverage item 10

- Layer: unit
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: VIS-QR: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-VIS-QR-11: VIS-QR: extended coverage item 11

- Layer: api-integration
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: VIS-QR: extended coverage item 11
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-VIS-QR-12: VIS-QR: extended coverage item 12

- Layer: manual-only
- Priority: P0
- Type: happy
- Traces to: FR-018, FR-019, FR-033
- Source code under test: QrCheckInCommandHandler, VisitsController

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
- Outcome matches requirement scope for: VIS-QR: extended coverage item 12
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)

