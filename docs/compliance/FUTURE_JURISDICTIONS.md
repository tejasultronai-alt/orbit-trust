# Future Jurisdiction Extensions

## Overview

This document outlines the roadmap and template for adding new jurisdiction-specific compliance packs to ORBIT TRUST. The architecture is designed to be jurisdiction-agnostic, allowing any privacy law to be implemented as a compliance pack.

## Supported Jurisdictions (Planned)

| Jurisdiction | Pack Code | Status | Target Date |
|--------------|-----------|--------|-------------|
| **India** | `india-dpdp` | ✅ Implemented | v1.0.0 |
| **European Union** | `eu-gdpr` | 📋 Planned | Q2 2027 |
| **United Kingdom** | `uk-gdpr` | 📋 Planned | Q3 2027 |
| **California (USA)** | `us-ccpa` | 📋 Planned | Q3 2027 |
| **Virginia (USA)** | `us-vcdpa` | 📋 Planned | Q4 2027 |
| **Colorado (USA)** | `us-cpa` | 📋 Planned | Q4 2027 |
| **Connecticut (USA)** | `us-ctdpa` | 📋 Planned | Q4 2027 |
| **Utah (USA)** | `us-ucpa` | 📋 Planned | Q4 2027 |
| **Brazil** | `br-lgpd` | 📋 Planned | 2028 |
| **Canada** | `ca-cppb` | 📋 Planned | 2028 |
| **Australia** | `au-privacy` | 📋 Planned | 2028 |
| **Singapore** | `sg-pdpa` | 📋 Planned | 2028 |
| **South Africa** | `za-popi` | 📋 Planned | 2028 |

## Jurisdiction Template

Each new jurisdiction pack must include:

### 1. Jurisdiction Registry
```csharp
new JurisdictionRegistry
{
    Code = "XX",           // ISO 3166-1 alpha-2
    Name = "Full Name",
    Type = "country",      // country, state, region, supranational
    Alpha3Code = "XXX",
    NumericCode = "123",
    OfficialLanguages = "en,xx",
    IsActive = true
}
```

### 2. Legal Framework Registry
```csharp
new LegalFrameworkRegistry
{
    JurisdictionId = jurisdictionId,
    Code = "LAW-CODE",     // e.g., "GDPR", "CCPA", "LGPD"
    Name = "Full Legal Name",
    Type = "act",          // act, regulation, directive, rule, notification
    Citation = "Official citation",
    EnactmentDate = new DateTime(202X, X, X),
    PublicationDate = new DateTime(202X, X, X),
    SourceUrl = "https://official.gov/law.pdf",
    Description = "Summary of the law",
    IsInForce = true
};
```

### 3. Source Documents
At minimum:
- Primary legislation (Act/Regulation)
- Implementing rules/regulations
- Commencement notifications
- Official guidelines

### 4. Effective Dates
Phased commencement timeline with:
- Provision reference
- Commencement notification reference
- Effective date
- Applicability conditions

### 5. Legal Requirements
Clause-by-clause mapping:
- Requirement code (Jurisdiction-Framework-Section)
- Legal text reference
- Software capability mapping
- Evidence requirement
- Responsible role (controller/processor)

### 5. Evidence Requirements
For each requirement:
- Evidence type
- Expected format
- Collection frequency
- Auto-generation capability

### 6. Compliance Pack
Pack metadata:
- Code, Name, Version
- Jurisdiction reference
- Enabled/disabled by default
- Minimum ORBIT TRUST version

## Priority Implementation Order

### Tier 1: Major Markets (High Priority)
1. **EU GDPR** - Global standard, extraterritorial reach
2. **UK GDPR** - Post-Brexit UK equivalent
3. **California CCPA/CPRA** - Largest US state market
4. **Brazil LGPD** - Major emerging market

### Tier 2: US State Laws (Medium Priority)
5. **Virginia VCDPA** - Effective 2023
6. **Colorado CPA** - Effective 2023
7. **Connecticut CTDPA** - Effective 2023
8. **Utah UCPA** - Effective 2023

### Tier 3: Emerging Markets (Lower Priority)
9. **Brazil LGPD** - Comprehensive law
10. **Canada CPPA** - Bill C-27 (proposed)
11. **Australia Privacy Act** - Under reform
12. **Singapore PDPA** - Established framework
13. **South Africa POPIA** - Effective 2021

## Multi-Jurisdiction Support

### Simultaneous Pack Enablement
Organizations can enable multiple packs:
```json
{
  "organizationId": "org-123",
  "packs": [
    { "packCode": "india-dpdp", "enabled": true },
    { "packCode": "eu-gdpr", "enabled": true },
    { "packCode": "us-ccpa", "enabled": true }
  ]
}
```

