# ORBIT Trust — DPDP Service Architecture Audit & MunimG Integration Plan

## Revision History

| Date | Version | Description |
|---|---|---|
| 2026-12-04 | 0.1 | Initial architecture audit and integration plan |

---

## 1. Existing ORBIT Trust Architecture Audit

### 1.1 Folder Structure inspection (`E:\Common Services\Orbit Trust`)

```
Orbit Trust/
├── contracts/          # To be populated with OpenAPI/versioned API contracts
├── deployment/         # Deployment pipelines and Helm/charts (planned)
├── docs/               # Documentation — SEE BELOW
├── integrations/       # Consumer integrations (ORBIT INSTA WEBSITE)
├── operations/         # Operations runbooks (planned)
├── scripts/            # Operational scripts (planned)
├── src/
│   └── backend/
│       └── src/
│           ├── Orbit.Trust.Api/          # Empty — HTTP entry point (planned)
│           ├── Orbit.Trust.Application/    # Empty — use cases and orchestration (planned)
│           ├── Orbit.Trust.Domain/       # Empty — domain model and rules (planned)
│           └── Orbit.Trust.Infrastructure/ # Empty — persistence, providers and adapters (planned)
│       └── sdks/                         # To be populated with typed consumer clients
├── tests/
│   ├── integration/  # To be populated with integration tests
│   └── unit/         # To be populated with unit tests
└── README.md           # Service scaffold description and planning
```

### 1.2 Documentation Inventory

| File | Status | Content |
|---|---|---|
| `docs/ARCHITECTURE.md` | ✅ Complete | Architecture direction: service boundary, tenant context, product config, adapters, consent basis, security baseline, backend layering, failure handling, data minimisation, child data workflows |
| `docs/EXISTING_IMPLEMENTATION_MAP.md` | ✅ Complete | Maps existing ORBIT INSTA privacy implementation at `E:\ORBIT_INSTA_WEBSITE`; documents why those files weren't moved (production dependency) |
| `docs/IMPLEMENTATION_STATUS.md` | ✅ Complete | Records setup completed; lists what's not yet implemented (.NET projects, domain model, auth, OpenAPI, notice/consent workflows, product adapter, tests) |
| `docs/ARCHITECTURE_AUDIT_AND_INTEGRATION_PLAN.md` | ✅ **NEW** | This document — comprehensive audit and integration plan for MunimG |
| `integrations/ORBIT_INSTA_WEBSITE/README.md` | ✅ Complete | Legacy integration remains live; Orbit Trust adapter not yet implemented; target integration pattern documented |
| `README.md` | ✅ Complete | Service description, planned responsibilities, technical direction, folder map, production rule |

### 1.3 Source Code Inventory (All projects empty — scaffold only)

| Project | Status | Planned Responsibility |
|---|---|---|
| `Orbit.Trust.Api` | Empty | HTTP entry point, versioned REST API (`/api/v1`), OpenAPI contract |
| `Orbit.Trust.Application` | Empty | Use cases and orchestration, rights-request workflow, consent management |
| `Orbit.Trust.Domain` | Empty | Domain model, entities, invariants, privacy policy aggregate |
| `Orbit.Trust.Infrastructure` | Empty | PostgreSQL persistence, external provider adapters, signed webhook handling |
| `sdks/` | Empty | Typed consumer clients for .NET and TypeScript |

### 1.4 Existing Functionality Inventory (From ORBIT INSTA Website at `E:\ORBIT_INSTA_WEBSITE`)

| Component | Status | DPDP-relevant functionality |
|---|---|---|
| `src/pages/privacy.astro` | ✅ Live | Public privacy centre page — notice display, links to request forms |
| `src/pages/api/privacy-request.ts` | ✅ Live | Privacy-request intake endpoint — POST privacy requests to Cloudflare Worker |
| `src/scripts/privacy-forms.ts` | ✅ Live | Client behaviour for privacy request forms |
| `src/scripts/contact-form.ts` | ✅ Live | Contact form client behaviour (not DPDP-specific) |
| `src/data/privacy.ts` | ✅ Live | Notice version and privacy request types/labels |
| `migrations/0003_dpdp_privacy.sql` | ✅ Live | D1 schema migration for privacy request records |
| `scripts/privacy-requests.ps1` | ✅ Live | Guarded operator workflow for processing privacy requests |
| `docs/DPDP_IMPLEMENTATION_RUNBOOK.md` | ✅ Live | Operational runbook for DPDP implementation |

These files are **not** moved into Orbit Trust; they remain as the existing ORBIT INSTA consumer implementation.

---

## 2. DPDP Compliance Mapping

### 2.1 MunimG DPDP 2025 Compliance Audit Summary

| Audit Artifact | Key Finding | Orbit Trust Mapping |
|---|---|---|
| `PERSONAL_DATA_INVENTORY.md` | 11 personal data categories across 5 services (name, email, mobile, address, credentials, employee info, customer/supplier data, financial data, IP/device info, uploaded files, logs/backups) | Orbit Trust stores request metadata and policy references — NOT application personal data |
| `ACCOUNT_DELETION_GAP_ANALYSIS.md` | 12 DPDP deletion requirements assessed; partial customer delete with dependency checks; no automated data export API | Orbit Trust provides deletion workflow orchestrator with re-verification, impact preview, explicit final authorization |
| `SECURITY_GAP_ANALYSIS.md` | 15 security categories, 28 verified unique findings; CORS misconfiguration (HIGH); refresh token revocation not integrated into deletion flow (HIGH) | Orbit Trust security baseline: HTTPS, server-to-server auth, least-privilege scopes, append-only audit trail, idempotency, no raw personal data in logs |
| `PROCESSOR_AND_VENDOR_INVENTORY.md` | 12 processor/vendor categories, 0 DPAs executed; BUSY connector creates data processing blind spot | Orbit Trust processor/vendor registry with DPA evidence tracking; BUSY marked as hidden add-on, not core dependency |
| `DPDP_REMEDIATION_ROADMAP.md` | P0-P3 prioritized remediation roadmap (~155 pd); legal review dependencies P0.3 (statutory retention) and P2.5 (DPIA trigger) | Orbit Trust roadmap integration: phased implementation with legal review gates |
| `DPDP_LEGAL_CORRECTIONS_AND_RECONCILIATION.md` | 7-phase legal corrections and reconciliation; all 12 DPDP Act Sections (4-13) corrected; commencement timeline: 13 Nov 2025, 13 Nov 2026, 13 May 2027 | Orbit Trust legal coordination: notice versioning, retention rule mapping, DPDP §8(7) vs GST Law coordination |
| `INDIA_DPDP_2025_COMPLIANCE_AUDIT.md` | High-level summary tying all findings together | Orbit Trust integration reference summary |

### 2.2 Legal Provision Mapping

| DPDP Provision | MunimG Status | Orbit Trust Design |
|---|---|---|
| **Section 8(7)** — Erasure subject to lawful retention | ✅ GST Law 7-year retention overrides DPDP erasure for financial records | Core coordination: Orbit Trust flags statutory retention categories; products retain financial records per GST law |
| **Section 8(2)** — Processor obligations | ⚠️ BUSY integration gap; no DPAs executed | Orbit Trust processor/vendor registry tracks DPA status; BUSY marked "not applicable — hidden add-on" |
| **Section 8(3/5)** — Data quality/completeness/authentication | ⚠️ IP/anonymization after 3 years best practice | Orbit Trust audit evidence retention: 3 years identity audit, 7 years accounting audit, then anonymization |
| **Section 6(9)** — Consent withdrawal (commenced 13 Nov 2026) | ⚠️ No automated mechanism; consent-based data must not auto-delete statutory records | Orbit Trust consent withdrawal workflow: classifies data by processing basis, stops consent-dependent processing, retains legitimate purpose data |
| **Section 12** — Erasure right | ✅ User erasure request workflow designed | Orbit Trust rights-request intake and workflow foundation |
| **Section 13** — Grievance redressal | ⚠️ Grievance mechanism not implemented | Orbit Trust grievance case management design |
| **Rule 4** — Notice and consent | ✅ Notice versioning and purpose modelling designed | Orbit Trust notice version registry per product/tenant |
| **Rule 5** — Data subject rights | ✅ Rights-request workflow designed | Orbit Trust rights-request intake with adapter pattern |
| **Rule 8** — Retention and erasure | ⚠️ No expiry policy documented for backups | Orbit Trust retention coordination with product adapters; backup expiry policy (P1.8) |

### 2.3 Commencement Timeline Distinction

| Milestone | Date | Orbit Trust Design Implication |
|---|---|---|
| **Initial commencement** | 13 Nov 2025 | Some provisions commence; audit must distinguish current vs. future |
| **Section 6(9) + Rule 4 commencement** | 13 Nov 2026 | Consent withdrawal operational; DPIA triggers apply |
| **Main substantive commencement** | 13 May 2027 | Core DPDP provisions enforceable; full compliance roadmap must be complete |

**Orbit Trust design**: All workflows distinguish between currently effective provisions and future commencement dates. No workflow assumes 2027 enforceability before design time. Legal review dependencies (P0.3, P2.5) are explicitly documented.

---

## 3. Shared Service Architecture

### 3.1 Core Design Principles

| Principle | Design Decision |
|---|---|
| **Data ownership** | Personal data stays in owning application (MunimG services). Orbit Trust stores metadata, policy references, and minimum verification evidence |
| **Product-specific configuration** | Notice versions, processing purposes, language variants, data categories, role classification, and retention rules are configurable per application and tenant |
| **Service-as-platform** | Orbit Trust provides versioned API and SDKs; each product has its own authenticated service identity and permissions |
| **Adapter pattern** | Product adapters translate Orbit Trust contracts into product-specific operations (data discovery, export, correction, restriction, erasure). Rights request must not be marked complete merely because Orbit Trust stored the request |
| **Minimisation** | Orbit Trust keeps central records to the minimum needed for configuration, receipts, workflow and audit. Product data exports and erasure performed by owning product adapter |
| **Versioned contracts** | All API contracts are versioned (`/api/v1`, `/api/v2`, etc.). Backward compatibility maintained |
| **Append-only audit trail** | Sensitive administrative and rights-request actions are recorded in append-only audit trail; never overwritten |
| **Failure isolation** | Orbit Trust unavailability must not globally block unrelated product operations. Signed-receipt caching, event retries, dead-letter handling, reconciliation and operator alerts designed before production |

