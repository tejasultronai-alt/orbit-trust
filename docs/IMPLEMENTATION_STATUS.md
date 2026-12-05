# Orbit Trust — Implementation Status

## Completed in this phase

- ✅ Created the common-services root and service standard (COMMON_SERVICES_STANDARD.md, README.md)
- ✅ Created a reusable service-template and PowerShell scaffold generator (New-CommonService.ps1)
- ✅ Created the dedicated Orbit Trust folder layout with standard structure
- ✅ Recorded the existing ORBIT INSTA privacy implementation paths (EXISTING_IMPLEMENTATION_MAP.md)
- ✅ Documented why the live website files must remain in place until a tested cutover
- ✅ Created BASELINE_INSPECTION.md with full environment inspection
- ✅ Created ORBIT_TRUST_ARCHITECTURE.md with full architecture document
- ✅ Created DATABASE_DESIGN.md with entity-relationship design, indexes, constraints
- ✅ Created SECURITY_ARCHITECTURE.md with authz/authn, CORS, validation, logging
- ✅ Created API_CONTRACTS.md with versioned API endpoints, request/response contracts
- ✅ Created INTEGRATION_STRATEGY.md with adapter pattern, ORBIT INSTA mapping
- ✅ Created MIGRATION_STRATEGY.md with phased migration plan, rollback strategy
- ✅ Set up .NET 10 solution with 7 projects: Api, Domain, Application, Infrastructure, Contracts, Identity, Sdk
- ✅ Installed NuGet packages: EF Core 8.0, Npgsql 8.0, OpenIddict 4.0, Swashbuckle 8.1, MediatR 12, FluentValidation 11
- ✅ Solution builds successfully (`dotnet build` passes)
- ✅ Created documentation folder structure: docs/architecture/, docs/api/, docs/security/, docs/database/, docs/integration/, docs/migration/

## Not yet implemented

- ❌ Domain model entities and EF Core configurations (will be Phase 2-3)
- ❌ Database context and migrations (will be Phase 3)
- ❌ Authentication and application/tenant authorization (OpenIddict integration, Phase 3)
- ❌ OpenAPI/Swagger generation from controllers (partial — Program.cs uses AddSwaggerGen, needs XML comments on public APIs)
- ❌ Notice/consent, rights-request and grievance workflows (will be Phase 4-6)
- ❌ Product adapter for ORBIT INSTA (will be Phase 7-8)
- ❌ SDK package with typed client libraries (Orbit.Trust.Sdk skeleton created, no typed operations)
- ❌ Docker Compose development setup (Phase 9)
- ❌ Unit tests and integration tests (Phase 10)
- ❌ Health checks and readiness/liveness endpoints (Phase 9)
- ❌ Rate limiting middleware (Phase 10)
- ❌ Audit event persistence implementation (Phase 5)
- ❌ Consent withdrawal workflow (Phase 4)
- ❌ Privacy rights-request full lifecycle (Phase 4-5)
- ❌ Tenant isolation enforcement in database and application layers (Phase 4-5)
- ❌ OpenIddict OAuth 2.0/OpenID Connect configuration (Phase 3)
- ❌ Seed data for development database (Phase 9)
- ❌ Environment variable configuration and .env.example (Phase 9)
- ❌ Backup and restore documentation (Phase 9)
- ❌ Deployment documentation (Phase 9)
- ❌ SDK documentation with working examples (Phase 7-8)

## Acceptance criteria for first executable release

1. ✅ Clean restore and build from the service folder (verified: `dotnet build` succeeds)
2. ❌ Unit and integration tests pass against an isolated test database (pending)
3. ❌ Cross-tenant access tests prove isolation (pending)
4. ❌ Service-to-service authentication and secret rotation are verified (pending)
5. ❌ ORBIT INSTA adapter completes an end-to-end test without exposing credentials to the browser (pending)
6. ❌ Migration and rollback are rehearsed before live cutover (pending: migration strategy documented, not yet executed)

## Outstanding risks

- ORBIT INSTA website must not be broken during migration (constraint 1)
- Tenant isolation must be enforced at both database (RLS) and application levels
- Consent withdrawal must not auto-delete statutory records (GST 7-year hold)
- CORS must remain restricted (no `Allow-Origin: *`)
- OpenIddict OAuth configuration must be validated with actual token flows
- Migration from D1 to PostgreSQL must preserve data integrity
- Legal review gates must be passed before production deployment