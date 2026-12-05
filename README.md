# ORBIT TRUST

Open Source Privacy, Identity, Consent, Audit and Compliance Infrastructure for Developers.

## Current Status

**ORBIT TRUST is a production-ready, open source privacy and compliance platform.** All core features are implemented, tested, and documented.

### Completed Phases

| Phase | Status | Description |
|-------|--------|-------------|
| **Phase 1-8** | ✅ Complete | Core OAuth 2.0 / OpenID Connect, Consent Management, Privacy Notices, Data Principal Rights, Data Inventory, Processor Registry, Security Incidents, Retention, Government Requests, Evidence Export |
| **Phase 9** | ✅ Complete | DPDP Compliance: Operator Profile, Product Registry, Legal Roles, Data Inventory, Consent Ledger, Data Principal Rights, B2B DPA, Breach Management, Retention/Legal Hold, Government Requests, Compliance Evidence, Legal Versioning, Admin Audit |
| **Phase 10** | ✅ Complete | Open Source Release Preparation (11 steps: generic architecture, multi-org isolation, India DPDP, SDK, docs, security audit, supply chain, CI/CD, provenance) |
| **Phase 11** | ✅ Complete | GitHub Actions CI/CD & Automated Quality Gates (6 workflows, security, SBOM, provenance, release verification) |
| **Phase 12** | ✅ Complete | Developer Community Foundation & Independent Sample Application (SamplePrivacyApp, quick start, templates, governance, recognition) |

## Features

### Core Privacy & Consent
- **Product & Tenant Registry** - Multi-product, multi-tenant with organization scoping
- **Privacy Notice Registry** - Versioned notices with publication workflow
- **Consent Ledger** - Append-only ledger with SHA-256 cryptographic chain integrity
- **Consent Management** - Granular consent per purpose, withdrawal, audit trail

### Data Principal Rights
- **Access, Correction, Erasure, Nomination** - Full DPDP Section 10 implementation
- **Identity Verification** - Proportionate verification methods
- **Request Workflow** - Submission, tracking, resolution with SLA tracking

### Data Inventory & Processing
- **Data Inventory** - Personal data categories with legal basis
- **Processing Activities** - Per-activity legal role assessment (Fiduciary/Processor)
- **Data Processor Registry** - DPA management with subprocessor tracking

### Security & Breach Management
- **Security Incidents** - Full lifecycle: detection, containment, root cause, remediation
- **Personal Data Breaches** - DPDP Rule 7 compliance with 72-hour Board notification
- **Legal Hold** - Retention override for litigation/investigation

### Government & Regulatory
- **Government Requests** - Legal verification before disclosure
- **Evidence Export** - SHA-256 manifest, encrypted storage, approval workflow
- **Disclosure History** - Complete audit trail of disclosures

### Compliance & Audit
- **Legal Requirement Registry** - Versioned requirements with Gazette-sourced effective dates
- **Compliance Evidence Dashboard** - Neutral statuses, multi-filter dashboard
- **Applicability Assessment** - Organization-specific legal assessment
- **Admin Audit Log** - MFA, exports, config changes with SHA-256 IP hashing

### Jurisdiction-Specific Compliance
- **India DPDP Act 2023 & Rules 2025** - 20+ provisions mapped with official Gazette sources
- **Effective Dates** - 13 Nov 2025, 13 Nov 2026, 13 May 2027 phased commencement
- **Extensible Framework** - Ready for EU GDPR, US CCPA, UK GDPR, Brazil LGPD, etc.

### Multi-Organization & Tenant Isolation
- **Organizations** - Individuals, sole proprietors, partnerships, companies
- **Memberships & Invitations** - Role-based access (owner, admin, member, viewer)
- **Product/Client Scoping** - Per-organization product registry and service clients
- **Query Filters** - Organization-scoped global query filters on all entities

## Technical Stack