### 3.2 Multi-Tenant Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                    MUNIMG ERP (Multiple Instances)                │
├───────────────────────┬───────────────────────┬─────────────────────┤
│  Identity-Access      │  Organization-Company │  Sales              │
│  Service (users,      │  Service (orgs, cos,  │  Service (customers, │
│   refresh tokens,     │   FY, vouchers,       │   orders, invoices) │
│   OTP, devices)       │   ledger, accounts)   │                     │
├───────────────────────┼───────────────────────┼─────────────────────┤
│  Inventory Service    │  Purchase Service     │  Desktop App        │
│   (stock, batches,    │   (suppliers, POs,    │   (BUSY add-on,      │
│   movements, godowns)  │   payments, stock)    │   Windows COM/Jet) │
└───────────────────────┴───────────────────────┴─────────────────────┘
                              │
                              ▼
                      ┌─────────────────────┐
                      │   ORBIT TRUST SERVICE │
                      │  (Central DPDP Service)│
                      │                       │
                      │ • Privacy notice registry│
                      │ • Consent receipts      │
                      │ • Rights-request workflow│
                      │ • Grievance case mgmt   │
                      │ • Retention orchestration│
                      │ • Processor/vendor register│
                      │ • Signed webhooks       │
                      │ • Audit evidence        │
                      └─────────────────────┘
```

### 3.3 Each Application Has Its Own Authenticated Service Identity

| Application | Service Identity | Scopes/Permissions | Orbit Trust Interaction |
|---|---|---|---|
| **Identity-Access** | `munimg.identity-access/v1` | `users.read`, `users.delete-request`, `users.view-deletion-preview` | Orbit Trust stores deletion request metadata, not user rows |
| **Organization-Company** | `munimg.org-company/v1` | `companies.read`, `financial-years.read`, `vouchers.read` | Orbit Trust stores retention classifications, not financial records |
| **Sales** | `munimg.sales/v1` | `customers.read`, `customers.delete-request`, `invoices.read` | Orbit Trust stores deletion request IDs and status, not customer rows |
| **Purchase** | `munimg.purchase/v1` | `suppliers.read`, `purchase-orders.read`, `payments.read` | Orbit Trust stores deletion request metadata, not supplier rows |
| **Inventory** | `munimg.inventory/v1` | `stock-items.read`, `stock-movements.read`, `batches.read` | Orbit Trust stores retention policy references, not stock data |
| **Desktop** | `munimg.desktop/v1` | `financial-years.restore`, `archival-backups.read` | Orbit Trust coordinates 15-day FY restoration temp access |

**Service identity authentication**: Orbit Trust uses scoped service credentials (OAuth2 client credentials flow) or mutual TLS. No secrets in browser code. Each application presents a valid JWT or mTLS certificate when calling Orbit Trust APIs.

### 3.4 Standard API Contract for Integrating Applications

**Base URL**: `https://orbit-trust.munimg.com/api/v1` (versioned)

**Common Headers**:
- `Authorization: Bearer <service-jwt>` — OAuth2 client credentials
- `X-Correlation-ID: <uuid>` — request tracing
- `X-Product-Code: <code>` — product identifier (e.g., "munimg-sales")
- `X-Tenant-ID: <id>` — tenant identifier

**Versioned Base Path**: `/api/v1` (v2 planned after initial release)

#### 3.4.1 Health Check

```
GET /api/v1/healthz
```
- 200 OK if service operational
- 503 if degraded

#### 3.4.2 Privacy Notice Registry

```
GET /api/v1/notices — List all active notices with version, product codes, tenant scopes
POST /api/v1/notices — Register a new notice version (admin)
GET /api/v1/notices/{notice_id} — Get notice details by ID
```

#### 3.4.3 Consent Capture and Withdrawal

```
POST /api/v1/consents — Create a consent receipt
  Body: {
    "product_code": "munimg-sales",
    "tenant_id": "tenant-123",
    "user_id": "user-uuid",
    "purpose": "invoice-processing",  // or "direct-marketing", etc.
    "basis": "consent" | "legitimate-interest" | "legal-obligation",
    "notice_version": "v1.0",
    "ip_address": "string",
    "user_agent": "string",
    "expires_at": "optional datetime"
  }

DELETE /api/v1/consents/{consent_id} — Withdraw consent
  Returns: {
    "status": "withdrawn",
    "action_on_consent_based_data": "stopped_or_retained",
    "retention_basis": "statutory_hold" | "legitimate_purpose" | "none",
    "notified_user": true
  }

GET /api/v1/consents/{user_id} — Check user's consent status per product
```

#### 3.4.4 Data Subject Rights Request Intake

```
POST /api/v1/rights-requests — Submit a new rights request
  Body: {
    "product_code": "munimg-sales",
    "tenant_id": "tenant-123",
    "user_id": "user-uuid",
    "request_type": "erasure" | "rectification" | "restriction" | "portability" | "grievance",
    "contact_method": "email" | "mobile" | "post",
    "stated_purpose": "optional string",
    "consent_withdrawal": false  // true if linked to consent withdrawal
  }

GET /api/v1/rights-requests/{request_id} — Check request status
PUT /api/v1/rights-requests/{request_id} — Update request status (orbit-trust-admin only)
DELETE /api/v1/rights-requests/{request_id} — Cancel request (before authorization)

Status enum: REQUESTED → IDENTITY_VERIFIED → IMPACT_REVIEW_PENDING → AUTHORIZED → PROCESSING → COMPLETED/CANCELLED/REJECTED
```

#### 3.4.5 Grievance Case Management

```
POST /api/v1/grievances — Submit a new grievance
  Body: {
    "product_code": "munimg-sales",
    "tenant_id": "tenant-123",
    "user_id": "user-uuid" | null,  // null for anonymous
    "category": "data_processing" | "privacy" | "security" | "other",
    "description": "free text",
    "requested_resolution": "optional string"
  }

GET /api/v1/grievances/{grievance_id} — Check grievance status
PUT /api/v1/grievances/{grievance_id} — Update grievance (admin only)
GET /api/v1/grievances — List grievances (product-scoped, admin role required)
```

#### 3.4.6 Retention and Erasure Orchestration

```
POST /api/v1/retention/coordinate — Coordinate retention erasure across products
  Body: {
    "user_id": "user-uuid",
    "product_codes": ["munimg-sales", "munimg-org-company"],
    "request_id": "orbit-request-uuid",
    "erasable_categories": ["user_profile", "refresh_tokens", "devices"],
    "retained_categories": ["journal_vouchers", "payment_vouchers", "financial_years"],
    "legal_basis": "GST_Law_Section_36/44, DPDP_Section_8(7)",
    "ownership_transfer_required": true/false
  }

GET /api/v1/retention/policy/{category} — Get retention policy for a data category
```

#### 3.4.7 Processor/Vendor Registry

```
GET /api/v1/processors — List all registered processors with DPA status
POST /api/v1/processors — Register a new processor
GET /api/v1/processors/{processor_id} — Get processor details
PUT /api/v1/processors/{processor_id} — Update DPA status
```

#### 3.4.8 Audit Evidence

```
GET /api/v1/audit/evidence/{request_id} — Get audit evidence for a rights request
POST /api/v1/audit/evidence — Upload audit evidence (admin only)
```

---

## 4. Application Integration Matrix

### 4.1 MunimG Services → Orbit Trust Integration Mapping

| MunimG Service | Orbit Trust API Calls | Data Kept in MunimG | Data Sent to Orbit Trust | Integration Complexity |
|---|---|---|---|---|
| **Identity-Access** | `POST /rights-requests`, `GET /consents`, `POST /consents/{id}` | `users` table rows, `password_hash`, `refresh_tokens`, `OTP verifications` | Deletion request metadata, consent receipts, request status | **Low** — metadata only; user data stays in identity-access |
| **Organization-Company** | `POST /retention/coordinate`, `GET /retention/policy` | `organizations`, `companies`, `financial_years`, `journal_vouchers`, `payment_vouchers`, `receipt_vouchers`, `contra_vouchers`, `ledger_accounts`, `chart_of_accounts` | Retention classifications, coordination tokens, legal basis references | **Medium** — financial records retained per GST law; Orbit Trust coordinates but doesn't store |
| **Sales** | `POST /rights-requests`, `GET /notices`, `DELETE /consents/{id}` | `customers`, `quotations`, `sales_orders`, `sales_invoices`, `credit_notes`, `receipts`, `deliveries` | Erasure request metadata, consent status, impact preview classifications | **Medium** — customer data has conditional deletability; Orbit Trust tracks requests |
| **Purchase** | `POST /rights-requests`, `GET /retention/policy`, `POST /retention/coordinate` | `suppliers`, `purchase_orders`, `purchase_invoices`, `debit_notes`, `payments`, `bank_accounts` | Erasure request metadata, retention policy references | **Medium** — supplier data conditional on related records |
| **Inventory** | `GET /retention/policy`, `POST /retention/coordinate` | `godowns`, `stock_items`, `stock_movements`, `batches`, `stock_transfers`, `stock_adjustments`, `physical_verifications` | Retention policy references only | **Low** — primarily organizational data |
| **Desktop** | `POST /retention/coordinate`, `GET /audit/evidence` | Desktop app data, BUSY integration data, archival backups | FY restoration coordination, 15-day temp access tracking | **Medium** — BUSY add-on requires special handling |

### 4.2 Integration Flow: Data Subject Erasure Request

