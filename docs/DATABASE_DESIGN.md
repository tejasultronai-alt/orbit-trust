# ORBIT TRUST — Database Design

## 1. Overview

The Orbit Trust PostgreSQL database is designed for multi-product, multi-tenant privacy and consent management. It is **not** a replication of product databases; it stores configuration, policy references, consent receipts, and request metadata only.

**Database**: PostgreSQL 16 (compatible with .NET 10 via Npgsql 8.0)
**EF Core**: Microsoft.EntityFrameworkCore 8.0 + Npgsql.EntityFrameworkCore.PostgreSQL 8.0
**Identifiers**: UUIDs (RFC 4122) for all primary keys
**Timestamping**: UTC-based CreatedAt/UpdatedAt on all mutable entities
**Soft deletion**: Only where legally and technically appropriate (audit events, consent records)
**Row-Level Security**: Evaluated and documented where it adds meaningful protection

## 2. Entity Relationship Diagram

```
┌─────────────────┐      ┌─────────────────┐
│   ProductRegistry│      │    Organization  │
├─────────────────┤      ├─────────────────┤
│ id (PK)         │      │ id (PK)          │
│ name             │      │ name             │
│ code             │      │ display_name     │
│ description      │      │ type             │
│ is_active        │      │ is_active        │
│ created_at       │      │ created_at       │
│ updated_at       │      │ updated_at       │
└─────────────────┘      └─────────────────┘
       │                       │
       │ 1:n                 │ 1:n
       │                       │
       ▼                       ▼
┌─────────────────┐      ┌─────────────────┐
│      Tenant      │      │   ServiceClient  │
├─────────────────┤      ├─────────────────┤
│ id (PK)          │      │ id (PK)          │
│ uuid             │      │ uuid             │
│ name             │      │ client_name      │
│ product_code     │      │ redirect_uris    │
│ is_active        │      │ client_secret_hash│
│ created_at       │      │ outbound_scope   │
│ updated_at       │      │ outbound_scope   │
│─────────────────│      │ product_id (FK)  │
└─────────────────┘      └─────────────────┘
```

```
┌─────────────────┐
│    ConsentPurpose│
├─────────────────┤
│ id (PK)          │
│ name             │ e.g., "invoice-processing"│
│ description      │ e.g., "Invoice processing"│
│ lawful_basis     │ e.g., "consent" | "legitimate-interest" │
│ is_consent       │ boolean                   │
│ product_id (FK)  │                           │
│ tenant_id (FK)   │                           │
│ created_at       │                           │
│ updated_at       │                           │
└─────────────────┘
```

```
┌─────────────────┐
│   ConsentNotice  │
├─────────────────┤
│ id (PK)          │
│ version          │ e.g., "v1.0"                     │
│ effective_from   │ DateTime                       │
│ effective_until  │ DateTime (nullable)            │
│ product_id (FK)  │                                   │
│ tenant_id (FK)   │                                   │
│ processing_purposes │ String[]                     │
│ lawful_bases     │ String[]                       │
│ data_categories  │ String[]                       │
│ consumer_rights  │ String[]                       │
│ is_current       │ boolean                        │
│ download_url     │ string (URL)                   │
│ created_by       │ UUID (admin)                   │
│ created_at       │                                   │
│ updated_at       │                                   │
└─────────────────┘
```

```
┌─────────────────┐
│    ConsentRecord │
├─────────────────┤
│ id (PK)          │
│ user_id (FK)     │ UUID (MunimG user)               │
│ notice_id (FK)   │ UUID (ConsentNotice)             │
│ product_id (FK)  │                                   │
│ tenant_id (FK)   │                                   │
│ purpose          │ String                           │
│ basis            │ "consent" | "legitimate-interest" │
│ given_at         │ DateTime (UTC)                   │
│ ip_address_hash  │ string (SHA-256)                 │
│ user_agent_hash  │ string (SHA-256)                 │
│ withdrawn_at     │ DateTime (UTC, nullable)         │
│ withdrawal_action│ "stopped" | "retained_legitimate" │
│ audit_trail      │ JSON (append-only log)           │
│ created_at       │                                   │
│ updated_at       │                                   │
└─────────────────┘
```