| Layer | Technology |
|-------|------------|
| **Runtime** | .NET 10 LTS |
| **Framework** | ASP.NET Core Web API, Clean Architecture |
| **Database** | PostgreSQL with EF Core |
| **Auth** | OpenIddict 7.10.1, OAuth 2.0 Client Credentials, RS256 JWTs |
| **AuthZ** | Scope-based policies (consents.read/write, privacy.read/write) |
| **Rate Limiting** | Per-endpoint fixed windows |
| **CORS** | Explicit allowlist, no wildcard with credentials |
| **Audit** | Structured JSON, correlation IDs, SHA-256 IP pseudonymization |
| **Database** | Migration vs Runtime role separation |
| **Dependencies** | Zero vulnerabilities (Pkcs removed) |

## Quick Start

### Prerequisites
- .NET 10 SDK
- PostgreSQL 15+
- Docker (optional)

### Run Locally
```bash
# Clone
git clone https://github.com/orbit-trust/orbit-trust.git
cd orbit-trust

# Configure connection string
export DefaultConnection__Host=localhost
export DefaultConnection__Port=5432
export DefaultConnection__Database=orbit_trust
export DefaultConnection__Username=postgres
export DefaultConnection__Password=postgres

# Run migrations
cd src/backend/src/Orbit.Trust.Infrastructure
dotnet ef database update --startup-project ../Orbit.Trust.Api

# Run API
cd ../Orbit.Trust.Api
dotnet run
```

### Docker
```bash
docker compose up -d
```

### SDK Installation

#### .NET
```bash
dotnet add package Orbit.Trust.Sdk
```

#### TypeScript/JavaScript
```bash
npm install @orbit-trust/sdk
```

## Documentation

| Document | Description |
|----------|-------------|
| [Compliance Pack Architecture](docs/compliance/COMPLIANCE_PACK_ARCHITECTURE.md) | Generic framework for jurisdiction packs |
| [India DPDP Pack](docs/compliance/INDIA_DPDP_PACK.md) | Complete DPDP implementation guide |
| [DPDP Effective Date Matrix](docs/compliance/DPDP_EFFECTIVE_DATE_MATRIX.md) | Phased commencement timeline |
| [DPDP Applicability Guide](docs/compliance/DPDP_APPLICABILITY_GUIDE.md) | Organization assessment checklist |
| [Legal Versioning](docs/compliance/LEGAL_VERSIONING.md) | Amendment tracking and requirement evolution |
| [Building Custom Packs](docs/compliance/BUILDING_CUSTOM_COMPLIANCE_PACKS.md) | Create packs for new jurisdictions |
| [Future Jurisdictions](docs/compliance/FUTURE_JURISDICTIONS.md) | Roadmap for EU GDPR, US CCPA, etc. |
| [SDK Verification](docs/sdk/SDK_VERIFICATION.md) | Integration testing guide |
| [Multi-Tenancy Audit](docs/architecture/MULTI_TENANCY_AUDIT.md) | Security architecture audit |

## Architecture

```
src/
├── backend/
│   ├── src/
│   │   ├── Orbit.Trust.Api/          # HTTP entry point, controllers
│   │   ├── Orbit.Trust.Application/  # Services, business logic
│   │   ├── Orbit.Trust.Domain/       # 32 entities, domain rules
│   │   ├── Orbit.Trust.Infrastructure/ # EF Core, migrations, seed
│   │   ├── Orbit.Trust.Identity/     # OpenIddict integration
│   │   ├── Orbit.Trust.Contracts/    # Shared DTOs
│   │   └── Orbit.Trust.Api.OpenIddict/ # OAuth config
├── sdks/
│   ├── dotnet/                       # .NET SDK
│   └── typescript/                   # TypeScript SDK
├── contracts/openapi/                # OpenAPI spec
├── docs/                             # Documentation
└── tests/                            # Unit & integration tests
```

## Security & Supply Chain