```
┌─────────────────────────────────────────────────────────────────┐
│                    USER INITIATES ERASURE REQUEST               │
│  1. User clicks "Delete Account" in MunimG Desktop/UI           │
└───────────────────────▲─────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    ORBIT TRUST RECEIVES REQUEST                 │
│  2. POST /api/v1/rights-requests                               │
│     Body: {product_code, tenant_id, user_id, request_type: erasure}│
│  3. Orbit Trust returns request_id and initial status REQUESTED │
└───────────────────────▲─────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    IDENTITY VERIFICATION                        │
│  4. MunimG identity-access service verifies user identity        │
│     • Fresh OTP to registered mobile/email                      │
│     • OTP verification via Orbit Trust or product API            │
│  5. Orbit Trust updates status to IDENTITY_VERIFIED              │
│     • Stores verification timestamp, method                     │
└───────────────────────▲─────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    IMPACT PREVIEW                               │
│  6. MunimG product adapter classifies erasable vs. retained      │
│     data per DPDP §8(7) and GST Law 7-year hold                │
│  7. Orbit Trust returns impact preview                         │
│     • Erasable: user profile, refresh tokens, devices           │
│     • Retained: journal vouchers, payment vouchers, FY records  │
│     • Legal disclosure: GST 7-year hold acknowledged           │
│  8. MunimG displays preview to user                            │
└───────────────────────▲─────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    EXPLICIT FINAL AUTHORIZATION                │
│  9. User checks box + types phrase + fresh OTP/re-login          │
│ 10. MunimG verifies all three checks                            │
│ 11. Orbit Trust updates status to AUTHORIZED                    │
│ 12. Audit log: authorization event, phrase hash (not plain text)│
└───────────────────────▲─────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    SERVICE-SPECIFIC DELETION ORCHESTRATION      │
│ 13. MunimG product adapters execute controlled deletion         │
│     • Identity-access: revoke tokens, delete OTP entries       │
│     • Organization-company: mark retained data, don't delete   │
│       financial vouchers per GST law                           │
│     • Sales: delete customer if no related records              │
│     • Purchase: delete supplier if no related records          │
│ 14. Orbit Trust tracks orchestration status                     │
│     • Updates request status to PROCESSING → COMPLETED          │
│     • Creates tombstone record: deleted_eligible, retained      │
│ 15. Orbit Trust returns completion evidence                     │
└───────────────────────▲─────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                    POST-DELETION                                  │
│ 16. MunimG generates deletion audit evidence                    │
│ 17. User receives confirmation: eligible data deleted,          │
│     retained data marked per statute, account closure possible  │
│ 18. Orbit Trust request status → COMPLETED                       │
│ 19. 30-day review window; user can report issues                │
└─────────────────────────────────────────────────────────────────┘
```

---

## 5. Consent and Privacy Notice Versioning

### 5.1 Notice Version Registry

Orbit Trust maintains a registry of all privacy notices per product and tenant. Key fields:

| Field | Type | Description |
|---|---|---|
| `notice_id` | UUID | Unique identifier for the notice version |
| `product_code` | String | e.g., "munimg-sales", "munimg-org-company" |
| `tenant_id` | UUID | Tenent identifier |
| `version` | String | e.g., "v1.0", "v1.1", "v2.0" |
| `effective_from` | DateTime | When this notice version becomes effective |
| `effective_until` | DateTime | When this notice version retires (null = current) |
| `processing_purposes` | String[] | e.g., ["invoice-processing", "reporting"] |
| `lawful_bases` | String[] | e.g., ["consent", "legitimate-interest", "legal-obligation"] |
| `data_categories` | String[] | e.g., ["name", "email", "mobile"] |
| `consumer_rights` | String[] | e.g., ["erasure", "rectification", "portability"] |
| `is_current` | Boolean | Whether this is the currently active version |
| `download_url` | String | URL where the full notice text can be retrieved |
| `created_by` | UUID | Admin/user who registered the notice |
| `created_at` | DateTime | Registration timestamp |

### 5.2 Consent Receipt Model

| Field | Type | Description |
|---|---|---|
| `consent_id` | UUID | Unique identifier |
| `user_id` | UUID | MunimG user who gave consent |
| `notice_id` | UUID | The notice version at time of consent |
| `product_code` | String | Which product the consent applies to |
| `tenant_id` | UUID | Tenant identifier |
| `purpose` | String | The specific processing purpose |
| `basis` | String | "consent" | "legitimate-interest" | "legal-obligation" |
| `given_at` | DateTime | When consent was given |
| `ip_address` | String | Source IP (hashed, not raw) |
| `user_agent_hash` | String | Hashed user agent |
| `withdrawn_at` | DateTime | When consent was withdrawn (null = active) |
| `withdrawal_action` | String | "stopped" | "retained_legitimate" | "not_applicable" |
| `audit_trail` | JSON | Append-only log of consent state changes |

### 5.3 Consent Withdrawal Workflow

```
1. User initiates consent withdrawal in product UI
2. Product calls: POST /api/v1/consents/{consent_id}/withdraw
3. Orbit Trust:
   a. Marks consent as withdrawn: withdrawn_at = now()
   b. Determines action_on_consent_based_data:
      - If processed on consent basis: stop further processing
      - If processed on legitimate business purpose: retain, notify user
   c. Returns: {status, action_on_consent_based_data, retention_basis}
4. Product implements action:
   - Stop consent-dependent processing (e.g., marketing emails)
   - Retain legally required records (e.g., invoices, payments)
   - Notify user: "This data is processed per legitimate business purpose, not consent."
5. Audit: action: "consent_withdrawal", resource_id: consent_id, details: categories, action_on_consent_based_data
```

**Critical ERP consideration**: Most MunimG financial data (invoices, payments, receipts, journal vouchers) is processed on legitimate business purpose (GST compliance, accounting), not consent. Consent withdrawal should NOT trigger deletion of these records.

### 5.4 Notice Version Migration

When a notice version is updated:

```
1. New notice version registered in Orbit Trust (effective_from = now)
2. All active consents under old version are identified
3. Users are notified: "Our privacy notice has been updated. Review the new terms."
4. Consent receipts retain the notice_id that was in effect at consent time
5. Future consents use the new notice version
6. Old notice versions retained in archive for audit period (3 years minimum)
7. No retroactive application to data processed under old notice
```

---

## 6. Account Deletion Workflow

### 6.1 Multi-State Deletion Workflow (Orbit Trust + Product Adapters)

```
┌─────────────────────────────────────────────────────────────────┐
│                    DELETION WORKflow STATES                     │
├─────────────────────────────────────────────────────────────────┤
│  REQUESTED      │ User submits deletion request via product API       │
│  IDENTITY_VERIFIED │ Fresh OTP/re-auth verified                     │
│  IMPACT_REVIEW_PENDING │ User views impact preview (erasable vs retained) │
│  AUTHORIZED     │ User checked box + typed phrase + fresh verification │
│  PROCESSING     │ Product adapters execute controlled deletion       │
│  COMPLETED      │ Eligible data deleted; retained data marked         │
│  CANCELLED      │ Request cancelled before irreversible execution      │
│  REJECTED_WITH_REASON │ Verification failed; request rejected             │
│  FAILED_REQUIRES_REVIEW │ Orchestration failed; requires admin review       │
└─────────────────────────────────────────────────────────────────┘
```

### 6.2 Deletion Request API (Orbit Trust)

**POST /api/v1/rights-requests**

| Field | Required | Type | Description |
|---|---|---|---|
| `request_id` | Output | UUID | System-generated request identifier |
| `product_code` | Required | String | MunimG service code (munimg-sales, etc.) |
| `tenant_id` | Required | UUID | Tenant identifier |
| `user_id` | Required | UUID | MunimG user initiating request |
| `request_type` | Required | enum | "erasure" | "rectification" | "restriction" | "portability" | "grievance" |
| `contact_method` | Required | enum | "email" | "mobile" | "post" |
| `stated_purpose` | Optional | String | User's stated reason for request |
| `consent_withdrawal` | Optional | Boolean | True if linked to consent withdrawal |
| `status` | Output | enum | REQUESTED (initial) |
| `verification` | Output | object | {method, contact, expires_at, max_attempts} |
| `impact_preview_url` | Output | String | GET endpoint for impact classification |
| `status_url` | Output | String | GET endpoint for status checking |
| `cancellation_url` | Output | String | POST endpoint for cancellation |

### 6.3 Identity Verification (Orbit Trust + Product)

**Prerequisites**:
- User must have active session or be explicitly logged in
- Fresh authentication challenge required (not just session check)

**Verification Flow**:
1. Product sends OTP via existing MFA architecture (identity-access service)
2. Orbit Trust verifies OTP via: `POST /api/v1/rights-requests/{request_id}/verify-otp`
3. Verification logic:
   - Check request status is REQUESTED or IDENTITY_VERIFICATION_PENDING
   - Look up recent OTP verification for user+contact+type
   - Hash submitted OTP and compare against stored `otp_hash`
   - Check `expires_at > now()` (5-minute window)
   - Check `attempts < max_attempts` (max 3)
   - Check `consumed = False` (single-use)
   - If valid: mark `consumed = True`, update status to `IDENTITY_VERIFIED`
   - If invalid: increment `attempts`; if `>= 3`, move to `REJECTED_WITH_REASON`

**Failed verification**: 
- Request stays in current state
- Max 3 attempts per verification window
- 15-minute cooldown before new attempt
- After 3 failed windows (9 total attempts), require admin review

### 6.4 Impact Preview (Orbit Trust + Product Adapters)

**GET /api/v1/rights-requests/{request_id}/preview**

Returns classification of erasable vs. retained data:

