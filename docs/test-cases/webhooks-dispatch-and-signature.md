# Test suite: Webhooks — Dispatch

Delivery semantics.

---

### TC-WHK-DSP-01: HMAC header correct

- Layer: unit
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: HMAC header correct
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-WHK-DSP-02: Retry on 5xx

- Layer: api-integration
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: Retry on 5xx
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-WHK-DSP-03: Abort on repeated 4xx

- Layer: manual-only
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: Abort on repeated 4xx
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-WHK-DSP-04: WHK-DSP: extended coverage item 4

- Layer: unit
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-WHK-DSP-05: WHK-DSP: extended coverage item 5

- Layer: api-integration
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-WHK-DSP-06: WHK-DSP: extended coverage item 6

- Layer: manual-only
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-WHK-DSP-07: WHK-DSP: extended coverage item 7

- Layer: unit
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-WHK-DSP-08: WHK-DSP: extended coverage item 8

- Layer: api-integration
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-WHK-DSP-09: WHK-DSP: extended coverage item 9

- Layer: manual-only
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-WHK-DSP-10: WHK-DSP: extended coverage item 10

- Layer: unit
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-WHK-DSP-11: WHK-DSP: extended coverage item 11

- Layer: api-integration
- Priority: P1
- Type: security
- Traces to: FR-052, Integration NFR
- Source code under test: `WebhookDispatchService`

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
- Outcome matches requirement scope for: WHK-DSP: extended coverage item 11
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)