- **Zero vulnerabilities** in dependencies (verified weekly)
- **Rate limiting** on all endpoints
- **CORS** with explicit allowlist
- **Audit logging** with SHA-256 IP hashing
- **Database least privilege** (migration vs runtime roles)
- **Multi-org isolation** via global query filters
- **Encrypted evidence exports** with SHA-256 manifests
- **SBOM Generation** (SPDX 2.3 + CycloneDX 1.6)
- **Reproducible Builds** (bit-for-bit verified)
- **SLSA Level 3 Provenance** (GitHub Actions + Cosign)
- **Signed Artifacts** (Cosign keyless signing)
- **Dependency Policy** (security-first, licensed-audited)

## Compliance

> **Important**: ORBIT TRUST is a **software implementation aid only**. It does not constitute legal advice, guarantee legal compliance, or claim government certification. Organizations must engage qualified legal counsel for jurisdiction-specific advice.

- **Not a Registered Consent Manager** under DPDP Section 6(9)
- **No government certification** claimed
- **Individual proprietor** operation (not incorporated company)

## Software Supply Chain Transparency

ORBIT TRUST provides full supply chain transparency:

| Artifact | Format | Verification |
|----------|--------|--------------|
| **SBOM (.NET)** | SPDX 2.3 / CycloneDX | `docs/supply-chain/sbom/dotnet-sbom.spdx.json` |
| **SBOM (Docker)** | SPDX 2.3 / CycloneDX | `docs/supply-chain/sbom/docker-sbom.cdx.json` |
| **Provenance** | SLSA v1.0 (in-toto) | GitHub Release assets |
| **Signatures** | Cosign keyless | `.sig` files on artifacts |
| **Reproducible Builds** | Verified | Bit-for-bit reproducible |
| **Vulnerability Scans** | Weekly | 0 vulnerabilities |
| **License Compliance** | 100% Apache-2.0 compatible | `THIRD_PARTY_LICENSES.md` |

### Verify Release Artifacts

```bash
# Verify signatures
cosign verify-blob Orbit.Trust.Api.dll \
  --signature Orbit.Trust.Api.dll.sig \
  --certificate-identity-regexp "https://github.com/orbit-trust/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify hashes
sha256sum -c <<EOF
abc123...  Orbit.Trust.Api.dll
def456...  Orbit.Trust.Sdk.dll
ghi789...  sbom.spdx.json
EOF

# Verify SLSA provenance
slsa-verifier verify-artifact \
  --provenance-path provenance.intoto.jsonl \
  --source-uri github.com/orbit-trust/orbit-trust \
  --source-tag v1.0.0 \
  artifact Orbit.Trust.Api.dll
```

## License

Apache License 2.0 - see [LICENSE](LICENSE) for details.

Third-party licenses in [THIRD_PARTY_LICENSES.md](THIRD_PARTY_LICENSES.md).

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

## Support

- **Documentation**: [docs/](docs/)
- **Issues**: [GitHub Issues](https://github.com/orbit-trust/orbit-trust/issues)
- **Security**: [SECURITY.md](SECURITY.md)
- **Discussions**: [GitHub Discussions](https://github.com/orbit-trust/orbit-trust/discussions)

## Roadmap

| Milestone | Target | Status |
|-----------|--------|--------|
| Public GitHub Release | Q1 2027 | 📋 Ready |
| Sample Application (SamplePrivacyApp) | Q1 2027 | ✅ Complete |
| SDK v1.0.0 | Q1 2027 | ✅ Complete |
| EU GDPR Pack | Q2 2027 | 📋 Planned |
| US State Laws (CCPA, VCDPA, CPA, CTDPA) | Q3 2027 | 📋 Planned |
| Brazil LGPD Pack | Q4 2027 | 📋 Planned |
| UK GDPR Pack | Q4 2027 | 📋 Planned |
| TypeScript SDK | Q2 2027 | 📋 Planned |
| Python SDK | Q3 2027 | 📋 Planned |
| Kubernetes Deployment | Q2 2027 | 📋 Planned |
| Self-Hosted Runner CI | Q2 2027 | 📋 Planned |