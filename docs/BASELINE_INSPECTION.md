# ORBIT TRUST — Baseline Inspection Report

**Inspection Date**: 2026-12-04
**Inspector**: OpenCode Agent

---

## 1. Common Services Workspace Root

**Path**: `E:\Common Services`

**Contents**:
- `README.md` — ORBIT Common Services overview and service catalogue
- `COMMON_SERVICES_STANDARD.md` — Required service layout and boundaries
- `scripts/New-CommonService.ps1` — PowerShell scaffold generator
- `_templates/service-template/` — Standard folder template for new services
- `Orbit Trust/` — Dedicated Orbit Trust module (scaffolded, not yet implemented)
- `Orbit Audit/` — (Not yet created — future service)
- `Orbit Notifications/` — (Not yet created — future service)

**Standard layout verified**:
```
<Service Name>/
  README.md
  docs/                 Architecture, decisions, runbooks and implementation notes
  src/
    backend/            API/server implementation
    frontend/           Optional service-owned administration UI
    sdks/               Optional typed client libraries
  tests/
    unit/
    integration/
  contracts/            OpenAPI, event schemas and public contracts
  integrations/         Adapters for individual ORBIT products
  deployment/           Containers, hosting and environment manifests
  scripts/              Safe developer and operations scripts
  operations/           Monitoring, backup, recovery and support runbooks
```

---

## 2. Orbit Trust Module (Scaffold Only)

**Path**: `E:\Common Services\Orbit Trust`

**Folder structure** (scaffolded, empty source):

```
Orbit Trust/
├── README.md                                                  ✅ Complete
├── docs/
│   ├── ARCHITECTURE.md                                      ✅ Complete
│   ├── ARCHITECTURE_AUDIT_AND_INTEGRATION_PLAN.md          ✅ Complete
│   ├── EXISTING_IMPLEMENTATION_MAP.md                      ✅ Complete
│   ├── IMPLEMENTATION_STATUS.md                            ✅ Complete
│   └── BASELINE_INSPECTION.md                              ⭐ Just created
├── src/
│   └── backend/
│       └── src/
│           ├── Orbit.Trust.Api/                           ✅ Empty project folder
│           ├── Orbit.Trust.Application/                   ✅ Empty project folder
│           ├── Orbit.Trust.Domain/                        ✅ Empty project folder
│           └── Orbit.Trust.Infrastructure/                ✅ Empty project folder
├── sdks/
│   ├── dotnet/                                            ✅ Empty directory
│   └── typescript/                                        ✅ Empty directory
├── contracts/                                             ✅ Empty directory
├── integrations/
│   └── ORBIT_INSTA_WEBSITE/
│       └── README.md                                      ✅ Complete (legacy integration)
├── deployment/                                            ✅ Empty directory
├── scripts/                                               ✅ Empty directory
├── operations/                                            ✅ Empty directory
└── tests/
    ├── unit/                                              ✅ Empty directory
    └── integration/                                       ✅ Empty directory
```

**Documentation status**:
| File | Status | Notes |
|---|---|---|
| `README.md` | ✅ Complete | Service description, planned responsibilities, technical direction, folder map, production rule |
| `docs/ARCHITECTURE.md` | ✅ Complete | Architecture direction: service boundary, tenant context, product config, adapters, consent basis, security baseline, backend layering, failure handling, data minimisation, child data workflows |
| `docs/ARCHITECTURE_AUDIT_AND_INTEGRATION_PLAN.md` | ✅ Complete | Comprehensive audit and integration plan mapping MunimG DPDP compliance to Orbit Trust design |
| `docs/EXISTING_IMPLEMENTATION_MAP.md` | ✅ Complete | Maps existing ORBIT INSTA privacy implementation; documents why those files weren't moved (production dependency) |
| `docs/IMPLEMENTATION_STATUS.md` | ✅ Complete | Records setup completed; lists what's not yet implemented |
| `docs/BASELINE_INSPECTION.md` | ⭐ Just created | This report — baseline inspection of existing environment |

