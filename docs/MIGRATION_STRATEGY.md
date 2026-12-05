# ORBIT TRUST — Migration Strategy

## 1. Overview

This strategy governs the migration of ORBIT INSTA privacy data and workflows from the existing Cloudflare D1 implementation to the new Orbit Trust PostgreSQL backend. The migration follows a phased, risk-reduced approach with explicit go/no-go gates.

**Critical constraint**: No existing DPDP implementation may be removed until the new implementation has passed integration tests and the migration has been explicitly approved.

## 2. Migration Phases

### Phase 0: Preparation (Completed)

- ✅ Baseline inspection completed (BASELINE_INSPECTION.md)
- ✅ Orbit Trust backend architecture designed and documented
- ✅ .NET 10 solution with EF Core + PostgreSQL created and builds successfully
- ✅ ORBIT INSTA website preserved in original state (no files moved, deleted, or modified)
- ✅ Integration strategy documented (INTEGRATION_STRATEGY.md)
- ✅ Feature flags and rollback strategy defined

**Exit criteria**: .NET solution builds; ORBIT INSTA website operational in original state.

### Phase 1: Test Environment Setup

- ✅ Docker Compose development setup ( Phase 9 )
- ✅ Orbit Trust API running locally with PostgreSQL
- ✅ Test database with seed data
- ✅ ORBIT INSTA adapter code in isolated branch
- ✅ Feature flag `adapter.enableShadowMigration=true` default

**Exit criteria**: Test environment operational; ORBIT INSTA adapter can call Orbit Trust API and receive valid responses.

### Phase 2: Shadow Migration (Controlled)

- `adapter.enableShadowMigration=true` (feature flag)
- Every ORBIT INSTA privacy operation performs:
  1. Existing D1 write (as before)
  2. Orbit Trust API call (parallel/async)
  3. Compare results; log discrepancies
- Duration: Minimum 2 weeks with production traffic; monitor for data inconsistencies
- **Metrics tracked**:
  - Request volume and success rate
  - Data discrepancy count and nature
  - Performance latency impact
  - Error rates (Orbit Trust vs D1)
- **Go/No-Go gate**: 
  - **GO**: < 0.1% data discrepancies; latency impact < 200ms; error rate acceptable
  - **NO-GO**: > 1% data discrepancies OR latency > 500ms OR critical workflow failures

### Phase 3: Controlled Cutover

- `adapter.enableShadowMigration=false`
- `adapter.enableLegacyD1Reads=true` (fallback if Orbit Trust unavailable)
- Gradual traffic shift: 10% → 25% → 50% → 75% → 100%
- Each stage monitored for 48 hours minimum
- **Go/No-Go gate at each stage**:
  - GO: All success metrics passing; no data loss; audit trail complete
  - NO-GO: Roll back to previous stage; investigate and fix

### Phase 4: Full Cutover

- `adapter.enableLegacyD1Reads=false` (Orbit Trust API is the sole source)
- D1 database read-only for reference; no new writes
- ORBIT INSTA routes fully Orbit Trust-backed
- **Post-cutover verification** (72 hours):
  - All privacy workflows functional
  - No unexpected data loss
  - Audit events complete and accurate
  - Rollback readiness confirmed

### Phase 5: D1 Decommission

- After 30 days of stable full cutover:
  - D1 database backed up and archived
  - D1 Worker routes removed (or left as read-only API facade)
  - D1 migrations preserved for reference; no new migrations
  - Cleanup of D1-specific code in ORBIT INSTA Worker
- **Final audit**: Compare total record counts, verify no Orbit INSTA personal data remaining in active D1 writes

## 3. Data Migration Specifics

### 3.1 Privacy Request Records

