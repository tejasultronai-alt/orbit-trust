# Changelog

All notable changes to ORBIT TRUST will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.0] - 2026-12-06 (Initial public release)

### Added

- Phase 10 Step 4: India DPDP Compliance Pack with 20+ legal requirements
- Phase 10 Step 3: Multi-organization, multi-tenant isolation
- Phase 10 Step 2: Generic core architecture (32 entities, 17 services, 17 controllers)
- Phase 10 Step 1: Functional acceptance audit for Phase 9
- JurisdictionRegistry, LegalFrameworkRegistry, LegalAmendment, LegalSourceDocument, LegalEffectiveDate entities
- ComplianceMapping, ApplicabilityAssessment, ComplianceEvidenceRequirement, ComplianceReviewHistory entities
- LegalSourceDocument, LegalEffectiveDate, CompliancePack, OrganizationCompliancePack entities
- India DPDP Compliance Pack (india-dpdp) with 20 key provisions
- Legal source documents: DPDP Act 2023, DPDP Rules 2025, Commencement Notification
- Legal effective dates: 13 Nov 2025, 13 Nov 2026, 13 May 2027
- Compliance pack architecture documentation
- India DPDP pack documentation with 20 mapped provisions
- DPDP Effective Date Matrix
- DPDP Applicability Guide
- Legal Versioning & Amendment Tracking guide
- Building Custom Compliance Packs guide
- Future Jurisdictions roadmap
- SDK Verification guide

- 7-project modular monolith (.NET 10, Clean Architecture)
- OAuth 2.0 / OpenID Connect with OpenIddict 7.10.1
- RS256 JWT tokens via OpenIddict Server
- Cryptographic token validation via OpenIddict Validation
- Scope-based authorization (consents.read/write, privacy.read/write)
- Rate limiting with fixed windows
- CORS with explicit allowlist
- Structured JSON audit logging with correlation IDs
- SHA-256 IP pseudonymization
- Database least privilege (migration vs runtime roles)
- Zero vulnerable dependencies (Pkcs removed)
- PostgreSQL with EF Core, 23 tables with constraints/indexes
- Product Registry, Consent Management, Privacy Notices
- Data Principal Rights (PrivacyRequest)
- Data Inventory, Data Processor Registry
- Security Incident Management
- Retention Policies
- Government Request Management
- Evidence Export with SHA-256 manifests
- Legal Requirement Registry with effective dates
- India DPDP Act 2023 mappings (Phase 1-9)
- ORBIT INSTA TypeScript adapter
- Docker multi-stage build
- 9+ operational guides
- OpenIddict 7.10.1 alignment (NU1603 warnings eliminated)

### Changed

- Organization entity enhanced with legal fields, status, settings, navigation properties
- ProductRegistry now organization-scoped with OrganizationId FK
- ServiceClient now organization-scoped
- UserIdentity enhanced with memberships, navigation properties
- All Phase 9 entities updated with OrganizationId FK
- ConsentRecord.IsActive changed from computed property to property with private setter
- LegalRequirement now references LegalFrameworkRegistry
- Global query filters updated for organization-scoped entities
- Seed data rewritten for multi-org support with default organization
- LegalRequirement now includes navigation to ComplianceMapping, ApplicabilityAssessment, EvidenceRequirements, ReviewHistory, EffectiveDates

### Fixed

- ConsentRecord.IsActive query filter issue (now property with setter)
- Duplicate ConfigureGrievanceCase method
- Missing #endregion for Entity Configurations - Core region
- Duplicate DbSet definitions in DbContext
- String.Empty. trailing periods in entity initializers

### Security

- Multi-organization isolation enforced via global query filters
- Organization-scoped unique indexes on all entities
- Ownership validation on all write operations
- SHA-256 IP hashing in audit logs
- Encrypted evidence exports with SHA-256 manifests
- RS256 JWT signing
- PBKDF2-SHA256 client secret hashing
- Rate limiting with 429 responses
- CORS explicit allowlist
- SHA-256 IP pseudonymization in audit logs
- Database least privilege roles
- Zero vulnerable dependencies

### Documentation

- 9+ operational guides
- Phase 8 Final Report
- Implementation Status tracking

---

### Release

- Replaced the malformed, modified license text with the unmodified Apache License 2.0.
- Preserved ORBIT and ORBIT TRUST trademark reservations in NOTICE and TRADEMARKS.md, separately from the software license.
- Centralized .NET release version and repository/license package metadata for v1.0.0.

## [0.9.0] - 2026-11-20 (Phase 1-7 Complete)

### Added
- Core domain entities (Product, Tenant, Organization, Consent, Privacy)
- OpenIddict integration with EF Core
- OAuth 2.0 Client Credentials flow
- Consent capture and withdrawal
- Privacy request workflow
- Data inventory and processor registry
- Retention policies
- Security incident management
- Government request handling
- Evidence export with SHA-256
- Legal requirement registry
- Basic audit logging
- OpenIddict 7.10.1 integration

---

## [0.8.0] - 2026-11-10 (Phase 1-5 Complete)

### Added
- Domain model (Product, Tenant, Organization, Consent, Privacy)
- EF Core with PostgreSQL
- OpenIddict Core setup
- Basic API controllers
- Swagger/OpenAPI documentation
- EF Core migrations
- Seed data

---

## [0.1.0] - 2026-11-01 (Initial Scaffold)

### Added
- 7-project solution structure
- Project references
- Basic folder structure
- .gitignore, .editorconfig
- README with project overview

---

## Versioning Policy

- **Major** - Breaking changes, new major compliance packs, architecture changes
- **Minor** - New features, new compliance packs, non-breaking enhancements
- **Patch** - Bug fixes, security patches, documentation updates, dependency updates

## Release Process

1. Update version in `Directory.Build.props`
2. Update CHANGELOG.md
3. Create git tag: `git tag -a v1.2.3 -m "Release v1.2.3"`
4. Push tag: `git push origin v1.2.3`
5. GitHub Actions builds and publishes
6. Create GitHub Release with changelog

## Deprecation Policy

- Minimum 2 minor versions notice for breaking changes
- Deprecation warnings in code and documentation
- Migration guide for breaking changes
- Support for deprecated features for 2 minor versions