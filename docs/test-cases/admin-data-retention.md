# Test suite: Admin — Data retention

Policy update.

---

### TC-ADM-RET-01: Update retention days

- Layer: unit
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: Update retention days
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-ADM-RET-02: Read policy

- Layer: api-integration
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: Read policy
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-ADM-RET-03: ADM-RET: extended coverage item 3

- Layer: manual-only
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: ADM-RET: extended coverage item 3
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-ADM-RET-04: ADM-RET: extended coverage item 4

- Layer: unit
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: ADM-RET: extended coverage item 4
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-ADM-RET-05: ADM-RET: extended coverage item 5

- Layer: api-integration
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: ADM-RET: extended coverage item 5
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-ADM-RET-06: ADM-RET: extended coverage item 6

- Layer: manual-only
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: ADM-RET: extended coverage item 6
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-ADM-RET-07: ADM-RET: extended coverage item 7

- Layer: unit
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: ADM-RET: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-ADM-RET-08: ADM-RET: extended coverage item 8

- Layer: api-integration
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: ADM-RET: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-ADM-RET-09: ADM-RET: extended coverage item 9

- Layer: manual-only
- Priority: P2
- Type: happy
- Traces to: FR-045 backlog privacy
- Source code under test: `UpdateDataRetentionPolicyCommandHandler`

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
- Outcome matches requirement scope for: ADM-RET: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)