### Cross-Jurisdiction Mapping
For multinational organizations:
- Single processing activity may trigger multiple jurisdictions
- Unified evidence collection where requirements overlap
- Jurisdiction-specific evidence where requirements differ
- Unified compliance dashboard with jurisdiction filters

### Conflict Resolution
When jurisdictions have conflicting requirements:
1. **Stricter standard applies** (default)
3. **Jurisdiction-specific configuration** per product/tenant
3. **Legal review required** for conflicts
4. **Documented decision** in ApplicabilityAssessment

## Technical Architecture

### Pack Isolation
Each pack is isolated:
- Separate LegalFrameworkRegistry entries
- Separate LegalRequirement entries
- Separate CompliancePack entry
- OrganizationCompliancePack links org to pack

### Shared Infrastructure
All packs share:
- JurisdictionRegistry (countries/states)
- LegalSourceDocument (storage)
- LegalEffectiveDate (tracking)
- ComplianceMapping (capabilities)
- ApplicabilityAssessment (per org)
- ComplianceEvidence (evidence)
- AdminAuditLog (audit)

### API Extensibility
New endpoints per pack:
```
GET    /api/compliance-packs/{packCode}/requirements
GET    /api/compliance-packs/{packCode}/effective-dates
GET    /api/compliance-packs/{packCode}/source-documents
POST   /api/organizations/{id}/compliance-packs/{packCode}/enable
POST   /api/organizations/{id}/compliance-packs/{packCode}/disable
GET    /api/organizations/{id}/compliance-status?packCode={code}
```

## Contribution Guidelines

### Legal Research Requirements
1. **Primary sources only** - Official gazette, legislative database, regulator website
2. **No secondary sources** - Law firm blogs, news articles, commentaries
3. **Verified URLs** - All SourceUrl must return 200 OK
4. **Official translations** - If law not in English, use official translation

### Pack Quality Checklist
- [ ] Jurisdiction registered with ISO codes
- [ ] All frameworks registered with citations
- [ ] Source documents with verified URLs
- [ ] Effective dates from official commencement notifications
- [ ] Requirements traceable to specific legal text
- [ ] Software capabilities mapped (not legal interpretations)
- [ ] Evidence requirements defined with formats
- [ ] Compliance pack manifest complete
- [ ] Seed data idempotent and tested
- [ ] Documentation with disclaimer
- [ ] Apache 2.0 license for code

### Legal Disclaimer Requirement
Every pack must include:
> This compliance pack is a software implementation aid only. It does not constitute legal advice, guarantee legal compliance, or constitute government certification. Organizations must engage qualified legal counsel for jurisdiction-specific advice. The pack authors and ORBIT TRUST do not assume liability for legal compliance outcomes.

## Testing Requirements

### Unit Tests
- Seed data idempotency
- Requirement-to-capability mapping
- Effective date calculations
- Applicability assessment logic

### Integration Tests
- Pack enable/disable workflow
- Multi-pack organization
- Applicability assessment workflow
- Evidence generation endpoints
- Cross-jurisdiction evidence sharing

### Legal Review
- Engage local legal counsel for pack review
- Document review findings
- Track review status in pack metadata

## Maintenance

### Amendment Monitoring
- Set up alerts for official gazette/legislative database
- Process amendments within 30 days
- Notify pack users of changes
- Increment pack version per semantic versioning

### Community Governance
- Pack maintainers listed in pack metadata
- Issues/PRs for corrections
- Annual review cycle
- Deprecation policy for repealed laws

## Resources

- [Compliance Pack Architecture](../COMPLIANCE_PACK_ARCHITECTURE.md)
- [Legal Versioning & Amendments](../LEGAL_VERSIONING.md)
- [Building Custom Compliance Packs](../BUILDING_CUSTOM_COMPLIANCE_PACKS.md)
- [India DPDP Pack Example](../INDIA_DPDP_PACK.md)
- [ORBIT TRUST GitHub](https://github.com/tejasultronai-alt/orbit-trust)

## Community Packs Repository

Official community packs will be hosted at:
```
https://github.com/orbit-trust/compliance-packs/
```

Structure:
```
compliance-packs/
├── india-dpdp/
├── eu-gdpr/
├── uk-gdpr/
├── us-ccpa/
├── us-vcdpa/
├── us-cpa/
├── us-ctdpa/
├── br-lgpd/
├── ca-cppb/
├── au-privacy/
├── sg-pdpa/
└── za-popi/
```

Each pack follows the structure defined in [Building Custom Compliance Packs](../BUILDING_CUSTOM_COMPLIANCE_PACKS.md).
