# ORBIT TRUST — Architecture Document

## 1. Service Boundary

Orbit Trust is an independently deployable shared service. ORBIT products call its versioned API from trusted backend code or use a versioned SDK. Product databases remain product-owned; Orbit Trust must not query product databases directly.

**Key principles**:
- Single deployable API surface (`/api/v1`) with versioned contracts
- All product-specific data stays in product-owned databases
- Orbit Trust stores configuration, policy, consent receipts, and request metadata only
- Integration adapters (not direct database access) handle product-specific data operations

## 2. Tenant and Application Context

Every service request must resolve and authorise the calling application, organisation and tenant. The service must not trust tenant identifiers supplied only in an unverified request body. The authenticated client and its grants determine the permitted scope.

**Implementation**:
- OAuth 2.0 client credentials flow for machine-to-machine authentication
- OpenID Connect for human user authentication
- Each request must include `X-Product-Code` and `X-Tenant-ID` headers
- Server-side enforcement: tenant context derived from verified identity claims, never from request body alone
- Product-specific access scopes granted during service authentication

## 3. Product-Specific Configuration

Notice versions, processing purposes, language variants, data categories, contact details, role classification and retention rules are configurable per application and tenant. A product may act as a Data Fiduciary for one processing activity and as a Data Processor for another; this must be modelled explicitly after role review.

**Configurable per product/tenant**:
- Privacy notice versions and content
- Consent purposes and lawful bases
- Data categories and retention periods
- Role classifications and permission sets
- Processing activity metadata

## 4. Backend Layering

Dependencies point inward. Domain and application layers must not depend on ASP.NET, EF Core or a specific database provider.

```
Api        → HTTP entry point, versioning, validation, OpenAPI
Application → Use cases, orchestration, CQRS-style handlers
Domain     → Entities, invariants, business rules, domain events
Infrastructure → Database, external systems, providers, product adapters
```

- `Api` owns HTTP concerns (routing, validation, error formatting)
- `Application` owns use cases and orchestration (consent workflow, rights-request processing)
- `Domain` owns entities and invariants (consent aggregate, privacy notice aggregate, rights-request aggregate)
- `Infrastructure` owns database, external systems, queues and product adapters

## 5. Consent and Processing Basis

Do not force every processing activity into a consent-only model. Configure the applicable purpose and processing basis per activity. Where consent is used, retain the exact notice version, purpose, subject/application context, action and timestamp. Withdrawal must stop consent-dependent processing in the relevant product after the integration workflow succeeds.

**Critical ERP consideration**: Most financial data is processed on legitimate business purpose (GST compliance, accounting), not consent. Consent withdrawal should NOT trigger deletion of these records.

## 6. Security Baseline

- HTTPS for all service traffic
- Server-to-server authentication and least-privilege scopes
- Organisation/application/tenant isolation enforced server-side and tested
- Credentials stored in approved secret store or protected environment configuration; committed only `.env.example` with non-secret names
- Signed webhooks with timestamp validation and replay protection
- Idempotency for retried commands and webhooks
- Append-only audit trail for sensitive administrative and rights-request actions
- Avoid writing raw personal data or credentials to application logs

## 7. Failure Handling

Consent-dependent actions must follow an explicitly designed safe failure policy. Do not globally block unrelated product operations when Orbit Trust is unavailable. Define signed-receipt caching, event retries, dead-letter handling, reconciliation and operator alerts before production rollout.

## 8. Data Minimisation

Keep central records to the minimum needed for configuration, receipts, workflow and audit. Product data exports and erasure should be performed by the owning product adapter; do not replicate complete customer databases into Orbit Trust by default.

## 9. Child and Sensitive-Data Workflows

Products handling student/child data need product-specific age/guardian verification and safeguards. These must be designed and tested as separate integration requirements; the existence of Orbit Trust alone does not satisfy them.

## 10. Audit Trail

Every significant action produces an append-only audit event. Events include: EventId, EventType, ProductId, TenantId, ActorId, ResourceType, ResourceId, TimestampUtc, CorrelationId. Redacted metadata only in application logs. Database-level restrictions prevent modification/deletion of audit events.

## 11. Multi-Tenant Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                    ORBIT PRODUCT INSTANCES                          │
│  Product A (Sales)                       Product B (Purchasing)   │
│  • Tenant T1                             • Tenant T3               │
│  • Tenant T2                             • Tenant T4               │
├───────────────────────────────┬───────────────────────┬────────────┤
│                ORBIT TRUST SERVICE                     │
│  • Privacy notice registry (product+tenant scoped)     │
│  • Consent receipts (per product+tenant)               │
│  • Rights-request workflow (isolated per product+tenant)│
│  • Grievance case management                         │
│  • Retention policy configuration                    │
│  • Processor/vendor registry                         │
│  • Audit evidence                                  │
│  • Service-client credentials                       │
└─────────────────────────────────────────────────────────────────────┘
```

Each product has its own authenticated service identity with scoped permissions. Product administrators must not access other products' records without explicitly authorized platform-level permissions.

## 12. Integration Adapter Pattern

Product-specific adapters translate Orbit Trust contracts into product-specific operations, including data discovery, export, correction, restriction and erasure. A rights request must not be marked complete merely because Orbit Trust stored the request. Each adapter must return a traceable result and unresolved exceptions.

Adapters are explicit, least-privilege, and stay inside the service's `integrations/<PRODUCT>` folder. Product applications keep only their consumer configuration/client.