```
┌─────────────────┐
│    ConsentEvent  │
├─────────────────┤
│ id (PK)          │
│ consent_id (FK)  │ UUID (ConsentRecord)             │
│ event_type       │ "given" | "withdrawn"            │
│ source           │ string                           │
│ recorded_at      │ DateTime (UTC)                   │
│ ip_address_hash  │ string (SHA-256, nullable)       │
│ user_agent_hash  │ string (SHA-256, nullable)       │
│ legacy_d1_id     │ string (for migration reference) │
│ created_at       │                                   │
└─────────────────┘
```

```
┌─────────────────┐
│   ConsentWithdrawal │
├─────────────────┤
│ id (PK)          │
│ consent_id (FK)  │ UUID (ConsentRecord)             │
│ withdrawn_at     │ DateTime (UTC)                   │
│ action_on_data   │ "stopped" | "retained_legitimate" │
│ retention_basis  │ "statutory_hold" | "legitimate_purpose" │
│ notification_sent│ boolean                          │
│ audit_evidence   │ JSON                               │
│ created_at       │                                   │
└─────────────────┘
```

```
┌─────────────────┐
│  PrivacyRequest  │
├─────────────────┤
│ id (PK)          │
│ request_id       │ String (e.g., "OI-PR-XXXXXXXX") │
│ product_code     │ String (e.g., "munimg-sales")   │
│ tenant_id (FK)   │ UUID                               │
│ user_id          │ UUID (MunimG user)               │
│ request_type     │ "access" | "correction" | "erasure" │
│                  │       | "restriction" | "portability" │
│                  │       | "grievance"                       │
│ stated_purpose   │ string (optional)                │
│ consent_withdrawal│ boolean                         │
│ contact_method   │ "email" | "mobile" | "post"        │
│ status           │ enum: REQUESTED → ... → COMPLETED │
│ identity_verified_at│ DateTime (UTC, nullable)         │
│ authorized_at    │ DateTime (UTC, nullable)         │
│ completed_at     │ DateTime (UTC, nullable)         │
│ created_at       │ DateTime (UTC)                   │
│ updated_at       │ DateTime (UTC)                   │
│ correlation_id   │ UUID                               │
│ rejection_reason │ string (nullable)                │
│ legal_basis      │ string (nullable)                │
│ expires_at       │ DateTime (UTC, nullable)         │
│─────────────────┤
│                  │
│ 1:n │----│ 1 │
│ ──────┼──────│─────│
│  │ 1:n │     │
│  │     │     │
│  ▼     ▼     ▼
│  AuditEvent   PrivacyRequestHistory  DataInventory
```

```
┌─────────────────┐
│ PrivacyRequestHistory │
├─────────────────┤
│ id (PK)            │
│ request_id (FK)    │ UUID (PrivacyRequest)            │
│ previous_status    │ enum                               │
│ new_status         │ enum                               │
│ changed_at         │ DateTime (UTC)                     │
│ changed_by         │ UUID (admin)                       │
│ reason             │ string (nullable)                  │
│ audit_event_id     │ UUID (AuditEvent)                  │
│ created_at         │                                   │
└─────────────────┘
```

```
┌─────────────────┐
│    DataInventory   │
├─────────────────┤
│ id (PK)            │
│ product_id (FK)    │                                   │
│ tenant_id (FK)     │                                   │
│ data_category      │ String (e.g., "name", "email")   │
│ processing_purpose │ String                           │
│ legal_basis        │ String                           │
│ processor          │ String                           │
│ retention_policy   │ String (e.g., "7 years GST")     │
│ retention_until    │ DateTime (UTC)                   │
│ is_sensitive       │ boolean                          │ │
│ created_at         │                                   │
│ updated_at         │                                   │
┌─────────────────┘
```

```
┌─────────────────┐
│   DataProcessor    │
├─────────────────┤
│ id (PK)            │
│ name               │ e.g., "BUSY"                     │
│ description        │ string                           │
│ category           │ String (e.g., "accounting")      │
│ country_of_operation│ String                          │
│ dpa_status         │ enum: "pending" | "executed" │
│ dpa_expiry_date    │ DateTime (UTC, nullable)         │
│ product_id (FK)    │                                   │
│ tenant_id (FK)     │                                   │
│ created_at         │                                   │
│ updated_at         │                                   │
└─────────────────┘
```

