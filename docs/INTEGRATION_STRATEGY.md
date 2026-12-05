# ORBIT TRUST — Integration Strategy

## 1. Overview

Orbit Trust integrates with ORBIT products through versioned APIs and product-specific adapters. The ORBIT INSTA website is the first integration target, but the design supports multiple products.

**Core principle**: No product may connect directly to another product's database. All integration must go through Orbit Trust's versioned API or its versioned SDK.

## 2. Integration Patterns

### 2.1 API-First Integration (Server-to-Server)

Each ORBIT product integrates with Orbit Trust through authenticated API calls from trusted backend code.

**Headers for every request**:
- `Authorization: Bearer <service-jwt>` — OAuth 2.0 client credentials
- `X-Correlation-ID: <uuid>` — Request tracing
- `X-Product-Code: <code>` — Product identifier (required for scoping)
- `X-Tenant-ID: <id>` — Tenant identifier (required for isolation)

**Authentication**:
- Each product registers a service identity in Orbit Trust's `ServiceClient` table
- OAuth 2.0 Client Credentials Flow (grant_type: `client_credentials`)
- Token issued via `POST /api/v1/oauth/token`
- Token validated on each request; short-lived (15-30 minutes)

**Example flow** (munimg-sales product):
1. Product backend obtains JWT from Orbit Trust using `client_id` = `munimg-sales/v1` and `client_secret`
2. JWT contains `scopes: "orbit-trust:consent.read orbit-trust:consent.write orbit-trust:rights-request.read orbit-trust:rights-request.write"`
3. API calls include `Authorization: Bearer <jwt>` + `X-Product-Code: munimg-sales` + `X-Tenant-ID: tenant-uuid`
4. Orbit Trust validates token, checks scopes, enforces tenant isolation

### 2.2 SDK Integration (.NET / TypeScript)

Products use the Orbit.Trust.Sdk package for typed API access.

**.NET example**:
```csharp
var sdk = new OrbitTrustSdk(
    clientId: "munimg-sales/v1",
    clientSecret: "hashed-secret", // or use token authentication
    productCode: "munimg-sales",
    tenantId: "tenant-uuid"
);

// Create consent
var consentId = await sdk.Consents.CreateAsync(new CreateConsentRequest
{
    Purpose = "invoice-processing",
    Basis = "consent",
    NoticeVersion = "v1.0",
    UserId = "user-uuid"
});

// Check consent status
var status = await sdk.Consents.CheckStatusAsync("user-uuid");
```

**TypeScript example**:
```typescript
const sdk = new OrbitTrustSdk({
  clientId: 'munimg-sales/v1',
  clientSecret: 'hashed-secret',
  productCode: 'munimg-sales',
  tenantId: 'tenant-uuid'
});

const consentId = await sdk.consents.create({
  purpose: 'invoice-processing',
  basis: 'consent',
  noticeVersion: 'v1.0',
  userId: 'user-uuid'
});
```

### 2.3 Integration Adapter (ORBIT INSTA Website)

The ORBIT INSTA website currently uses Cloudflare Workers + D1. The integration adapter bridges the existing implementation to Orbit Trust.

**Adapter architecture**:
1. **Cloudflare Worker** (existing) — Handles browser requests, preserves existing routes
2. **Adapter layer** (new) — Worker code that calls Orbit Trust API instead of D1 directly
3. **Orbit Trust API** — Central service for all privacy/consent operations

**Adapter flow** (privacy request intake):
1. Browser submits form to `POST /src/pages/api/privacy-request.ts` (existing Worker route)
2. Worker adapter extracts form data, maps to Orbit Trust API contract
3. Adapter calls `POST /api/v1/rights-requests` on Orbit Trust API
4. Orbit Trust returns `request_id` and initial status
5. Adapter stores Orbit Trust request metadata alongside D1 records (shadow write)
6. Response returned to browser with Orbit Trust `referenceCode`

**Adapter flow** (contact form + consent):
1. Browser submits contact form to `POST /src/pages/api/contact.ts` (existing Worker route)
2. Adapter extracts form data + consent
3. Adapter calls `POST /api/v1/consents` on Orbit Trust API
4. Orbit Trust returns `consent_id`
5. Adapter saves consent event to Orbit Trust + keeps local D1 record for backward compatibility
6. Response returned to browser

## 3. ORBIT INSTA Integration Details

### 3.1 Existing Architecture (ORBIT INSTA Website)

