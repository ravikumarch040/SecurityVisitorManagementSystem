# Test suite: Authentication — Token claims

JWT payloads.

---

### TC-AUTH-TKN-01: tenant_id claim

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: tenant_id claim
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-AUTH-TKN-02: roles claims

- Layer: api-integration
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: roles claims
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-AUTH-TKN-03: expiry aligns config

- Layer: manual-only
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: expiry aligns config
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-AUTH-TKN-04: issuer audience valid

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: issuer audience valid
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-AUTH-TKN-05: tampered JWT 401 integration

- Layer: api-integration
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: tampered JWT 401 integration
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-AUTH-TKN-06: refresh string generated

- Layer: manual-only
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: refresh string generated
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-AUTH-TKN-07: AUTH-TKN: extended coverage item 7

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: AUTH-TKN: extended coverage item 7
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)


### TC-AUTH-TKN-08: AUTH-TKN: extended coverage item 8

- Layer: api-integration
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: AUTH-TKN: extended coverage item 8
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `api-integration` (see `docs/test-plan.md`)


### TC-AUTH-TKN-09: AUTH-TKN: extended coverage item 9

- Layer: manual-only
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: AUTH-TKN: extended coverage item 9
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `manual-only` (see `docs/test-plan.md`)


### TC-AUTH-TKN-10: AUTH-TKN: extended coverage item 10

- Layer: unit
- Priority: P0
- Type: security
- Traces to: FR-005, NFR-security
- Source code under test: TokenService, JwtBearer middleware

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
- Outcome matches requirement scope for: AUTH-TKN: extended coverage item 10
- Tenant boundaries respected for negative isolation cases

Post-conditions:
- Integration: Respawn reset; Unit: dispose db context

Notes:
- Automation target layer `unit` (see `docs/test-plan.md`)