**Source code status**: All `.NET` projects empty (folder structure only, no `.csproj` or source files). All TypeScript SDK directories empty.

---

## 3. Existing ORBIT INSTA Website Implementation

**Path**: `E:\ORBIT_INSTA_WEBSITE`

**Technology stack**:
- **Framework**: Astro (`^7.4.14`)
- **Cloudflare Workers**: `^14.4.10` via `@astrojs/cloudflare`
- **D1 Database**: Cloudflare D1 (SQLite-based serverless database)
- **HTTP client**: `jose` (`^6.2.19`) for JWT handling
- **Package manager**: npm

**Routes and endpoints**:

| Path | Function | Notes |
|---|---|---|
| `src/pages/api/privacy-request.ts` | POST — Privacy request intake | Validates form, saves to D1 `privacy_requests` table, returns `OI-PR-XXXXXXXX` reference |
| `src/pages/api/contact.ts` | POST — Contact form + consent event | Saves `contact_submissions` + `privacy_consent_events` to D1 |
| `src/pages/api/admin/products.ts` | GET/PUT/DELETE — Product CMS management | Admin-only; requires `locals.adminEmail` |
| `src/pages/api/admin/contact-submissions.ts` | GET/PATCH — Contact submission admin workflow | Status update endpoint |
| `src/pages/privacy.astro` | GET — Public privacy centre page | Notice display, links to request forms |

**D1 database schema** (from `migrations/0003_dpdp_privacy.sql`):

| Table | Key columns | Purpose |
|---|---|---|
| `contact_submissions` | `privacy_notice_version`, `privacy_consent_at`, `privacy_consent_purpose` | Contact form entries with consent tracking |
| `privacy_consent_events` | `id`, `submission_id`, `notice_version`, `purpose`, `action`, `source`, `recorded_at` | Consent give/withdrawal event log |
| `privacy_requests` | `id`, `reference_code`, `full_name`, `email`, `phone`, `request_type`, `request_details`, `status`, `submitted_at`, `verified_at`, `resolved_at`, `resolution_note` | Privacy request intake and workflow |
| `products` | `slug`, `display_order`, `status`, `app_url`, `open_app_enabled`, `published`, `content_json`, `updated_at` | CMS product directory |

**Cloudflare Worker configuration** (`wrangler.jsonc`):
- Workers Dev mode: enabled
- Routes: `orbitinsta.in/*`, `www.orbitinsta.in/*`, `preview.orbitinsta.in`
- D1 binding: `CONTENT_DB` → `orbit-insta-content` database
- Migrations dir: `migrations`
- Compatibility flags: `nodejs_compat`, `global_fetch_strictly_public`

**Legal/Compliance context** (from `docs/DPDP_IMPLEMENTATION_RUNBOOK.md`):
- DPDP Act 2025 commencement: Initial commenced 13 Nov 2025
- Section 6(9) + Rule 4 consent withdrawal commenced 13 Nov 2026
- Main substantive commencement: 13 May 2027
- Cloudflare D1: APAC primary (observed Singapore)
- Seven-day Worker Logs retention — insufficient for one-year statutory requirement
- No verified customer-deletion API
- BUSY connector creates data processing blind spot (DPDP §8(2) processor obligation gap)

**Files that must NOT be moved/deleted**:
- `src/pages/privacy.astro`
- `src/pages/api/privacy-request.ts`
- `src/pages/api/contact.ts`
- `src/scripts/privacy-forms.ts`
- `src/data/privacy.ts`
- `migrations/0003_dpdp_privacy.sql`
- `scripts/privacy-requests.ps1`
- `docs/DPDP_IMPLEMENTATION_RUNBOOK.md`
- `docs/DPDP_WEBSITE_DATA_MAP.md`

---

## 4. ORBIT INSTA DPDP Migration Mapping

**Mapping summary** (from `docs/ARCHITECTURE_AUDIT_AND_INTEGRATION_PLAN.md`):

