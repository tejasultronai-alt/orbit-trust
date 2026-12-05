# ORBIT TRUST — Architecture Direction

## 1. Service boundary

Orbit Trust is an independently deployable shared service. ORBIT products call its versioned API from trusted backend code or use a versioned SDK. Product databases remain product-owned; Orbit Trust must not query product databases directly.

## 2. Tenant and application context

Every service request must resolve and authorise the calling application, organisation and tenant. The service must not trust tenant identifiers supplied only in an unverified request body. The authenticated client and its grants determine the permitted scope.

## 3. Product-specific configuration

Keep notice versions, processing purposes, language variants, data categories, contact details, role classification and retention rules configurable per application and tenant. A product may act as a Data Fiduciary for one processing activity and as a Data Processor for another; this must be modelled explicitly after role review.

## 4. Product adapters

Adapters translate Orbit Trust contracts into product-specific operations, including data discovery, export, correction, restriction and erasure. A rights request must not be marked complete merely because Orbit Trust stored the request. Each adapter must return a traceable result and unresolved exceptions.

## 5. Consent and processing basis

Do not force every processing activity into a consent-only model. Configure the applicable purpose and processing basis per activity. Where consent is used, retain the exact notice version, purpose, subject/application context, action and timestamp. Withdrawal must stop consent-dependent processing in the relevant product after the integration workflow succeeds.

## 6. Security baseline

- HTTPS for all service traffic.
- Server-to-server authentication and least-privilege scopes.
- Organisation/application/tenant isolation enforced server-side and tested.
- Secrets stored outside source control and frontend bundles.
- Signed webhooks with timestamp validation and replay protection.
- Idempotency for retried commands and webhooks.
- Append-only audit trail for sensitive administrative and rights-request actions.
- Avoid writing raw personal data or credentials to application logs.

## 7. Backend layering

`Api` owns HTTP concerns; `Application` owns use cases; `Domain` owns entities and invariants; `Infrastructure` owns database, external systems, queues and product adapters. Dependencies point inward. Domain and application layers must not depend on ASP.NET, EF Core or a specific database provider.

## 8. Availability and failure handling

Consent-dependent actions must follow an explicitly designed safe failure policy. Do not globally block unrelated product operations when Orbit Trust is unavailable. Define signed-receipt caching, event retries, dead-letter handling, reconciliation and operator alerts before production rollout.

## 9. Data minimisation

Keep central records to the minimum needed for configuration, receipts, workflow and audit. Product data exports and erasure should be performed by the owning product adapter; do not replicate complete customer databases into Orbit Trust by default.

## 10. Child and sensitive-data workflows

Products handling student/child data need product-specific age/guardian verification and safeguards. These must be designed and tested as separate integration requirements; the existence of Orbit Trust alone does not satisfy them.