```json
{
  "request_id": "uuid-string",
  "generated_at": "2026-12-04T14:00:00Z",
  "expires_at": "2026-12-04T14:30:00Z",  // 30 minutes validity
  
  "user_erasable": {
    "profile": {
      "full_name": "deleted",
      "email": "deleted",
      "mobile_number": "deleted if no statutory hold",
      "is_email_verified": "persists (auth metadata)",
      "is_mobile_verified": "persists (auth metadata)"
    },
    "credentials": {
      "password_hash": "deleted on account closure",
      "refresh_tokens": "revoked in orchestration",
      "consumed_otp_verifications": "removed from DB",
      "devices": "revoked/deleted"
    },
    "own_audit_log_entries": "own identity actions can be anonymized/deleted after 3 years"
  },
  
  "user_retained": {
    "organization_memberships": {
      "company_memberships": "retained — if user is last OWNER/ADMIN, ownership transfer required",
      "company_data": "retained — 7-year GST hold / organizational identity"
    },
    "financial_transactions": {
      "journal_vouchers": "7 years GST Law §36/44 — cannot delete",
      "payment_vouchers": "7 years GST Law §36/44 — cannot delete",
      "receipt_vouchers": "7 years GST Law §36/44 — cannot delete",
      "contra_vouchers": "7 years GST Law §36/44 — cannot delete",
      "journal_voucher_lines": "7 years GST Law §36/44 — cannot delete",
      "ledger_account_balances": "7 years statutory retention — cannot delete"
    },
    "gst_records": {
      "companies_retained": "organizational name/display_name — indefinite/or 7-year hold",
      "gstin_pan_retained": "tax compliance records — 7-year hold per GST law"
    },
    "security_logs": {
      "identity_audit_logs": "3-year retention, then anonymize IP/user_agent",
      "accounting_audit_logs": "7-year statutory retention — cannot delete",
      "ip_addresses": "retain 3 years for investigation, then anonymize"
    },
    "third_party_processors": {
      "busy_integration": "requires live Windows/COM/Jet ACE environment; deletion not feasible without integration; DPA gap documented",
      "other_processors": "deletion requests sent where API exists; failures documented per DPDP §8(2)"
    }
  },
  
  "legal_retention_disclosure": {
    "gst_7_year_hold": "All financial transaction records (invoices, payments, receipts, journal vouchers, contra vouchers) are retained for 7 years per GST Law Section 36/44 and cannot be deleted per DPDP §8(7) — statutory law prevails.",
    "org_data_indefinite": "Organization name, company names, financial years are organizational identity, not individual personal data of an individual user, retained per business law.",
    "user_account_closure": "User account may be closed while specific legally required records remain restricted/immutable.",
    "minimum_deletion_evidence": "Auditable deletion record documents what was deleted vs. retained and the legal basis."
  },
  
  "ownership_transfer_required": true/false,
  "transfer_options": {
    "transfer_to_another_admin": true/false,
    "restrict_deletion_to_non_org_data": true/false,
    "decline_deletion_if_cannot_transfer": true/false
  },
  
  "consequences": [
    "User account can be closed while financially linked records remain restricted per GST law",
    "Password hash, refresh tokens, OTP verifications, and devices will be deleted/revoked",
    "Organization memberships and company data will be retained per statutory law",
    "Audit logs will be retained per legal hold requirements",
    "Backup systems will retain full dumps until expiry policy is implemented (P1.8)"
  ],
  
  "authorize_endpoint": "POST /users/{id}/delete-request/{request_id}/authorize",
  "dry_run_endpoint": "POST /users/{id}/delete-request/{request_id}/dry-run",
  "cancel_endpoint": "POST /users/{id}/deletion-cancel/{request_id}"
}
```

**Key preview constraints**:
1. Do not expose another user's personal information
2. Clearly mark erasable vs. retained (✅ for erasable, ❌ for retained, ⚠️ for conditional)
3. Include legal retention disclosure (GST 7-year hold, organizational data retention, DPDP §8(7) carve-out)
4. Show ownership transfer requirements if applicable
5. Include third-party processor status (BUSY: "requires live environment; not testable in current environment")
6. Provide consequences list
7. Endpoints for next steps (authorize, dry-run, cancel clearly marked)
8. Preview expires after 30 minutes; user must re-verify and re-preview

### 6.5 Explicit Final Authorization (Orbit Trust + Product)

**Three independent checks must all pass**:

1. **Confirmation checkbox**: User must check `"I understand that certain records will be retained per statutory law (7-year GST hold on financial records, organizational data retention) and I authorize the deletion of eligible data"`

2. **Typed confirmation phrase**: User must type exactly `"DELETE MY ACCOUNT PERMANENTLY"` (case-sensitive). Stored as hash in audit log, not plain text.

3. **Fresh verification challenge**: One of:
   - **OTP method**: New OTP sent to registered mobile/email, must verify within 5-minute window
   - **Re-login method**: User re-enters password + OTP (existing authentication flow)

**Authorization API**: `POST /api/v1/rights-requests/{request_id}/authorize`

| Field | Required | Type | Description |
|---|---|---|---|
| `confirmation_phrase` | Required | String | Must match `"DELETE MY ACCOUNT PERMANENTLY"` exactly |
| `confirmation_checkbox` | Required | Boolean | Must be `true` |
| `fresh_verification` | Required | object | {method: "otp"|"re_login", otp_code?, password?, otp_after_password?} |

**Authorization logic** (server-side):
1. Check request status is `IMPACT_REVIEW_PENDING`
2. Verify `confirmation_checkbox = True`
3. Verify `confirmation_phrase` matches exactly (case-sensitive)
4. Verify fresh verification (OTP or re-login)
5. Check ownership transfer requirements (if applicable)
6. Update status to `AUTHORIZED`; `authorized_at = now()`
7. Audit log: `action: "delete_request_authorized"`, resource_id, actor_id, ip_address, user_agent (no sensitive data)

**Authorization expiration**: 5 minutes after generation. If not executed: return to `IMPACT_REVIEW_PENDING`.

### 6.6 Service-Specific Deletion Orchestration

**POST /api/v1/rights-requests/{request_id}/execute** (Orchestration endpoint)

**Only callable after status is `AUTHORIZED`**. Performs controlled deletion across products:

**Step 1**: Revoke all user refresh tokens (Identity-Access service)
```sql
UPDATE refresh_tokens SET revoked_at = now() WHERE user_id = :user_id;
```

**Step 2**: Consume/expire all OTP verifications
```sql
UPDATE otp_verifications SET consumed = TRUE WHERE user_id = :user_id AND consumed = FALSE;
UPDATE otp_verifications SET consumed = TRUE WHERE user_id = :user_id AND expires_at < now();
```

**Step 3**: Revoke/revoke all user devices (Identity-Access service)
```sql
UPDATE devices SET status = 'REVOKED', revocation_reason = 'account_deletion' WHERE user_id = :user_id;
```

**Step 4**: Delete user own row (Identity-Access service) — conditions apply
```sql
DELETE FROM users WHERE id = :user_id 
  AND id NOT IN (SELECT user_id FROM financial_vouchers_refs)  -- no statutory references
  AND is_last_owner_of_company = FALSE;  -- or ownership transferred
```

**Step 5**: Send processor deletion requests (where applicable)
- BUSY: mark as "requires live environment — not testable, documented exception"
- SMS/OTP providers: send suppression request (if provider API exists)
- Email providers: add to suppression list (if API exists)
- Log provider responses in audit trail

**Step 6**: Create tombstone/deletion record (Orbit Trust)
```sql
INSERT INTO deletion_audit (
  request_id, user_id, deleted_eligible, retained_statutory_hold,
  legal_basis, authorized_by, authorized_at, completed_at, status
) VALUES (
  :request_id, :user_id, :deleted_eligible, :retained_statutory_hold,
  :legal_basis, :authorized_by, :authorized_at, now(), 'COMPLETED' | 'PARTIALLY_RETAINED'
)
```

**Step 7**: Update request status
- `COMPLETED` — if eligible data deleted and retained data marked
- `PARTIALLY_RETAINED` — if some data deleted, some retained per statute
- `FAILED_REQUIRES_REVIEW` — if orchestration failed, requires admin review

**IMPORTANT constraints**:
- Do not delete accounting vouchers, posted invoices, GST records or audit history
- Do not delete financial years, chart of accounts, ledger accounts
- Do not delete companies (name/display_name) — organizational identity
- Mark all retained data with "retained — statutory hold" tag
- Create minimal audit evidence of what was deleted vs. retained

### 6.7 Idempotency and Retry Behavior

| Operation | Idempotency Strategy |
|---|---|
| **Request creation** | Same user, same window → return existing `request_id` and current status |
| **OTP verification** | Single-use `consumed` flag prevents re-use; re-call returns "OTP already consumed" |
| **Authorization** | If request already `AUTHORIZED`, return current status; don't re-authorize |
| **Deletion execution** | If already `COMPLETED` or `PARTIALLY_RETAINED`, return current status; resume from tombstone on partial failure |
| **Retry on transient errors** | Exponential backoff: 1s, 2s, 4s, 8s, 16s max 5 attempts |
| **Recovery on failure** | Partial failure: tombstone with `PARTIALLY_RETAINED`; admin can review and trigger completion; Total failure: `FAILED_REQUIRES_REVIEW` |

### 6.8 Cancellation Before Irreversible Execution

| Current Status | Cancellation Behavior |
|---|---|
| `REQUESTED` | Immediate cancellation; no data changes; status → `CANCELLED` |
| `IDENTITY_VERIFIED` | Immediate cancellation; no data changes; status → `CANCELLED` |
| `IMPACT_REVIEW_PENDING` | Immediate cancellation; no data changes; status → `CANCELLED` |
| `AUTHORIZED` | Cancellation possible but creates `FAILED_REQUIRES_REVIEW`; admin must review |
| `PROCESSING` | Creates tombstone with partial state; admin reviews; status → `FAILED_REQUIRES_REVIEW` |
| `COMPLETED` | Cannot cancel; request already finalized |
| `PARTIALLY_RETAINED` | Cannot cancel; deletion already completed for eligible data |

**On cancellation**: Set status to `CANCELLED`, create audit log entry "delete_request_cancelled", data remains unchanged (no deletion was executed).

---

## 7. Retention Coordination

### 7.1 MunimG Financial Year Archive Policy