- **Framework**: Astro + Cloudflare Workers
- **Database**: Cloudflare D1 (SQLite-based, serverless)
- **Routes**:
  - `GET /privacy` — Privacy centre page
  - `POST /api/privacy-request` — Privacy request intake
  - `POST /api/contact` — Contact form + consent event
  - `GET/PUT/DELETE /api/admin/products` — Product CMS management (admin-only)

- **D1 Tables**: `contact_submissions`, `privacy_consent_events`, `privacy_requests`, `products`

### 3.2 Adapter Implementation Approach

**Option A: Worker-side API calls** (recommended)
- The Cloudflare Worker calls Orbit Trust API via `fetch()`
- Existing routes remain unchanged; adapter wraps the Orbit Trust calls
- D1 reads happen only for backward compatibility / shadow migration
- Pros: Minimal route changes; preserves existing UX; testable in isolation
- Cons: Added latency (network call to Orbit Trust); D1 must remain during transition

**Option B: Frontend SDK** (not recommended)
- Browser calls Orbit Trust SDK directly
- Requires client credentials exposed to browser (security risk)
- Pros: Reduced Worker latency
- Cons: Violates "no secret in browser code" constraint; not suitable for server-side auth

**Selected approach**: Option A — Worker-side API calls with adapter layer.

### 3.3 Data Mapping: ORBIT INSTA → Orbit Trust Contracts

| ORBIT INSTA Field | Orbit Trust Contract Field | Transformation |
|---|---|---|
| `full_name` (contact_submissions) | `UserIdentity.name` (via user_id lookup) | Map to consent receipt; user_id resolved via identity-access |
| `email` (contact_submissions, privacy_requests) | `ConsentRecord.ip_address_hash` / `PrivacyRequest.email` | Hashed at ORBIT INSTA adapter level; stored raw in Orbit Trust (hashed at DB level) |
| `phone` (privacy_requests) | `PrivacyRequest.phone` | Pass through; stored encrypted at DB level |
| `privacy_notice_version` (contact_submissions) | `ConsentRecord.notice_id` | Lookup Orbit Trust notice version by string match |
| `privacy_consent_purpose` (contact_submissions) | `ConsentRecord.purpose` | Pass through; must match registered ConsentPurpose |
| `request_type` (privacy_requests) | `PrivacyRequest.request_type` | Direct mapping (access, correction, erasure, etc.) |
| `reference_code` (privacy_requests) | `PrivacyRequest.request_id` | Preserved as legacy reference |
| `status` (privacy_requests) | `PrivacyRequest.status` | Map D1 status enum to Orbit Trust status enum |

**Key mapping rules**:
1. All personal data (name, email, phone) hashed at the ORBIT INSTA adapter layer before storage in Orbit Trust
2. Notice versions matched by string; new notice versions registered in Orbit Trust as they become available
3. Request types mapped: `access` → `access`, `correction` → `rectification`, `erasure` → `erasure`, `withdraw_consent` → custom withdrawal workflow, `grievance` → `grievance`, `nomination` → handled as grievance category
4. Correlation IDs generated at ORBIT INSTA adapter level and propagated to Orbit Trust audit events

### 3.4 Feature Flags

Configurable feature flags for the ORBIT INSTA adapter:

| Flag | Description | Default |
|---|---|---|
| `adapter.enableShadowMigration` | Simultaneously write to D1 and Orbit Trust API during transition | `true` (initial), then `false` |
| `adapter.enableConsentSync` | Sync consent events from contact form to Orbit Trust | `true` |
| `adapter.enableLegacyD1Reads` | Fall back to D1 reads if Orbit Trust API unavailable | `true` (transition), then `false` |
| `adapter.enableImpactPreview` | Generate impact preview for erasure requests | `false` (initial), `true` after feature flag enabled |
| `adapter.autoSwitchOver` | Automatically switch traffic from D1 to Orbit Trust when flag set | `never` (manual approval required) |

**Feature flag configuration**: Stored in Orbit Trust `Configuration` table (future) or environment variables on the Worker.

### 3.5 API Failure Handling (ORBIT INSTA Adapter)

**Safety strategies**:
1. **Retry with exponential backoff**: 1s, 2s, 4s, 8s, 16s max 5 attempts for transient errors (5xx, network timeouts)
2. **Dead-letter queue**: Failed requests logged to `adapter_dead_letter` table; operators notified via monitored channel
3. **Shadow write**: During transition (`adapter.enableShadowMigration=true`), data written to both D1 and Orbit Trust; if Orbit Trust write fails, D1 write succeeds and retry continues
4. **Rolloff to existing implementation**: If Orbit Trust API unavailable for > 5 minutes, route requests to existing D1-based workflow; operator alerted
5. **Idempotency**: `X-Idempotency-Key` header on retryable operations; Orbit Trust returns current status if request already processed

