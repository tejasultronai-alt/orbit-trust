# Roadmap

## Vision

ORBIT TRUST aims to be the leading open source privacy and compliance infrastructure for developers worldwide — a generic, extensible platform that any organization can use to meet their privacy, identity, consent, audit, and compliance requirements.

## Current Release: v1.0.0 (Phase 1-12 Complete)

### Completed
- ✅ Core OAuth 2.0 / OpenID Connect with OpenIddict 7.10.1
- ✅ Consent Management (capture, withdrawal, ledger)
- ✅ Privacy Notices (versioned, published)
- ✅ Data Principal Rights (access, correction, erasure, nomination)
- ✅ Data Inventory & Processing Activities
- ✅ Data Processor Registry & DPA Management
- ✅ Security Incidents & Breach Notification
- ✅ Retention Policies & Legal Hold
- ✅ Government Requests & Evidence Export
- ✅ Legal Requirement Registry & Versioning
- ✅ Compliance Evidence Dashboard
- ✅ Multi-Organization & Multi-Tenant Isolation
- ✅ India DPDP Act 2023 & Rules 2025 Compliance Pack (20+ provisions)
- ✅ Generic Compliance Pack Architecture
- ✅ **Phase 10: Open Source Release Preparation (11 steps complete)**
- ✅ **Phase 11: GitHub Actions CI/CD & Automated Quality Gates (6 workflows)**
- ✅ **Phase 12: Developer Community Foundation & Independent Sample Application**

---

## Near Term (Q1 2027)

### Sample Application (SamplePrivacyApp)
- **Status**: ✅ **Complete**
- **Location**: `examples/SamplePrivacyApp/`
- **Details**: Complete independent developer demonstration
  - Connect to running ORBIT TRUST instance
  - Organization/Product/Client registration (pre-seeded)
  - OAuth token acquisition (Client Credentials flow)
  - Privacy notice configuration
  - Consent purposes configuration (3 purposes)
  - Consent recording, retrieval, withdrawal
  - Data Principal request submission & status
  - Audit event creation
  - Compliance evidence display
  - Evidence report export (JSON)
  - Test mode for individual operations
  - **Build**: ✅ PASS (0 errors, 0 warnings)

### SDK v1.0.0
- **Status**: ✅ **Complete** (.NET SDK)
- **Location**: `src/sdks/dotnet/Orbit.Trust.Sdk/`
- **Details**: 
  - .NET SDK with typed clients (Consent, Privacy, Audit)
  - HttpClient-based API communication
  - OAuth token management
  - **Build**: ✅ PASS (0 errors, 0 warnings)
- **Remaining**: TypeScript, Python, Go SDKs (Q2-Q3 2027)

### Documentation
- **Status**: ✅ **Complete** (Core + Community)
- **Location**: `docs/`
- **Details**:
  - Getting Started: Independent Developer Setup, Sample Application Guide
  - Community: Community Guide, Contributor Recognition, Governance Guide
  - CI/CD: 6 workflow guides + architecture + branch protection
  - Supply Chain: 7 guides (SBOM, provenance, reproducible builds, etc.)
  - Security: Audit, secret scanning, tenant isolation, publication checklist
  - Compliance: 8 guides (pack architecture, India DPDP, future jurisdictions, etc.)
  - Architecture: Multi-tenancy audit, compliance pack architecture
  - API Reference: OpenAPI/Swagger (auto-generated, planned)