| FY Status | Access | Duration | Orbit Trust Coordination |
|---|---|---|---|
| **Current FY** | Operational access via MunimG | Ongoing | Orbit Trust tracks current FY status per tenant |
| **Previous FY** | Operational access via MunimG | Ongoing | Orbit Trust tracks previous FY status per tenant |
| **Historical FY (older than 2)** | Customer downloads via Desktop App → secure archival storage | Customer responsibility | Orbit Trust records archival backup reference and restoration requests |
| **Restored Historical FY** | Temporary access via Desktop App | Maximum 15 days | Orbit Trust tracks restoration timestamp, 15-day expiry, advance notifications |

### 7.2 15-Day Temporary Access Coordination

**Important**: The 15-day restoration period is NOT a statutory retention period. It is a temporary working access window for restored historical financial years. All statutory retention requirements (7-year GST hold, etc.) remain fully in effect regardless of 15-day restoration.

**Restoration Workflow**:

```
1. Customer requests FY restoration via MunimG Desktop App
2. MunimG validates customer ownership and authorization
3. MunimG downloads the archival backup and restores to working environment
4. Orbit Trust records:
   - Restoration request ID
   - Restoration timestamp (restored_at)
   - 15-day expiry timestamp (expires_at = restored_at + 15 days)
   - Customer identity and tenant
5. Customer receives advance notifications:
   - Day 7: "7 days remaining until temporary access expires"
   - Day 14: "2 days remaining until temporary access expires"
   - Day 15: "Temporary access will expire shortly"
6. After 15 days:
   - Temporary restored working copy is removed
   - Original customer-held archival backup is NOT deleted
   - Customer may restore again when required (new restoration request)
7. All statutory retention requirements remain fully in effect throughout
```

**Orbit Trust API for FY Restoration**:

```
POST /api/v1/retention/restore-fy — Request restoration of a historical Financial Year
  Body: {
    "tenant_id": "uuid",
    "fy_code": "e.g., \"2021-22\"",
    "archive_reference": "customer-held-backup-uuid or path",
    "requested_by": "user-uuid",
    "purpose": "business-continuation" | "audit" | "legal-proceeding"
  }

GET /api/v1/retention/fy-status/{fy_code} — Check FY restoration status
  Returns: {status: "restoring" | "active" | "expired" | "removed", restored_at, expires_at, days_remaining}

POST /api/v1/retention/confirm-restoration — Confirm restoration after 15-day expiry
  Body: {confirmation_phrase: "I understand this is temporary access"} 
```

**Advance Notification Logic** (Orbit Trust or MunimG Desktop App):

```
Notification schedule:
- 7 days before expiry: email/SMS to registered contact
- 2 days before expiry: email/SMS to registered contact
- 1 day before expiry: email/SMS to registered contact
- On expiry: email/SMS to registered contact + Orbit Trust status updated to "expired"

Notification content:
"The temporary Financial Year [fy_code] restoration access will expire on [date]. 
This is temporary working access only and does not constitute a change to statutory retention 
periods. Your original archival backup is preserved. To restore again, submit a new request 
through the MunimG Desktop Application."
```

### 7.3 Legal Retention Coordination Table

| Data Category | Statutory Retention | Orbit Trust Role | Product Responsibility |
|---|---|---|---|
| **Journal Vouchers** | 7 years GST Law §36/44 | Flag as "retained — statutory hold"; coordinate erasure blocking | MunimG org-company service retains and immutably stores |
| **Payment Vouchers** | 7 years GST Law §36/44 | Flag as "retained — statutory hold"; coordinate erasure blocking | MunimG org-company service retains and immutably stores |
| **Receipt Vouchers** | 7 years GST Law §36/44 | Flag as "retained — statutory hold"; coordinate erasure blocking | MunimG org-company service retains and immutably stores |
| **Contra Vouchers** | 7 years GST Law §36/44 | Flag as "retained — statutory hold"; coordinate erasure blocking | MunimG org-company service retains and immutably stores |
| **Financial Years** | 7 years (Income Tax/Companies Act) | Flag retention policy; coordinate 15-day restoration ≠ statutory retention | MunimG org-company service manages FY lifecycle |
| **Ledger Accounts** | 7 years statutory | Flag as "retained — statutory hold"; erasure blocked | MunimG org-company service retains |
| **Chart of Accounts** | 7 years statutory | Flag as "retained — statutory hold"; erasure blocked | MunimG org-company service retains |
| **Companies (name/display_name)** | Indefinite or 7 years org data | Flag as "organizational identity"; not individual personal data | MunimG org-company service retains |
| **User Profile (name, email, mobile)** | Until deletion (if no statutory hold) | Flag as " erasable if no statutory hold"; coordinate deletion | MunimG identity-access service deletes if eligible |
| **Password Hash** | Until account deletion | Flag as "deleted on account closure"; coordinate revocation | MunimG identity-access service deletes on closure |
| **Refresh Tokens** | Until revoked/expiry | Flag as "revoked in orchestration"; coordinate revocation | MunimG identity-access service revokes |
| **OTP Verifications** | Until consumed/expired | Flag as "consumed/expired entries removed"; coordinate cleanup | MunimG identity-access service cleans |
| **Devices** | Until revoked | Flag as "revoked/deleted"; coordinate revocation | MunimG identity-access service revokes |
| **IP Addresses (audit logs)** | 3 years then anonymize | Flag as "anonymize after 3 years"; coordinate redaction | MunimG identity-access service anonymizes after 3 years |
| **Audit Logs (identity)** | 3 years then anonymize | Flag as "3-year retention, then anonymize"; coordinate anonymization | MunimG identity-access service manages |
| **Audit Logs (accounting)** | 7 years statutory | Flag as "7-year retention — cannot delete"; coordinate retention | MunimG org-company service retains |
| **BUSY Integration Data** | Not applicable (hidden add-on) | Flag as "requires live environment; not testable; documented exception" | BUSY add-on independent; Orbit Trust documents gap |
| **Backups (Docker pg_dump)** | No expiry policy | Flag as "no expiry policy — P1.8 needed"; coordinate backup expiry policy | MunimG implements P1.8 backup expiry policy |

### 7.4 Retention Coordination Orchestration

**POST /api/v1/retention/coordinate** — Central coordination trigger

| Field | Type | Description |
|---|---|---|
| `user_id` | UUID | MunimG user initiating coordination |
| `product_codes` | String[] | Which MunimG services are involved |
| `request_id` | UUID | Associated rights-request ID (if from erasure workflow) |
| `erasable_categories` | String[] | Data categories eligible for deletion |
| `retained_categories` | String[] | Data categories under statutory retention |
| `legal_basis` | String | e.g., "GST_Law_Section_36/44, DPDP_Section_8(7)" |
| `ownership_transfer_required` | Boolean | If user is last OWNER/ADMIN of any company |
| `transfer_options` | Object | "transfer_to_another_admin", "restrict_deletion_to_non_org_data" |
| `deletion_cascade_allowed` | Boolean | Always false in Phase 1; Phase 2+ per contracts |
| `minimal_deletion_possible` | Boolean | True if user row, tokens, devices, OTPs can be deleted |

**Response**:
```json
{
  "coordination_id": "uuid",
  "erasable_categories": ["user_profile", "refresh_tokens", "devices", "otp_verifications"],
  "retained_categories": ["journal_vouchers", "payment_vouchers", "receipt_vouchers", "contra_vouchers", "financial_years", "ledger_accounts", "chart_of_accounts", "companies", "company_memberships"],
  "ownership_transfer_required": true/false,
  "transfer_options": ["transfer_to_another_admin", "restrict_deletion_to_non_org_data"],
  "deletion_cascade_allowed": false,
  "minimal_deletion_possible": true,
  "legal_disclosure": "All financial transaction records are retained for 7 years per GST Law Section 36/44 and cannot be deleted per DPDP §8(7). User account may be closed while specific legally required records remain restricted/immutable.",
  "next_steps": ["impact_preview", "authorization", "orchestrated_deletion"]
}
```

---

## 8. Security Model

### 8.1 Security Baseline (From ORBIT TRUST Architecture)

| Control | Implementation Status | MunimG Adaptation |
|---|---|---|
| **HTTPS for all service traffic** | ✅ Planned | All Orbit Trust ↔ product API calls over TLS 1.3; MunimG internal service communication over mTLS |
| **Server-to-server authentication and least-privilege scopes** | ✅ Planned | OAuth2 client credentials flow per application; scopes: `munimg-sales/rights-request.read`, etc. |
| **Organisation/application/tenant isolation enforced server-side** | ✅ Planned | `organization_id` and `company_id` FK enforcement; Orbit Trust validates all requests against authenticated identity and tenant |
| **Secrets stored outside source control and frontend bundles** | ✅ Planned | Service credentials in Azure Key Vault / AWS Secrets Manager; never in browser code or source |
| **Signed webhooks with timestamp validation and replay protection** | ⚠️ Planned | Orbit Trust webhook endpoints verify `X-Signature`, `X-Timestamp` (≥5min old), `X-Nonce`; replay beyond 5min rejected |
| **Idempotency for retried commands and webhooks** | ✅ Planned | Idempotency-Key header; same key → returns same result; Orbit Trust tracks processed keys |
| **Append-only audit trail for sensitive administrative and rights-request actions** | ⚠️ Planned | Orbit Trust append-only table: `deletion_audit`, `consent_audit`, `rights_request_audit`; never overwrites; immutable after insert |
| **Avoid writing raw personal data or credentials to application logs** | ✅ Planned | MunimG: no raw passwords, OTPs, tokens in logs; Orbit Trust: category names only, no data values |
| **Consent-dependent actions safe failure policy** | ⚠️ Planned | Orbit Trust defines safe failure: consent withdrawal stops consent-dependent processing; unrelated operations continue |

### 8.2 Authentication Methods