```
┌─────────────────┐
│  RetentionPolicy   │
├─────────────────┤
│ id (PK)            │
│ data_category      │ String                           │
│ retention_period   │ String (e.g., "7 years")         │
│ legal_basis        │ String (e.g., "GST Law §36/44")  │
│ product_id (FK)    │                                   │
│ tenant_id (FK)     │                                   │
│ applies_to         │ enum: "all" | "personal" │
│ created_at         │                                   │
│ updated_at         │                                   │
└─────────────────┘
```

```
┌─────────────────┐
│    AuditEvent      │
├─────────────────┤
│ id (PK)            │
│ event_type         │ String (e.g., "consent_withdrawal")│
│ product_id (FK)    │                                   │
│ tenant_id (FK)     │                                   │
│ actor_id           │ UUID (admin user)                 │
│ resource_type      │ String (e.g., "consent_record")    │
│ resource_id        │ UUID                               │
│ timestamp_utc      │ DateTime (UTC)                    │
│ correlation_id     │ UUID (request correlation)         │
│ redacted_metadata  │ JSON (no raw personal data)       │
│─────────────────┘
```

## 3. Composite Unique Constraints

| Table | Constraint | Reason |
|---|---|---|
| `ConsentRecord` | `(user_id, notice_id, product_id, tenant_id)` | One consent per notice+product+tenant per user |
| `ConsentEvent` | `(consent_id, event_type, recorded_at)` | Track consent give/withdrawal history |
| `PrivacyRequest` | `(request_id, product_code, tenant_id)` | Unique request per product+tenant |
| `PrivacyRequest` | `(user_id, product_code, tenant_id, request_type)` | Prevent duplicate requests |
| `DataInventory` | `(product_id, tenant_id, data_category, processing_purpose)` | Unique data inventory entry |
| `RetentionPolicy` | `(product_id, tenant_id, data_category)` | One retention policy per category per product+tenant |
| `ConsentNotice` | `(product_id, tenant_id, version)` | One notice version per product+tenant |

## 4. Indexes

| Index Name | Table | Columns | Reason |
|---|---|---|---|
| `IX_ConsentRecord_user` | `ConsentRecord` | `user_id` | Fast lookup by user |
| `IX_ConsentRecord_notice` | `ConsentRecord` | `notice_id` | Fast lookup by notice version |
| `IX_ConsentRecord_product` | `ConsentRecord` | `product_id` | Product-scoped consent queries |
| `IX_ConsentRecord_withdrawn` | `ConsentRecord` | `withdrawn_at` | Active consent filtering |
| `IX_ConsentEvent_consent` | `ConsentEvent` | `consent_id` | Consent event history |
| `IX_PrivacyRequest_status` | `PrivacyRequest` | `status` | Status filtering |
| `IX_PrivacyRequest_user` | `PrivacyRequest` | `user_id` | User's request history |
| `IX_PrivacyRequest_product` | `PrivacyRequest` | `product_code` | Product-scoped requests |
| `IX_PrivacyRequest_expires` | `PrivacyRequest` | `expires_at` | Request expiry |
| `IX_DataInventory_category` | `DataInventory` | `data_category` | Category lookups |
| `IX_DataInventory_product` | `DataInventory` | `product_id` | Product-scoped inventory |
| `IX_DataProcessor_dpa` | `DataProcessor` | `dpa_status` | DPA status filtering |
| `IX_RetentionPolicy_category` | `RetentionPolicy` | `data_category` | Policy lookups |
| `IX_AuditEvent_timestamp` | `AuditEvent` | `timestamp_utc` | Temporal queries |
| `IX_AuditEvent_product` | `AuditEvent` | `product_id` | Product-scoped audit |
| `IX_AuditEvent_correlation` | `AuditEvent` | `correlation_id` | Request tracing |

## 5. Transaction Management

- All EF Core `DbContext` operations wrap in `using var transaction = await db.Database.BeginTransactionAsync();`
- Idempotent operations use idempotency keys in the correlation ID
- Outbox pattern for cross-service events (future: Service Bus / Kafka)
- Savepoints for nested transactions within consent withdrawal workflows

## 6. Audit Event Persistence

