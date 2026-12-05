# Roadmap

## Vision

ORBIT TRUST aims to be the leading open source privacy and compliance infrastructure for developers worldwide — a generic, extensible platform that any organization can use to meet their privacy, identity, consent, audit, and compliance requirements.

## Current Release: v1.0.0 (Phase 1-10 Step 4 Complete)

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

---

## Near Term (Q1 2027)

### Sample Application
- **Status**: 📋 Planned
- **Target**: Q1 2027
- **Details**: `examples/SamplePrivacyApp` demonstrating complete integration
  - Organization registration
  - Product registration
  - OAuth token acquisition
  - Privacy notice configuration
  - Consent recording/withdrawal
  - Privacy request submission
  - Audit event creation
  - Compliance report export

### SDK v1.0.0
- **Status**: 📋 Planned
- **Target**: Q1 2027
- **Details**: 
  - .NET SDK v1.0.0 on NuGet
  - TypeScript SDK v1.0.0 on npm
  - Python SDK (new)
  - Go SDK (new)
  - Complete API coverage
  - Integration examples for ASP.NET Core, Next.js, Astro, Cloudflare Workers

### Documentation Polish
- **Status**: 📋 In Progress
- **Target**: Q1 2027
- **Details**:
  - Complete API reference (OpenAPI/Swagger)
  - Integration guides for major frameworks
  - Deployment guides (Docker, Kubernetes, Cloudflare, AWS, Azure)
  - Migration guides
  - FAQ and troubleshooting

### Public GitHub Repository
- **Status**: 📋 Planned
- **Target**: Q1 2027
- **Details**:
  - Create public `orbit-trust` repository
  - Configure branch protection
  - Enable GitHub Actions CI/CD
  - Set up Dependabot
  - Configure security advisories
  - Publish first release (v1.0.0)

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