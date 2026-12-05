# ORBIT TRUST

Central privacy and trust service planned for ORBIT products.

## Current status

**Workspace scaffold created — service extraction and executable implementation have not started.** This folder is the canonical home for the independent Orbit Trust service. It does not yet contain a runnable API, database project, SDK or production deployment.

## Planned service responsibilities

- Product and tenant privacy configuration
- Privacy notice and notice-version registry
- Purpose and consent capture/withdrawal receipts
- Data-subject rights request intake and workflow
- Grievance case management
- Retention and erasure orchestration through product adapters
- Processor/vendor register and audit trail
- Signed webhooks and product integration contracts

These capabilities will be configured per product and tenant. A single service does not mean all products share identical notices, purposes, lawful grounds or workflows.

## Planned technical direction

- Backend: .NET 8 Web API, Clean Architecture
- Persistence: PostgreSQL owned by Orbit Trust
- Contracts: versioned REST API (`/api/v1`) and OpenAPI
- Consumers: backend-to-backend clients and optional versioned .NET/TypeScript SDKs
- Authentication: scoped service credentials or OAuth2 client credentials; no secret in browser code

Final versions, hosting, database topology and identity provider must be confirmed during implementation. This scaffold is not a compliance certification.

## Folder map

- `src/backend/src/Orbit.Trust.Api` — HTTP entry point
- `src/backend/src/Orbit.Trust.Application` — use cases and orchestration
- `src/backend/src/Orbit.Trust.Domain` — domain model and rules
- `src/backend/src/Orbit.Trust.Infrastructure` — persistence, providers and adapters
- `src/sdks` — typed consumer clients
- `contracts/openapi` — public API contract
- `integrations/ORBIT_INSTA_WEBSITE` — migration and consumer integration notes
- `tests` — unit and integration tests
- `deployment`, `scripts`, `operations` — release and operations assets

## Existing ORBIT INSTA implementation

The currently working website privacy pages, Cloudflare Worker routes and D1 migration remain in `E:\ORBIT_INSTA_WEBSITE`. They have **not** been moved or deleted. See `docs/EXISTING_IMPLEMENTATION_MAP.md` and `integrations/ORBIT_INSTA_WEBSITE/README.md`.

## Production rule

Do not switch any product to Orbit Trust until the service API, authentication, tenant isolation, data migration, adapter behaviour, build/tests, rollback and end-to-end consumer verification are complete.