**Failure scenarios**:
- Orbit Trust API 5xx: Retry; if persistent for > 5 min, switch to legacy D1 workflow
- Orbit Trust API 401/403: Investigate service identity credentials; do not fall back to D1 (authentication issue, not availability)
- Network timeout: Retry with backoff; circuit breaker opens after 5 consecutive timeouts
- Validation 400: Log and alert; do not retry (client error, will keep failing)

## 4. Multi-Product Integration

Each ORBIT product integrates independently:

```
┌─────────────────────────────────────────────────────────────────┐
│                    ORBIT PRODUCT INTEGRATIONS                   │
│                                                                 │
│  ORBIT INSTA WEBSITE                          ORBIT AUDIT     │
│  • Worker routes: /privacy, /api/privacy-request  • Calls Orbit  │
│  • D1 → Orbit Trust adapter                    • Trust API      │
│  • Feature flags for gradual cutover            • SDK integration│
│                                                                 │
│  ORBIT AUTHENTICATION                         ORBIT BILLING   │
│  • Service identities for auth flows            • Consent workflows│
│  • OAuth 2.0 client credentials                 • Retention policies│
│  • Token management                             • Audit integration │
│                                                                 │
│  ORBIT NOTIFICATIONS                          ORBIT STORAGE     │
│  • Privacy request notifications                • Data inventory   │
│  • Consent expiry notifications                 • Retention policies│
│  • Grievance notifications                      • Audit evidence   │
│                                                                 │
│  All integrations share:                      All integrations use:   │
│  • /api/v1/ Orbit Trust API                     • /api/v1/ versioned contracts │
│  • OAuth 2.0 client credentials auth             • Product-specific service identities │
│  • X-Product-Code / X-Tenant-ID scoping          • SDK (or direct HTTP) │
└─────────────────────────────────────────────────────────────────┘
```

**Product administrator access control**: Product admins can only manage their product's records. Cross-product access requires explicit platform-level permission.

## 5. Adapter Development Workflow

1. **Set up test environment**: Local Docker Compose with Orbit Trust API + PostgreSQL
2. **Implement adapter**: Worker code that calls Orbit Trust API and maps contracts
3. **Shadow mode**: Enable `adapter.enableShadowMigration=true`; compare D1 vs Orbit Trust outputs
4. **Functional testing**: Run ORBIT INSTA privacy request workflow end-to-end through adapter
5. **Security testing**: Verify token validation, scope checking, tenant isolation
6. **Feature flag toggle**: Enable `adapter.enableShadowMigration=false` gradually
7. **Full cutover**: Disable D1 routes; Orbit Trust API handles all privacy operations
8. **D1 decommission**: After backup verification, remove D1 tables and Worker routes

## 6. Testing Requirements for Adapter

- **Unit tests**: Contract mapping, data transformation, error handling
- **Integration tests**: Adapter → Orbit Trust API → PostgreSQL (isolated test database)
- **End-to-end tests**: ORBIT INSTA browser → Worker → Orbit Trust API → DB (in test environment)
- **Security tests**: Invalid token rejection, expired token rejection, cross-product data access prevention, cross-tenant data access prevention
- **Failure tests**: API timeout, 5xx failure, 400 validation failure, idempotency verification
- **Migration tests**: Shadow migration comparison (D1 vs Orbit Trust data consistency)

## 7. Rollback Strategy

- **Rollback trigger**: Any of: adapter error rate > 5% for 5 min, critical data inconsistency, operator request
- **Rollback procedure**: 
  1. Toggle `adapter.enableShadowMigration` back to `true` (or disable feature flag)
  2. Traffic automatically routes to D1-based workflow
  3. Orbit Trust audit events preserve record of cutover attempt
  4. Data consistency check: compare D1 records vs Orbit Trust records; reconcile discrepancies
- **Rollback verification**: All ORBIT INSTA privacy routes functional; no data lost; audit trail complete

## 8. API Compatibility Between Versions

- **v1 → v2**: New endpoints added; existing endpoints deprecated (12-month notice); no breaking changes to existing contracts during deprecation window
- **Version header**: API responses include `API-Version: v1` header
- **Client SDKs**: Major version bump in SDK (`Orbit.Trust.Sdk v2.0`) when breaking changes required
- **Backward compatibility**: v1 SDK continues to work with v1 API for 12 months after v2 release