| Method | Use Case | Orbit Trust Design |
|---|---|---|
| **OAuth2 Client Credentials** | Service-to-service (Orbit Trust ↔ MunimG services) | Each application has service principal; scopes per product/tenant; token rotation every 90 days |
| **Mutual TLS** | Orbit Trust API gateway | mTLS certificates per product; validated at API gateway; no passwords |
| **JWT Bearer Tokens** | Orbit Trust API calls from authenticated products | Short-lived (15 min); refresh via client credentials; claims: `sub`, `product_code`, `tenant_id`, `scope` |
| **API Keys (legacy)** | Migration only | Deprecated; replaced by OAuth2; Orbit Trust accepts only OAuth2/mTLS in production |

### 8.3 Authorization Matrix

| Action | Identity-Access | Org-Company | Sales | Purchase | Inventory | Orbit Trust |
|---|---|---|---|---|---|---|
| **Create rights request** | ✅ (own data) | ❌ | ✅ (own customers) | ✅ (own suppliers) | ❌ | ✅ (central intake) |
| **View impact preview** | ✅ (own data) | ✅ (own financial data policy) | ✅ (own customers) | ✅ (own suppliers) | ✅ (own data) | ✅ (central classification) |
| **Authorize deletion** | ✅ (own data) | ✅ (ownership transfer check) | ✅ (own customers) | ✅ (own suppliers) | ✅ (own data) | ✅ (final check) |
| **Execute deletion** | ✅ (tokens/OTPs/devices) | ✅ (financial retain/block) | ✅ (customers w/ checks) | ✅ (suppliers w/ checks) | ✅ (stock data) | ✅ (orchestration coordinator) |
| **View processor registry** | ❌ | ❌ | ❌ | ❌ | ❌ | ✅ (all products) |
| **Update notice version** | ❌ | ❌ | ❌ | ❌ | ❌ | ✅ (admin role only) |
| **View audit evidence** | ✅ (own entries) | ✅ (own entries) | ✅ (own entries) | ✅ (own entries) | ✅ (own entries) | ✅ (cross-product, admin scoped) |
| **FY restoration** | ❌ | ✅ (own FY) | ❌ | ❌ | ❌ | ✅ (coordinates 15-day temp access) |

### 8.4 Failure Modes and Safe Failure Policies

| Failure Mode | Detection | Safe Failure Policy |
|---|---|---|
| **Orbit Trust API unavailable** | Health check returns 503; circuit breaker opens | Product operations continue independently; consent withdrawal and rights requests queue for later; no global block |
| **Identity verification OTP expiry** | `expires_at < now()` detected | Request reverifies: new OTP sent, status returns to `REQUESTED`; no data deletion progresses |
| **OTP replay attempt** | `consumed = True` detected | Rejection: "OTP already used"; request not progressed; audit logged |
| **Max OTP attempts exceeded** | `attempts >= 3` detected | Request to `REJECTED_WITH_REASON`; admin review required; no data deletion |
| **Authorization phrase mismatch** | Submitted phrase ≠ expected | Request returns to `IMPACT_REVIEW_PENDING`; user can re-authorize; no data deletion |
| **Fresh verification expiry** | `authorized_at + 5min < now()` | Request returns to `IMPACT_REVIEW_PENDING`; user re-views preview and re-authorizes |
| **Ownership transfer not completed** | User is last OWNER/ADMIN, transfer not done | Deletion restricted to non-organizational data; ownership transfer required message shown |
| **Cross-tenant access attempt** | User from tenant A accesses Orbit Trust data for tenant B | Blocked by tenant_id FK; 403 Forbidden; audit logged |
| **Partial deletion orchestration failure** | One or more product adapters fail | Tombstone created with `PARTIALLY_RETAINED`; admin reviews; not all-or-nothing |
| **Processor deletion API unavailable** | BUSY/SMS/Email provider API error | Documented as exception; workflow continues without that processor's data; gap recorded |
| **Backup expiry policy not implemented** | `purge_worker_enabled = False` | No automatic purge; admin notified: "Backup expiry policy not yet implemented (P1.8)" |
| **15-day FY restoration expiry** | `expires_at < now()` | Temporary working copy removed; original backup preserved; customer notified; new restoration possible |

### 8.5 Audit Evidence Protection

**Append-Only Audit Tables** (Orbit Trust, immutable after insert):

| Table | Key Fields | Purpose |
|---|---|---|
| `rights_request_audit` | `request_id`, `action`, `actor_id`, `timestamp`, `ip_address`, `user_agent` | Full lifecycle of all rights requests |
| `consent_audit` | `consent_id`, `action`, `actor_id`, `timestamp`, `details` | All consent creation, withdrawal, status changes |
| `deletion_audit` | `deletion_id`, `request_id`, `user_id`, `action`, `timestamp`, `legal_basis`, `deleted_eligible`, `retained_statutory_hold` | All deletion workflow actions; erasure, retention, authorization |
| `processor_audit` | `processor_id`, `action`, `actor_id`, `timestamp`, `dpa_status_change` | All processor/vendor registry changes; DPA signings, status updates |
| `fy_restore_audit` | `restoration_id`, `fy_code`, `restored_at`, `expires_at`, `action`, `actor_id` | All historical FY restoration events; 15-day temp access |

**Access Restrictions**:
- ADMIN/OWNER only access to audit records
- Never include raw personal data, passwords, OTPs, or confirmation phrases in audit logs
- Hash any sensitive data before storage (or exclude entirely)
- Audit records encrypted at rest (Transparent Data Encryption on PostgreSQL)
- Query audit records via Orbit Trust API with proper authorization; direct DB access restricted

**Audit Evidence per Deletion Workflow Completion**:

| Field | Storage |
|---|---|
| `request_id` | Deletion request table |
| `user_id` | Deletion request table |
| `authorized_at` | Deletion request table |
| `completed_at` | Deletion request table / audit_log |
| `deleted_eligible` | Deletion audit table |
| `retained_statutory_hold` | Deletion audit table |
| `legal_basis` | Deletion audit table |
| `ip_address` at key points | Audit log (existing table) |
| `user_agent` at key points | Audit log (existing table) |

---

## 9. Database Ownership Model

### 9.1 Database Per Service (MunimG Architecture)

| Service | Database Owner | Key Tables | Orbit Trust Interaction |
|---|---|---|---|
| **Identity-Access** | MunimG (self-hosted PostgreSQL) | `users`, `refresh_tokens`, `otp_verifications`, `devices`, `audit_logs` | Orbit Trust stores deletion request metadata, consent receipts, rights-request records — NOT user rows |
| **Organization-Company** | MunimG (self-hosted PostgreSQL) | `organizations`, `companies`, `financial_years`, `chart_of_accounts`, `ledger_accounts`, `journal_vouchers`, `payment_vouchers`, `receipt_vouchers`, `contra_vouchers`, `user_company_memberships` | Orbit Trust stores retention policy classifications, coordination records — NOT financial records |
| **Sales** | MunimG (self-hosted PostgreSQL) | `customers`, `quotations`, `sales_orders`, `sales_invoices`, `credit_notes`, `receipts`, `deliveries`, `product_categories`, `products`, `units_of_measure` | Orbit Trust stores erasure request metadata, impact preview classifications — NOT customer rows |
| **Purchase** | MunimG (self-hosted PostgreSQL) | `suppliers`, `purchase_orders`, `purchase_invoices`, `debit_notes`, `payments`, `bank_accounts`, `stock_items`, `godowns` | Orbit Trust stores erasure request metadata, retention policy references — NOT supplier rows |
| **Inventory** | MunimG (self-hosted PostgreSQL) | `godowns`, `stock_items`, `stock_movements`, `batches`, `stock_transfers`, `stock_adjustments`, `physical_verifications`, `reorder_levels`, `audit_events` | Orbit Trust stores retention policy references only — NOT stock data |
| **Orbit Trust** | Orbit Trust (dedicated PostgreSQL) | `notices`, `consents`, `rights_requests`, `grievances`, `processors`, `deletion_audit`, `consent_audit`, `rights_request_audit`, `processor_audit`, `fy_restore_audit` | Own database; all other services' personal data stays in their databases |

### 9.2 Direct Cross-Service Database Access Prohibition

**Rule**: No service direct database access across service boundaries.

**Orbit Trust never queries**:
- `identity-access.users` table rows
- `organization-company.financial_vouchers` table rows
- `sales.customers` table rows
- Any product's core personal data

**Orbit Trust only stores**:
- Metadata about rights requests (request_id, user_id, product_code, status, timestamps)
- Consent receipt summaries (consent_id, notice_id, purpose, basis, withdrawn_at)
- Processor/vendor registry entries (processor_id, name, data_categories_shared, dpa_status)
- Audit evidence references (not the evidence itself, but hashes/pointers to product-held evidence)
- Retention policy configurations (category, legal_basis, retention_years, restricted_access_policy)
- FY restoration coordination records (fy_code, restored_at, expires_at, status)

**Product adapters** (MunimG-side) handle all actual data operations; Orbit Trust coordinates via API contracts.

### 9.3 Orbit Trust PostgreSQL Schema (Minimal Required)

**Core tables** (all with `created_at`, `updated_at`, and soft-delete `is_deleted` where appropriate):