### Public GitHub Repository
- **Status**: 📋 **Ready to Execute**
- **Target**: Q1 2027
- **Details**:
  - Staging repo complete at `E:\OpenSource\orbit-trust`
  - All workflows, templates, docs ready
  - Create public `tejasultronai-alt/orbit-trust` repository
  - Push staging content
  - Configure branch protection (main, release/*, hotfix/*)
  - Enable GitHub Actions CI/CD
  - Set up Dependabot
  - Configure security advisories
  - Publish first release (v1.0.0)

### CI/CD & Quality Gates
- **Status**: ✅ **Complete**
- **Location**: `.github/workflows/`
- **Workflows**: dotnet-ci, docker-ci, security-ci, sbom, provenance, release-verification
- **Features**: CodeQL, Trivy, Gitleaks, Dependabot, SLSA L3, Cosign signing
- **Documentation**: `docs/ci-cd/`

---

## Medium Term (Q2-Q3 2027)

### EU GDPR Compliance Pack
- **Status**: 📋 Planned
- **Target**: Q2 2027
- **Details**:
  - GDPR Articles 5-32 mapped
  - Data subject rights (Articles 15-22)
  - DPIA workflow (Article 35)
  - DPO appointment tracking (Article 37)
  - Cross-border transfers (Articles 44-50)
  - Supervisory authority cooperation
  - Representative in EU (Article 27)

### US State Privacy Laws
- **Status**: 📋 Planned
- **Target**: Q3 2027
- **Packs**:
  - California CCPA/CPRA (`us-ccpa`)
  - Virginia VCDPA (`us-vcdpa`)
  - Colorado CPA (`us-cpa`)
  - Connecticut CTDPA (`us-ctdpa`)
  - Utah UCPA (`us-ucpa`)

### UK GDPR Compliance Pack
- **Status**: 📋 Planned
- **Target**: Q3 2027
- **Details**: UK GDPR + Data Protection Act 2018

### SDK Enhancements
- **Status**: 📋 Planned
- **Target**: Q2 2027
- **Details**:
  - Python SDK (`pip install orbit-trust`)
  - Go SDK (`go get github.com/orbit-trust/sdk`)
  - Rust SDK (crate)
  - Java/Kotlin SDK (Maven/Gradle)
  - React/Next.js hooks
  - Astro integration
  - Cloudflare Workers template

### Compliance Pack Marketplace
- **Status**: 📋 Planned
- **Target**: Q3 2027
- **Details**:
  - Community pack registry
  - Pack versioning and dependencies
  - Automated validation on submit
  - Pack rating and reviews
  - Official vs community badges

---

## Long Term (2028+)

### Additional Jurisdictions
- Brazil LGPD (`br-lgpd`)
- Canada CPPA (`ca-cppb`) - Bill C-27
- Australia Privacy Act Reform (`au-privacy`)
- Singapore PDPA (`sg-pdpa`)
- South Africa POPIA (`za-popi`)
- Japan APPI (`jp-appi`)
- China PIPL (`cn-pipl`)

### Advanced Features
- **AI-Powered Compliance** - Automated applicability assessment using LLMs
- **Real-time Compliance Monitoring** - Continuous compliance scoring
- **Automated Evidence Generation** - Scheduled evidence collection
- **Compliance-as-Code** - Infrastructure-as-Code for compliance
- **Multi-cloud Deployment** - AWS, Azure, GCP, Cloudflare templates
- **Kubernetes Operator** - Native K8s deployment
- **Service Mesh Integration** - Istio, Linkerd support

### Enterprise Features
- **SSO/SAML/OIDC** - Enterprise identity integration
- **RBAC Enhancements** - Attribute-based access control (ABAC)
- **Audit Log Streaming** - Kafka, Event Hubs, CloudWatch integration
- **Advanced Analytics** - Compliance dashboards, trends, predictions
- **Workflow Engine** - Visual compliance workflow designer

---

## Release Cadence

| Release Type | Frequency | Description |
|--------------|-----------|-------------|
| **Major** | Annual | Breaking changes, new major packs, architecture changes |
| **Minor** | Quarterly | New features, new packs, enhancements |
| **Patch** | Monthly | Bug fixes, security patches, docs |

## Release Schedule (Tentative)

| Version | Target Date | Focus |
|---------|-------------|-------|
| v1.0.0 | Q1 2027 | Public release, India DPDP, Core |
| v1.1.0 | Q2 2027 | EU GDPR Pack, SDK v1.1 |
| v1.2.0 | Q3 2027 | US State Laws, UK GDPR |
| v2.0.0 | 2028 | Architecture v2, AI features |

## Community Milestones

| Milestone | Target | Status |
|-----------|--------|--------|
| 100 GitHub Stars | Q2 2027 | 📋 |
| 10 Contributors | Q2 2027 | 📋 |
| 5 Community Packs | Q3 2027 | 📋 |
| 1,000 Downloads/Month | Q4 2027 | 📋 |
| First Enterprise Adoption | 2028 | 📋 |

---

## Contributing to the Roadmap

The roadmap is a living document. Community input is welcome:

1. **Feature Requests** - Open GitHub Discussion
2. **Pack Requests** - Open Issue with `pack-request` label
3. **Priority Voting** - React to roadmap items in Discussions
4. **Implementation** - Submit PR for roadmap items

## Disclaimer

Roadmap items are best-effort estimates. Dates and features may change based on:
- Community contributions
- Legal/regulatory changes
- Resource availability
- Strategic priorities

**No dates or features are guaranteed.**