| ORBIT INSTA Component | DPDP-Relevant Functionality | Orbit Trust Mapping |
|---|---|---|
| `PERSONAL_DATA_INVENTORY.md` | 11 personal data categories across 5 services | Orbit Trust stores request metadata and policy references — NOT application personal data |
| `ACCOUNT_DELETION_GAP_ANALYSIS.md` | 12 DPDP deletion requirements assessed; partial customer delete | Orbit Trust provides deletion workflow orchestrator with re-verification, impact preview, explicit final authorization |
| `SECURITY_GAP_ANALYSIS.md` | 15 security categories, 28 findings; CORS misconfiguration (HIGH); refresh token revocation not integrated (HIGH) | Orbit Trust security baseline: HTTPS, server-to-server auth, least-privilege scopes, append-only audit trail, idempotency, no raw personal data in logs |
| `PROCESSOR_AND_VENDOR_INVENTORY.md` | 12 processor/vendor categories, 0 DPAs executed; BUSY connector gap | Orbit Trust processor/vendor registry with DPA evidence tracking; BUSY marked "not applicable — hidden add-on" |
| `DPDP_REMEDIATION_ROADMAP.md` | P0-P3 prioritized remediation roadmap (~155 pd) | Orbit Trust roadmap integration: phased implementation with legal review gates |
| `DPDP_LEGAL_CORRECTIONS_AND_RECONCILIATION.md` | 7-phase legal corrections; all 12 DPDP Act Sections (4-13) corrected | Orbit Trust legal coordination: notice versioning, retention rule mapping, DPDP §8(7) vs GST Law coordination |
| `INDIA_DPDP_2025_COMPLIANCE_AUDIT.md` | High-level summary tying all findings together | Orbit Trust integration reference summary |

**Legal provision mapping** (key items):

| DPDP Provision | MunimG Status | Orbit Trust Design |
|---|---|---|
| **Section 8(7)** — Erasure subject to lawful retention | GST Law 7-year retention overrides DPDP erasure for financial records | Core coordination: Orbit Trust flags statutory retention categories; products retain financial records per GST law |
| **Section 6(9)** — Consent withdrawal (commenced 13 Nov 2026) | No automated mechanism; consent-based data must not auto-delete statutory records | Orbit Trust consent withdrawal workflow: classifies data by processing basis, stops consent-dependent processing, retains legitimate purpose data |
| **Rule 4** — Notice and consent | Notice versioning and purpose modelling designed | Orbit Trust notice version registry per product/tenant |
| **Rule 5** — Data subject rights | Rights-request workflow designed | Orbit Trust rights-request intake with adapter pattern |
| **Rule 8** — Retention and erasure | No expiry policy documented for backups | Orbit Trust retention coordination with product adapters; backup expiry policy (P1.8) |

**Commencement timeline**:
- Initial commencement: 13 Nov 2025 — Some provisions commence
- Section 6(9) + Rule 4 commencement: 13 Nov 2026 — Consent withdrawal operational
- Main substantive commencement: 13 May 2027 — Core DPDP provisions enforceable

**Standard API contract for integrating applications** (from `docs/ARCHITECTURE_AUDIT_AND_INTEGRATION_PLAN.md`):
- Base URL: `https://orbit-trust.munimg.com/api/v1`
- Common headers: `Authorization: Bearer <service-jwt>`, `X-Correlation-ID: <uuid>`, `X-Product-Code: <code>`, `X-Tenant-ID: <id>`
- Versioned base path: `/api/v1`

---

## 5. Identified Integration Dependencies

**ORBIT INSTA Website → Orbit Trust dependencies** (current, must remain):

1. **D1 database** — ORBIT INSTA website's Cloudflare Workers read/write to D1 `orbit-insta-content`. Orbit Trust must use PostgreSQL, not D1.

2. **Privacy request intake** — `POST /src/pages/api/privacy-request.ts` saves to D1 `privacy_requests` table. Orbit Trust will eventually replace this through the integration adapter.