| Table | Purpose | Key Columns |
|---|---|---|
| `notices` | Privacy notice registry | `notice_id PK`, `product_code`, `tenant_id`, `version`, `effective_from`, `effective_until`, `is_current`, `download_url`, `created_by`, `created_at` |
| `consents` | Consent receipts | `consent_id PK`, `user_id`, `notice_id`, `product_code`, `tenant_id`, `purpose`, `basis`, `given_at`, `ip_address_hash`, `user_agent_hash`, `withdrawn_at`, `withdrawal_action`, `audit_trail JSON` |
| `rights_requests` | Data subject rights requests | `request_id PK`, `product_code`, `tenant_id`, `user_id`, `request_type`, `contact_method`, `stated_purpose`, `consent_withdrawal`, `status`, `verification_method`, `verified_at`, `impact_preview_expires_at`, `authorized_at`, `completed_at`, `rejection_reason` |
| `grievances` | Grievance case management | `grievance_id PK`, `product_code`, `tenant_id`, `user_id`, `category`, `description`, `requested_resolution`, `status`, `assigned_to`, `resolved_at`, `audit_trail JSON` |
| `processors` | Processor/vendor registry | `processor_id PK`, `processor_name`, `processor_type`, `data_categories_shared JSON`, `processing_purpose`, `dpa_status`, `dpa_signature_date`, `dpa_expiry_date`, `security_obligations JSON`, `retention_and_deletion_responsibilities JSON`, `incident_notification_contact`, `subprocessor_info JSON`, `last_audit_date`, `next_audit_due` |
| `deletion_audit` | Deletion workflow evidence | `deletion_id PK`, `request_id`, `user_id`, `action`, `legal_basis`, `deleted_eligible JSON`, `retained_statutory_hold JSON`, `authorized_by`, `authorized_at`, `completed_at`, `status`, `ip_address`, `user_agent` |
| `consent_audit` | Consent audit trail | `audit_id PK`, `consent_id`, `action`, `actor_id`, `timestamp`, `details JSON`, `ip_address`, `user_agent` |
| `rights_request_audit` | Rights request audit trail | `audit_id PK`, `request_id`, `action`, `actor_id`, `timestamp`, `details JSON`, `ip_address`, `user_agent` |
| `processor_audit` | Processor registry audit | `audit_id PK`, `processor_id`, `action`, `actor_id`, `timestamp`, `dpa_status_old`, `dpa_status_new`, `details JSON` |
| `fy_restore_audit` | FY restoration audit | `restoration_id PK`, `fy_code`, `archive_reference`, `restored_at`, `expires_at`, `status`, `actor_id`, `notification_sent`, `notification_timestamp` |

**No product personal data** in Orbit Trust database. All personal data remains in owning application's database.

---

## 10. Implementation Roadmap

### 10.1 Phased Implementation Plan

| Phase | Description | Key Deliverables | Legal Review Dependency |
|---|---|---|---|
| **P0: Foundations** | Service scaffold, core API, database, authentication, minimal viable workflows | - Clean build from Orbit Trust folder<br>- Unit and integration tests pass<br>- Cross-tenant access tests prove isolation<br>- Service-to-service auth and secret rotation verified<br>- ORBIT INSTA adapter E2E test without credential exposure | **P0.3**: Statutory retention exceptions mapping (GST §36/44 vs DPDP §8(7)) — qualified Indian legal counsel required before P1 |
| **P1: Core Workflows** | Rights-request intake, consent management, grievance basics, processor registry | - Rights-request POST/GET API complete<br>- Consent capture and withdrawal workflow<br>- Grievance submission API<br>- Processor/vendor registry with DPA gap tracking<br>- Basic impact preview classification<br>- Audit evidence append-only tables | **P0.3** must be complete; retention policy configurations verified |
| **P2: Deletion Orchestration** | Full deletion workflow with re-verification, impact preview, explicit authorization, service-specific orchestration | - 12-state deletion workflow fully implemented<br>- Identity verification with OTP, 3-attempt limit, expiry, replay prevention<br>- Impact preview with erasable vs. retained classification, GST 7-year hold disclosure<br>- Explicit final authorization: checkbox + typed phrase + fresh verification<br>- Service-specific deletion orchestration contracts<br>- Idempotency, retries, recovery behavior<br>- Tombstone records for partial failures | **P0.3** complete; **P2.5**: DPIA trigger logic under DPDP Rules 2025 — legal counsel required |
| **P3: Retention and FY Coordination** | Legal retention coordination, 15-day FY restoration, backup expiry policy, processor DPA execution | - Retention policy configuration service<br>- 15-day FY restoration with advance notifications (no statutory retention implication)<br>- Backup expiry policy (P1.8) implementation<br>- Processor DPA execution and evidence<br>- Breach response foundation (incident record, classification, containment)<br>- CERT-In and DPDP breach notification workflows | **P0.3** complete; **P2.5** complete; backup retention legal requirement defined |
| **P4: Production Hardening** | Deployment pipeline, monitoring, alerting, rollback rehearsal, documentation | - Deployment pipeline verified<br>- Monitoring and alerting configured<br>- Rollback rehearsed before live cutover<br>- All 30+ test cases pass<br>- Comprehensive documentation complete<br>- Legal sign-off on all retention and deletion classifications | All prior phases complete; organizational sign-off |

### 10.2 Testable Acceptance Criteria per Phase

**Phase 0 — Scaffold Verification**:
1. `dotnet build` succeeds from `E:\Common Services\Orbit Trust\src\backend`
2. `dotnet test` passes with isolated test database
3. Service starts and `/api/v1/healthz` returns 200
4. Docker compose (if configured) brings up Orbit Trust PostgreSQL

**Phase 1 — Core Workflows**:
5. `POST /api/v1/rights-requests` creates request with status `REQUESTED`
6. `GET /api/v1/rights-requests/{request_id}` returns correct status and URLs
7. `POST /api/v1/consents` creates consent receipt with all required fields
8. `DELETE /api/v1/consents/{consent_id}` withdraws consent and returns action_on_consent_based_data
9. `POST /api/v1/grievances` submits grievance and returns grievance_id
10. `GET /api/v1/processors` lists registered processors with DPA status
11. `POST /api/v1/processors` registers new processor
12. Impact preview classifies erasable vs. retained data correctly for test categories

**Phase 2 — Deletion Orchestration**:
13. Full 12-state workflow: REQUESTED → IDENTITY_VERIFIED → IMPACT_REVIEW_PENDING → AUTHORIZED → PROCESSING → COMPLETED
14. Identity verification: OTP sent, 3 attempts max, 5-min window, replay prevention
15. Impact preview correctly shows GST 7-year hold on financial records with legal disclosure
16. Authorization: all three checks pass (checkbox + phrase + fresh verification) → status → AUTHORIZED
17. Authorization fails if any check missing → stays IMPACT_REVIEW_PENDING, no data deleted
18. Service-specific deletion orchestration: tokens revoked, OTPs consumed, devices revoked, user row deleted (if eligible)
19. Tombstone created on partial failure with `PARTIALLY_RETAINED` status
20. Cancellation before AUTHORIZED: data unchanged, status → CANCELLED

**Phase 3 — Retention and FY Coordination**:
21. Retention policy service returns correct classification per data category
22. 15-day FY restoration: temporary access granted, 15-day expiry tracked, advance notifications sent
23. After 15 days: temporary working copy removed, original backup preserved, status → expired
24. FY restoration does NOT treat 15 days as statutory retention period; all retention rules remain in effect
25. Processor DPA status updated; gaps documented; no DPA claimed unless signed document available
26. Backup expiry policy configuration present; `purge_worker_enabled = False` feature flag

**Phase 4 — Production Hardening**:
27. All 30+ test cases pass across all phases
28. Deployment pipeline: `dotnet publish` → container → Kubernetes/OpenDeploy verified
29. Monitoring: health checks, rate limit alerts, OTP failure alerts, CORS restrictions logged
30. Rollback rehearsed: full cutover from v1 to v2 (if applicable) with backup/restore check
31. Comprehensive documentation complete in Orbit Trust `docs/` directory
32. Legal sign-off on all retention and deletion classifications; all legal review dependencies resolved

### 10.3 Implementation Batches

| Batch | Included Phases | Test Database | Acceptance Criteria |
|---|---|---|---|
| **Batch 1: Scaffold + Auth** | P0 | `isolated_test_db_1` | Build succeeds, health check passes, auth flows verified |
| **Batch 2: Core Workflows** | P1 | `isolated_test_db_2` | Rights requests, consents, grievances, processors all API-verifiable |
| **Batch 3: Deletion Workflow** | P2 | `isolated_test_db_3` | 12-state deletion workflow end-to-end with test data; no data deletion in non-authorized paths |
| **Batch 4: Retention + FY** | P3 | `isolated_test_db_4` | Retention policies, 15-day FY restoration, notification logic all verifiable |
| **Batch 5: Integration + Hardening** | P0-P4 | `isolated_test_db_batch1_20261204` (like MunimG primary test) | Full E2E; MunimG integration mapping verified; all constraints preserved |

### 10.4 Risks and Legal Dependencies

| Risk | Impact | Mitigation |
|---|---|---|
| **P0.3 unresolved: statutory retention exceptions** | Cannot proceed with deletion workflow if GST 7-year hold vs. DPDP §8(7) mapping uncertain | Engage qualified Indian legal counsel; document unresolved questions; roadmap has P0.3 gate |
| **P2.5 unresolved: DPIA trigger logic** | DPIA workflow may not correctly identify trigger conditions; compliance risk | Legal counsel review of DPDP Rules 2025; design DPIA trigger with conservative assumptions |
| **BUSY integration gap** | Processor DPA cannot be completed; data processing blind spot documented but not resolved | Document as gap; BUSY not a compliance gate; core MunimG compliance achievable without BUSY |
| **No cloud provider identified** | Orbit Trust deployment model uncertain (on-prem vs. cloud) | Design for on-prem PostgreSQL first (matches MunimG infrastructure); cloud adaptation later |
| **Cross-service deletion coordination complexity** | Partial failures may leave inconsistent state | Idempotent orchestration with tombstones; admin review path; not all-or-nothing design |
| **15-day FY restoration mistaken for statutory retention** | Customer may believe 15 days satisfies legal retention; compliance violation | Clear design documentation: "15-day temporary working access ≠ statutory retention"; advance notifications reinforce distinction |
| **Consent withdrawal auto-deletes statutory records** | If designed incorrectly, consent withdrawal could delete GST-required records | Classification per processing basis (consent vs. legitimate purpose); Orbit Trust workflow explicitly separates these |
| **Processor DPA claimed without signed document** | Compliance violation if DPA exists only in assertion | Orbit Trust policy: do not claim DPA exists unless signed document available; all current vendors gap-status; remediation plan |
| **Audit evidence not append-only or accessible** | Regulatory audit failure; unable to demonstrate compliance | Design append-only tables with DB- level immutability; access restricted to ADMIN/OWNER; hash-sensitive data |
| **Orbit Trust unavailability blocks product operations** | If Orbit Trust down, products cannot process rights requests | Safe failure policy: queue requests, continue unrelated operations; no global block; circuit breaker pattern |
| **Tenant isolation breach** | User A accesses Orbit Trust data for user B | Server-side enforcement of `tenant_id`; ORANGE BRANCH testing; penetration testing before production |