| Field | ORBIT INSTA (D1) | Orbit Trust (PostgreSQL) | Migration |
|---|---|---|---|
| `id` | UUID (text primary key) | UUID (PK) | Direct mapping; preserved as legacy_d1_id |
| `reference_code` | `OI-PR-XXXXXXXX` format | System-generated request_id | Preserved in `legacy_d1_id`; new `request_id` generated |
| `full_name` | TEXT (not null) | Not stored as raw PII (hashed at adapter) | Hash at adapter layer; migration: hash existing values |
| `email` | TEXT (not null, lowercase) | TEXT (may be hashed) | Adapter hashes on migration; Orbit Trust stores hash at DB level |
| `phone` | TEXT (nullable) | TEXT (nullable) | Pass through; adapter hashes if present |
| `request_type` | `access|correction|erasure|withdraw_consent|grievance|nomination|other` | Same enum values | Direct mapping; `nomination` → treated as grievance |
| `request_details` | TEXT (not null) | TEXT (not null) | Pass through; redact if contains sensitive identifiers |
| `status` | `new|verification_pending|verified|in_progress|resolved|rejected` | `REQUESTED→...→COMPLETED/CANCELLED/REJECTED` | Mapping table in adapter; status transition workflow |
| `submitted_at` | TEXT (CURRENT_TIMESTAMP) | TIMESTAMP WITH TIME ZONE (UTC) | Convert to UTC; preserve timestamp |
| `verified_at` | TEXT (nullable) | TIMESTAMP WITH TIME ZONE (UTC, nullable) | Convert to UTC; null if not verified |
| `resolved_at` | TEXT (nullable) | TIMESTAMP WITH TIME ZONE (UTC, nullable) | Convert to UTC; null if not resolved |
| `resolution_note` | TEXT (nullable) | TEXT (nullable) | Pass through; redact sensitive content |
| `correlation_id` | Not present | UUID | Generated at adapter; stored in Orbit Trust; propagated to audit events |

**Migration script** (run once, idempotent):
1. Read all `privacy_requests` rows from D1
2. For each row, determine Orbit Trust status equivalent
3. `POST /api/v1/rights-requests` to Orbit Trust (body mapped as per contracts)
4. Store Orbit Trust `request_id` alongside D1 `id` in `legacy_d1_id` field (if not already present)
5. If Orbit Trust API returns 409 (duplicate), return existing `request_id` and current status
6. Log any failures to dead-letter table for operator review

### 3.2 Consent Records

| Field | ORBIT INSTA (D1) | Orbit Trust (PostgreSQL) | Migration |
|---|---|---|---|
| `contact_submissions.privacy_notice_version` | TEXT (e.g., `2026-12-04-v2`) | `ConsentNotice.version` | String match; register Orbit Trust notice version if not exists |
| `contact_submissions.privacy_consent_at` | TEXT (CURRENT_TIMESTAMP) | `ConsentRecord.given_at` | Convert to UTC; store in Orbit Trust |
| `contact_submissions.privacy_consent_purpose` | TEXT (e.g., `To receive, review, respond...`) | `ConsentRecord.purpose` | String match; map to Orbit Trust `ConsentPurpose` if registered |
| No explicit `ConsentRecord` table in INSTA | N/A | New entity | Create consent receipts from contact form consent events |

**Migration script** (run once, idempotent):
1. Read all `contact_submissions` rows from D1
2. For each row, lookup Orbit Trust `ConsentNotice` by `privacy_notice_version`
3. If notice exists, `POST /api/v1/consents` to Orbit Trust with mapped data
4. If notice not found, register new notice version first, then create consent
5. Store Orbit Trust `consent_id` alongside D1 record ID in `legacy_d1_id` (custom field or extended schema)
6. For each consent, create corresponding `ConsentEvent` (`given` action)
7. Log any failures

### 3.3 Consent Events

| Field | ORBIT INSTA (D1) | Orbit Trust (PostgreSQL) | Migration |
|---|---|---|---|
| `privacy_consent_events.id` | UUID (text PK) | UUID (PK) | Direct mapping |
| `privacy_consent_events.submission_id` | References `contact_submissions.id` | `ConsentRecord.id` (Orbit Trust) | Lookup Orbit Trust consent_id by D1 ID via `legacy_d1_id` |
| `action` | `'given'` (always) | `'given' | 'withdrawn'` | Initial migration: `'given'`; future withdrawals via Orbit Trust API |
| `source` | `'website-contact-form'` | String | Pass through; Orbit Trust stores as-is |
| `recorded_at` | CURRENT_TIMESTAMP | TIMESTAMPTZ (UTC) | Convert to UTC |

### 3.4 Contact Submissions

| Field | ORBIT INSTA (D1) | Orbit Trust (PostgreSQL) | Migration |
|---|---|---|---|
| `contact_submissions.id` | UUID (text PK) | Not directly mapped (ConsentRecord used instead) | Preserved for reference; new workflow uses ConsentRecord |
| `contact_submissions.name` | TEXT (not null) | Not stored as raw PII in Orbit Trust | Hash at adapter; migration: compute hash of existing values |
| `contact_submissions.organisation` | TEXT (nullable) | Not stored in Orbit Trust (product-specific) | Preserved in adapter audit trail only |
| `contact_submissions.email` | TEXT (not null, lowercase) | Hashed in Orbit Trust (adapter level) | Hash during migration; Orbit Trust stores hash |
| `contact_submissions.phone` | TEXT (nullable) | Hashed in Orbit Trust (adapter level) | Hash during migration |
| `contact_submissions.product_slug` | String (e.g., `general`) | Mapped to `product_code` | Pass through; register product in Orbit Trust if not exists |
| `contact_submissions.message` | TEXT (not null) | Not stored in Orbit Trust (consumption purpose only) | Preserved in adapter audit trail only |
| `privacy_notice_version` | TEXT (e.g., `2026-12-04-v2`) | `ConsentNotice.version` | Register/lookup in Orbit Trust |
| `privacy_consent_at` | CURRENT_TIMESTAMP | `ConsentRecord.given_at` | Convert to UTC |
| `privacy_consent_purpose` | Free text | `ConsentPurpose.name` | Match/register in Orbit Trust |