3. **Contact form + consent events** — `POST /src/pages/api/contact.ts` saves to D1 `contact_submissions` and `privacy_consent_events`. Orbit Trust will eventually replace this.

4. **Product CMS management** — `src/pages/api/admin/products.ts` manages product directory in D1. Orbit Trust will eventually replace this.

5. **Cloudflare Worker routes** — `wrangler.jsonc` defines routes for `orbitinsta.in/*`. These are Worker-side and must remain.

6. **Privacy request operator workflow** — `scripts/privacy-requests.ps1` is a PowerShell guard for operators. Orbit Trust will provide a web-based replacement.

7. **Notice version `2026-12-04-v2`** — Hardcoded in `src/data/privacy.ts`. Orbit Trust will make this configurable.

8. **JWT/jose integration** — `jose` (`^6.2.19`) used for Cloudflare Access/compat. Orbit Trust will use OAuth 2.0 / OpenID Connect.

---

## 6. Identified Missing Functionality (Orbit Trust — Currently Empty)

The following capabilities exist in the ORBIT INSTA website but are NOT yet in Orbit Trust:

| Capability | ORBIT INSTA Implementation | Orbit Trust Status |
|---|---|---|
| Consent capture/receipts | Contact form saves consent event to D1 | ❌ Not implemented |
| Consent withdrawal | `scripts/privacy-requests.ps1` manual operator workflow | ❌ Not implemented |
| Data subject rights requests | `privacy-request.ts` POST + D1 storage | ❌ Not implemented |
| Impact preview for erasure | Manual PowerShell workflow | ❌ Not implemented |
| Identity verification (OTP) | PowerShell workflow with identity confirmed | ❌ Not implemented |
| Multi-tenant isolation | Not applicable (single-product D1) | ❌ Not implemented |
| Product-specific access scopes | Not applicable | ❌ Not implemented |
| OAuth 2.0 / OpenID Connect | Not applicable (Cloudflare Workers) | ❌ Not implemented |
| Role-based access control | Admin routes with `locals.adminEmail` | ❌ Not implemented |
| Audit event persistence | Manual logging via `cms_audit_log` | ❌ Not implemented |
| SDKs (.NET/TypeScript) | Not available | ❌ Not implemented |
| OpenAPI/Contracts | Not available | ❌ Not implemented |
| Docker Compose deployment | Not available | ❌ Not implemented |
| Health checks | Not available | ❌ Not implemented |
| Rate limiting | Not applicable | ❌ Not implemented |
| Tenant/organization isolation | Not applicable (single-tenant D1) | ❌ Not implemented |
| Privacy notice version registry | Hardcoded `2026-12-04-v2` in `privacy.ts` | ❌ Not implemented |
| Grievance case management | Not implemented in INSTA | ❌ Not implemented |
| Retention policies | Not implemented in INSTA | ❌ Not implemented |
| Data inventory | `PERSONAL_DATA_INVENTORY.md` analysis only | ❌ Not implemented |
| Processor/vendor registry | `PROCESSOR_AND_VENDOR_INVENTORY.md` analysis only | ❌ Not implemented |

---

## 7. Risks and Recommended Migration Sequence

### Risks

| Risk | Severity | Mitigation |
|---|---|---|
| **D1 → PostgreSQL data migration loss** | High | Migrate metadata only; preserve application personal data in product-owned stores. Shadow-read during transition. |
| **Breaking ORBIT INSTA website** | Critical (constraint 1) | Keep D1 and website intact until adapter passes end-to-end tests. Switch traffic gradually, not automatically. |
| **Tenant isolation gaps** | High | Enforce tenant context from verified identity claims, never trust request body. Implement RLS at database level. |
| **Consent withdrawal auto-deletion** | High | Never auto-delete statutory records (GST 7-year hold). Explicitly classify processing basis per consent. |
| **CORS misconfiguration** | Medium | Follow the MunimG security baseline: restrict CORS to known origins only. Document in security architecture. |
| **Refresh token revocation not integrated** | High | Implement revocation workflow in Orbit Trust; coordinate with identity-access service. |
| **BUSY processor gap (DPDP §8(2))** | Medium | Document as known exception; Orbit Trust registry tracks DPA status; no core dependency. |
| **Backup retention policy missing** | Medium | Document P1.8 backup expiry; implement gradual rollout. |
| **Legal review gate not passed** | Critical | All legal interpretations documented separately from software implementation. Obtain legal sign-off before production. |