- Every audit event is written to the `AuditEvent` table within the same `DbContextTransaction`
- `Redacted_metadata` field stores only non-PII (identifiers, event types, timestamps)
- Database-level `ROW LEVEL SECURITY` restricts modification/deletion to super-admins only
- Append-only behavior: `DELETE` and `UPDATE` on `AuditEvent` require `super_admin` role
- Events are exported nightly to object storage for long-term retention (configurable)

## 7. Database Health Checks

- `/health/ready` — checks PostgreSQL connectivity, migration state, disk space > 80%
- `/health/live` — checks process liveness (no DB dependency)
- Connection pool monitoring: `max_pool_size`, `min_pool_size`
- Lag monitoring: replication lag if read replicas are configured
- Table bloat monitoring: `pg_table_bloat` check on large tables

## 8. Backup and Restore

- **Backup**: Daily pg_dump with compression, retained 7 days, monthly full retained 90 days
- **Restore**: `pg_restore` to a point-in-time or specific backup
- **Orbit Trust-specific**: Audit events and consent receipts are critical; full database restore tested quarterly
- **Excluded from backup**: Generated IDs, derived fields that can be recomputed, cached configuration
- **Backup configuration**: `.env` variable `ORBIT_TRUST_DB_BACKUP_ENABLED=true` (default), `ORBIT_TRUST_DB_BACKUP_RETENTION_DAYS=7`

## 9. Tenant Isolation

- All mutable entities have `tenant_id` (UUID) foreign key
- Row-Level Security (RLS) policies on critical tables:
  - `ConsentRecord`: Users can only access their own tenant's records
  - `PrivacyRequest`: Admins can only view requests for their product+tenant
  - `AuditEvent`: Tenant isolation via policy; super_admin bypasses
- Entity Framework filters: `HasQueryFilter(t => t.is_active == true)` on soft-deleted tables
- Never trust a `ProductId` or `TenantId` supplied by an untrusted request body as proof of authorization

## 10. Soft Deletion Policy

| Entity | Soft Delete | Reason |
|---|---|---|
| `ConsentRecord` | ✅ Yes (withdrawn_at) | Legal compliance; can be reinstated |
| `ConsentEvent` | ❌ No (append-only) | Audit integrity |
| `PrivacyRequest` | ✅ Yes (status → CANCELLED) | Workflow lifecycle |
| `PrivacyRequestHistory` | ❌ No (audit trail) | Integrity |
| `DataInventory` | ❌ No (configuration) | Static metadata |
| `DataProcessor` | ❌ No (configuration) | Static metadata |
| `RetentionPolicy` | ❌ No (configuration) | Static metadata |
| `AuditEvent` | ❌ No (append-only) | Legal requirement |
| `Organization` | ❌ No (reference data) | Reference data |

## 11. UTC Enforcement

- All `DateTime` columns store UTC only
- EF Core save interceptor converts `DateTime.UtcNow` to UTC
- Conversion on read: `DateTime.ToUniversalTime()` applied in projection/query filters
- No local-time storage anywhere in the schema

## 12. Entity List (Complete)

1. `ProductRegistry` — Product/Service registry (global, cross-tenant)
2. `Organization` — Organization entity within a tenant
3. `Tenant` — Tenant/organizational unit boundary
4. `ServiceClient` — OAuth 2.0 client credentials (product integration)
5. `UserIdentity` — Human user identity (linked to MunimG identity-access)
6. `Role` — Role definition (Super Admin, Product Admin, Operator, etc.)
7. `Permission` — Permission definition (consonant with role-based access control)
8. `ConsentPurpose` — Specific processing purpose (e.g., "invoice-processing")
9. `ConsentNotice` — Privacy notice version registry
10. `ConsentRecord` — Individual consent receipt
11. `ConsentEvent` — Consent give/withdrawal event log
12. `ConsentWithdrawal` — Consent withdrawal record
13. `PrivacyRequest` — Data subject rights request
14. `PrivacyRequestHistory` — Request status change history
15. `DataInventory` — Personal data category registry
16. `DataProcessor` — Processor/vendor registry
17. `RetentionPolicy` — Retention rule configuration
18. `AuditEvent` — Append-only audit trail
19. `ApiClientCredential` — API client credential (rotated secrets)
20. `SecurityIncident` — Security incident recording