## 4. Tenant and Product Mapping

| ORBIT INSTA Concept | Orbit Trust Concept | Migration Approach |
|---|---|---|
| Single implicit tenant | Explicit `tenant_id` (UUID) | All ORBIT INSTA requests mapped to a default tenant; tenants registered in Orbit Trust as products onboarding |
| Product code `general` | `product_code` string | Map `general` to registered product code; or create `orbit-insta` as default product code |
| No product isolation | Per-product `product_id`/`product_code` | Adapter sets `X-Product-Code: general` or appropriate product code; multi-product support added in later phases |

**Important**: During migration, the adapter must derive `product_code` and `tenant_id` from the service identity (OAuth 2.0 client credentials) rather than trusting request body values.

## 5. Rollback and Recovery

### 5.1 Rollback Triggers

- Data discrepancy > 1% between D1 and Orbit Trust for any entity type
- Critical workflow (erasure, withdrawal) fails Orbit Trust API but succeeds in D1
- Latency impact > 500ms on ORBIT INSTA pages
- Orbit Trust API unavailable for > 5 consecutive minutes
- Operator request

### 5.2 Rollback Procedure

1. **Toggle feature flag**: `adapter.enableShadowMigration=true` (or `adapter.enableLegacyD1Reads=true`)
2. **Route traffic**: ORBIT INSTA Worker routes resume D1 writes as primary; Orbit Trust calls become secondary/shadow
3. **Reconcile data**: 
   - Compare D1 records vs Orbit Trust records (last 30 days)
   - Identify discrepancies; raise operator tickets for manual review
   - Do not delete Orbit Trust records; mark as `retained` if reconciliation uncertain
4. **Verify functionality**: All ORBIT INSTA privacy routes functional; no errors; UX unchanged
5. **Audit**: Create `AuditEvent` with `action: "migration_rollback"`, `product_id`, `tenant_id`, `details` describing rollback reason

### 5.3 Data Reconciliation

| Discrepancy Type | Resolution |
|---|---|
| Orbit Trust record missing, D1 present | Create Orbit Trust record from D1 data (idempotent re-migration) |
| Orbit Trust record present, D1 missing | Orbit Trust record kept; mark D1 as `migrated` flag; notify operator |
| Status mismatch | Update Orbit Trust status to match D1 observed state; investigate root cause |
| Timestamp mismatch | Update Orbit Trust timestamp; ensure future operations use UTC |
| Field value mismatch (e.g., email) | Orbit Trust value kept (source of truth); D1 considered legacy; operator review |

## 6. Legal and Compliance Considerations

### 6.1 DPDP Act Provisions During Migration

| Provision | Status During Migration | Action |
|---|---|---|
| **Section 6(9)** — Consent withdrawal (commenced 13 Nov 2026) | Must remain functional | Orbit Trust consent withdrawal workflow operational before any D1 withdrawal removal |
| **Rule 4** — Notice and consent | Notice versions must be configurable | All ORBIT INSTA notice versions registered in Orbit Trust before cutover |
| **Rule 5** — Data subject rights | Request intake and workflow must work | Orbit Trust rights-request API must pass all tests before D1-only workflow disabled |
| **Rule 8** — Retention and erasure | Retention policies must be configured | Retention policies registered in Orbit Trust before erasure workflow enabled |
| **Section 8(7)** — Erasure subject to lawful retention | GST 7-year hold overrides DPDP erasure | Retention policies flag statutory hold; no erasure of financially retained records |

### 6.2 Legal Review Gates

- **Gate 1** (Phase 2 exit): Legal review of shadow migration data handling; sign-off that no DPDP provisions are violated during parallel writing
- **Gate 2** (Phase 3 go/no-go): Legal sign-off that cutover stage is compliant; all notice versions, consent purposes, and retention rules documented and configured
- **Gate 3** (Phase 4 final): Legal approval that full cutover is compliant; 30-day observation period completed; rollback verified