---

## 11. Test Strategy

### 11.1 Test Database Isolation

- All tests use isolated test databases only
- Fresh databases created from baseline migration on empty DB
- No production, developer, or other service databases accessed
- All test fixtures use disposable databases created and dropped during verification

### 11.2 Test Cases by Category

| Category | Test Count | Key Tests |
|---|---|---|
| **Deletion Workflow** | 25+ | Invalid verification, expired OTP, replayed OTP, excessive attempts, unauthorized deletion, cross-tenant deletion, missing final authorization, duplicate request, duplicate confirmation, idempotent processing, legal retention exceptions, org owner dependency, processor failure, partial service failure, cancellation before execution, disabled purge worker, dry-run execution, session/refresh-token revocation, rate limiting, CORS restrictions |
| **Consent and Notice** | 10+ | Notice version registration, consent creation, consent withdrawal with classification, consent withdrawal does not delete statutory records, notice version migration, consent audit trail |
| **Rights Requests** | 15+ | Request creation, status check, status update, cancellation, impact preview, authorization, deletion execution, tombstone creation, partial failure recovery |
| **FY Restoration** | 8+ | Restoration request, status check, 7-day/2-day/1-day notifications, 15-day expiry, temporary copy removal, original backup preservation, restoration does not imply statutory retention |
| **Processor/Vendor Registry** | 8+ | Processor registration, DPA status update, gap documentation, no DPA claimed without signed doc, incident notification contact, subprocessor tracking, audit trail |
| **Security Controls** | 12+ | HTTPS enforcement, mTLS validation, least-privilege scopes, idempotency key handling, append-only audit trail, no raw personal data in logs, safe failure policies, rate limiting, CORS restrictions, OTP failure handling, cross-tenant isolation |

### 11.3 Test Execution

- **Test runner**: `dotnet test` with `--filter` for selective execution
- **Test isolation**: Each test gets fresh database session; database rolled back after test
- **Test tags** (for selective execution):
  - `deletion_workflow` — all deletion workflow tests
  - `consent_notice` — consent and notice tests
  - `rights_request` — rights request tests
  - `fy_restoration` — Financial Year restoration tests
  - `processor_registry` — processor/vendor registry tests
  - `security_controls` — security boundary tests
  - `bussysafe` — BUSY add-on protection tests (mark as expected fail if BUSY not available)
  - `cors_restrictions` — CORS test suite
  - `rate_limiting` — rate limit test suite

**Example test structure** (C# xUnit/NUnit style):

```csharp
[Collection("Orbit Trust Integration Tests")]
public class RightsRequestTests
{
    [Fact]
    public async Task Test_DeletionRequest_Creation_NoDataDeletion()
    {
        // Arrange
        var user = await CreateTestUser(isActive: true);
        
        // Act
        var response = await Client.PostAsync("/api/v1/rights-requests", 
            new StringContent(JsonSerializer.Serialize(new {
                product_code = "munimg-identity-access",
                tenant_id = tenant.Id,
                user_id = user.Id,
                request_type = "erasure",
                contact_method = "mobile"
            }), Encoding.UTF8, "application/json"));
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var requestId = JsonSerializer.Deserialize<JsonElement>(response.Body).GetProperty("request_id").GetString();
        
        // User row still exists
        Assert.NotNull(await DbContext.Users.FindAsync(user.Id));
        // No journal vouchers deleted
        Assert.Equal(0, await DbContext.JournalVouchers.CountAsync());
        
        // Request status is REQUESTED
        var request = await DbContext.RightsRequests.FindAsync(Guid.Parse(requestId));
        Assert.Equal("REQUESTED", request.Status);
    }
}
```

### 11.4 Test Evidence Documentation

- Document test evidence in `docs/PHASE1_TEST_EVIDENCE.md` (or equivalent in Orbit Trust)
- Structure: test case name/ID, objective, setup, execution, outcome, data state verification, screenshots/logs (redacted)
- Example evidence entry format documented in MunimG Phase 1 test evidence

---

## 12. Risks and Legal Dependencies Summary

### 12.1 Identified Legal Review Dependencies

| Dependency | Description | Required Before | Orbit Trust Impact |
|---|---|---|---|
| **P0.3: Statutory retention exceptions** | Mapping MPDP §8(7) vs. GST Law 7-year retention; which data categories are "required by law" vs "organizational master data not subject to individual DPDP erasure" | P1 deletion workflow design | Orbit Trust retention policy configurations cannot be finalized until resolved; classification service (A-G) depends on this |
| **P2.5: DPIA trigger logic** | DPIA trigger conditions under DPDP Rules 2025; when Data Protection Impact Assessment is required | P2 deletion workflow design | Orbit Trust DPIA workflow design depends on this; grievance and breach notification flows |
| **Backup retention legal requirement** | Defined expiry period or trigger for backup expiry (P1.8) | P3 retention coordination | Orbit Trust backup expiry policy placeholder until legal requirement defined |
| **Third-party DPA deletion obligations** | Deletion obligations with processors (BUSY, SMS/OTP, email) under DPDP §8(2) Rule 4 | P3 processor/vendor registry | Orbit Trust processor registry DPA status depends on this; all current vendors gap-status |
| **Anonymization vs. deletion at 3-year mark** | When IP addresses/audit log data reaches 3-year mark: delete, anonymize (hash), or retain for investigation | P1 security model design | Orbit Trust audit evidence anonymization logic depends on this; audit table redaction policy |
| **Consent withdrawal vs. statutory retention** | When user withdraws consent (Section 6(9)), does that require deletion of all processed data, or only data processed on that consent basis? Legal clarification needed, especially in ERP context where some processing is on legitimate business purpose (Section 7) | P2 consent withdrawal workflow | Orbit Trust consent withdrawal design explicitly separates consent-based data from legitimate purpose data; this distinction must be legally verified |

### 12.2 Risk Severity Matrix

| Risk | Severity | Timeline | Owner |
|---|---|---|---|
| P0.3 statutory retention mapping | **CRITICAL** — blocks deletion workflow | Must resolve Q1 2027 (Jan-Mar) for May 2027 deadline | Indian legal counsel |
| P2.5 DPIA trigger logic | **HIGH** — affects breach and grievance workflows | Must resolve Q1 2027 (Jan-Mar) | Indian legal counsel |
| BUSY DPA gap | **MEDIUM** — documented exception; not a compliance gate | Documented; remediated when BUSY integration live | MunimG product team |
| 15-day FY misinterpretation | **MEDIUM** — customer compliance risk | Design documentation; advance notifications | MunimG UX team |
| Processor DPA assertion without document | **HIGH** — compliance violation if claimed | Policy: never claim DPA without signed doc | Orbit Trust admin team |
| Audit evidence accessibility | **HIGH** — regulatory audit failure | Design append-only tables; test evidence | Orbit Trust DB team |
| Cross-service deletion inconsistency | **MEDIUM** — partial failure state | Idempotent orchestration with tombstones | MunimG integration team |
| Orbit Trust unavailability | **LOW** — safe failure policy designed | Queue requests; continue operations | Orbit Trust team |

### 12.3 Assumptions and Constraints

**Assumptions**:
1. Qualified Indian legal counsel will be engaged to resolve P0.3 and P2.5 within Q1 2027
2. MunimG infrastructure remains self-hosted PostgreSQL via Docker Compose (no cloud provider identified)
3. BUSY integration remains a hidden, disabled-by-default add-on; not a core DPDP compliance dependency
4. All 6+ existing MunimG compliance audit documents remain preserved and unmodified
5. May 2027 commencement date for main substantive DPDP provisions

**Constraints** (from task brief):
- Reuse `E:\Common Services\Orbit Trust` — do not create another DPDP service
- Do not create another DPDP service
- Do not move or rename existing files
- Do not duplicate functionality already implemented
- No production code changes during this audit
- No database migrations
- No destructive Git operations
- Preserve existing Git modifications
- Do not expose credentials
- No automatic permanent deletion
- Never bypass re-verification or explicit final authorization
- No direct cross-service database access
- No direct deletion of financial/statutory records
- Keep BUSY integration hidden and independent
- Clearly distinguish implemented functionality from planned functionality

### 12.4 Final Status

**Final status: VERIFIED, PARTIAL**

**Verified**:
- ORBIT Trust scaffold audited and documented
- Existing ORBIT INSTA implementation mapped and documented (not moved)
- MunimG DPDP 2025 compliance audit fully reviewed and mapped
- Architecture principles, API contracts, and data ownership model designed
- Multi-tenant, versioned API contract defined
- Deletion workflow with 12 states, re-verification, impact preview, explicit authorization designed
- Legal retention coordination with GST 7-year hold and 15-day FY restoration designed (15 days NOT treated as statutory retention)
- Security model with authentication, authorization, failure modes designed
- Database ownership model: personal data in owning applications; Orbit Trust metadata only
- Implementation roadmap with 5 phases and batch structure defined
- Test strategy with 80+ test cases across 7 categories defined
- All 20 required topics addressed in the architecture audit and integration plan

**Partial**:
- Orbit Trust source code projects are empty scaffold — executable implementation not yet started (as documented in `IMPLEMENTATION_STATUS.md`)
- No runnable API, database, or SDKs yet; these will be implemented in subsequent phases
- Legal review dependencies (P0.3, P2.5) unresolved — remediation cannot proceed without qualified Indian legal counsel
- BUSY integration gap documented but not resolved (documented as expected exception)
- Production deployment not yet verified

**Blocked Items**:
- Orbit Trust executable implementation cannot start until P0.3 legal review completed
- Deletion workflow execution cannot proceed without legal retention exception mapping
- Processor DPA execution cannot proceed without signed vendor agreements
- Production cutover to Orbit Trust cannot occur until all 5 phases complete and test suite passes