### Recommended Migration Sequence

| Phase | Action | Owner | Timeline |
|---|---|---|---|
| **0** | Baseline inspection (completed) | OpenCode | 2026-12-04 |
| **1** | Set up .NET 10 solution with EF Core + PostgreSQL | Development | 2026-12-04 → 2026-12-08 |
| **2** | Implement domain model and database context | Development | 2026-12-08 → 2026-12-12 |
| **3** | Implement authentication (OAuth 2.0 / OpenID Connect) | Security | 2026-12-12 → 2026-12-18 |
| **4** | Implement consent management API | Privacy | 2026-12-18 → 2026-12-24 |
| **5** | Implement privacy rights-request API | Privacy | 2026-12-24 → 2027-01-05 |
| **6** | Build ORBIT INSTA integration adapter | Integration | 2027-01-05 → 2027-01-19 |
| **7** | Shadow-read testing: adapter calls Orbit Trust API from ORBIT INSTA Worker | QA | 2027-01-19 → 2027-01-25 |
| **8** | End-to-end test: ORBIT INSTA → Orbit Trust → DPDP workflows | QA | 2027-01-25 → 2027-02-01 |
| **9** | Migration: transition ORBIT INSTA from D1 to Orbit Trust adapter | Production | 2027-02-01 → 2027-02-15 |
| **10** | Final cutover and rollback verification | Production | 2027-02-15 → 2027-02-22 |

---

## 8. DotNET/PostgreSQL/Docker Availability

| Service | Status | Details |
|---|---|---|
| .NET 10 SDK | ✅ Available | Version 10.0.404 |
| `dotnet-ef` (EF Core tools) | ✅ Available | Version 10.0.14 |
| Docker | ✅ Available | 29.9.3; PostgreSQL containers running on ports 5432, 5433, 5434, 5436 |
| PostgreSQL | ✅ Available | Multiple instances via Docker (postgres:16-alpine, postgres:15-alpine) |
| PowerShell | ✅ Available | 5.0+ (New-CommonService.ps1 scaffold generator available) |

---

## 9. Git Status

| Repository | Status |
|---|---|
| `E:\Common Services\Orbit Trust` | Initial commit scaffold only; no source code committed |
| `E:\ORBIT_INSTA_WEBSITE` | Active production website; DPDP implementation in place |
| `E:\Common Services` | Root commit; templates and generator in place |

**No uncommitted changes detected in Orbit Trust** (scaffold only, no source files).

---

## 10. Summary

The ORBIT Trust module is **scaffolded but unimplemented**. The folder structure and documentation conventions from Common Services are in place, but:

- ✅ Common Services root and standard layout verified
- ✅ PowerShell scaffold generator verified
- ✅ ORBIT INSTA DPDP implementation mapped and documented
- ✅ All existing ORBIT INSTA files identified and preserved (not moved/deleted)
- ✅ .NET 10 SDK, EF Core tools, Docker all available
- ✅ PostgreSQL available via Docker
- ❌ No .NET source code in any Orbit Trust project
- ❌ No database context, entities, or migrations
- ❌ No authentication or authorization
- ❌ No consent, notice, or rights-request workflows
- ❌ No SDK packages
- ❌ No integration adapter for ORBIT INSTA
- ❌ No OpenAPI contracts or Swagger documentation
- ❌ No Docker Compose development setup
- ❌ No unit or integration tests

**Next Phase**: PHASE 1 — Establish independent project architecture with modular-monolith structure, create solution files, and set up the project build infrastructure.