All legal interpretations documented separately from software implementation. No workflow assumes 2027 enforceability before design time.

## 7. Migration Checklist

### Pre-Migration (Phase 0-1)
- [x] Baseline inspection completed
- [x] ORBIT INSTA website preserved
- [x] Orbit Trust backend built and tested
- [x] Test environment (Docker Compose) operational
- [x] Adapter code developed and unit-tested
- [x] Feature flags implemented
- [x] Rollback procedure documented and tested
- [ ] Legal review gate 1 sign-off

### Phase 2: Shadow Migration
- [ ] `adapter.enableShadowMigration=true` enabled
- [ ] 2+ weeks of production traffic with parallel D1 + Orbit Trust writes
- [ ] Discrepancy metrics within acceptable thresholds
- [ ] Legal review gate 1 sign-off
- [ ] Go/No-Go decision documented

### Phase 3: Controlled Cutover
- [ ] `adapter.enableShadowMigration=false`
- [ ] `adapter.enableLegacyD1Reads=true`
- [ ] 10% traffic stage: 48h monitoring → GO/NO-GO
- [ ] 25% traffic stage: 48h monitoring → GO/NO-GO
- [ ] 50% traffic stage: 48h monitoring → GO/NO-GO
- [ ] 75% traffic stage: 48h monitoring → GO/NO-GO
- [ ] 100% traffic stage: 48h monitoring → GO/NO-GO
- [ ] Legal review gate 2 sign-off
- [ ] Go/No-Go decision documented for each stage

### Phase 4: Full Cutover
- [ ] `adapter.enableLegacyD1Reads=false`
- [ ] Full traffic on Orbit Trust API
- [ ] 72-hour post-cutover verification
- [ ] Legal review gate 3 sign-off
- [ ] Go/No-Go: Full cutover approved

### Phase 5: D1 Decommission
- [ ] 30 days stable full cutover
- [ ] D1 backup archived
- [ ] D1 Worker routes removed/reduced
- [ ] D1-specific code cleaned from ORBIT INSTA
- [ ] Final audit completed
- [ ] Legal sign-off on decommission

## 8. Risks and Mitigations

| Risk | Severity | Mitigation |
|---|---|---|
| **D1 → Orbit Trust data loss** | High | Shadow migration phase; backup before cutover; rollback procedure; reconciliation scripts |
| **Consent withdrawal auto-deletion** | Critical | Never auto-delete statutory records (GST 7-year hold). Explicitly classify processing basis per consent. Legal review before any auto-deletion logic. |
| **Tenant isolation breach** | Critical | RLS policies + application-level checks; never trust request body ProductId/TenantId; derive from authenticated JWT; security testing at each phase |
| **CORS misconfiguration** | Medium | Follow security baseline: restrictive CORS, explicit origins only; document in security architecture |
| **Refresh token revocation** | High | Implement revocation workflow in Orbit Trust; coordinate with identity-access service; test at each phase |
| **BUSY processor gap (DPDP §8(2))** | Medium | Document as known exception; Orbit Trust registry tracks DPA status; no core dependency |
| **Backup retention policy missing** | Medium | Document P1.8 backup expiry; implement gradual rollout; legal review |
| **Legal review gate not passed** | Critical | All legal interpretations documented separately from software implementation. Obtain legal sign-off before production. |
| **Performance degradation** | Medium | Latency monitoring; feature flags to disable adapter if impact > 200ms; optimize API calls; consider caching |
| **Feature flag failure** | High | Feature flags are configuration, not code changes; have feature flag fallback state; monitor flag status; add health check endpoint |

## 9. Success Criteria

**Phase 2 (Shadow Migration) success**:
- < 0.1% data discrepancies between D1 and Orbit Trust
- Latency impact < 200ms on ORBIT INSTA privacy pages
- All consent workflows functional in Orbit Trust
- Audit events recorded for all Orbit Trust operations
- Legal review gate 1 passed

**Phase 3 (Controlled Cutover) success**:
- Each traffic stage (10%, 25%, 50%, 75%, 100%) completes without critical issues
- No data loss across any stage
- Operator sign-off at each stage
- Legal review gate 2 passed for each stage

**Phase 4 (Full Cutover) success**:
- 72-hour post-cutover verification complete
- All privacy workflows functional (requests, consents, erasure, grievance)
- Audit trail complete and accurate
- Rollback verified and documented
- Legal review gate 3 passed

**Phase 5 (D1 Decommission) success**:
- 30 days stable full cutover with no regressions
- D1 backup verified and archived
- D1-specific code removed from ORBIT INSTA
- Final legal sign-off on decommission