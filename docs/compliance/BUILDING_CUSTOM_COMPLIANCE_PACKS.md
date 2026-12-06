# Building Custom Compliance Packs

## Overview

This guide explains how to create custom compliance packs for jurisdictions not yet covered by ORBIT TRUST's built-in packs. The architecture is designed to be extensible, allowing any organization or community to contribute compliance packs for their local privacy laws.

## Compliance Pack Structure

A compliance pack is a self-contained package that includes:

1. **Jurisdiction Definition** - Country/state/region metadata
2. **Legal Framework Registry** - Acts, Regulations, Rules
3. **Source Documents** - Official PDFs, Gazette notifications, URLs
4. **Effective Dates** - Commencement timeline for each provision
5. **Legal Requirements** - Clause-by-clause mapping to software capabilities
6. **Evidence Requirements** - What evidence is needed for each requirement
7. **Compliance Pack Manifest** - Pack metadata and version info

## Step-by-Step Creation Guide

### Phase 1: Research & Legal Analysis

#### 1. Identify Official Sources
- Government gazette/official journal URLs
- Legislative database (parliament/congress website)
- Regulatory authority website (Data Protection Authority, etc.)
- Official translations (if not in English)

#### 2. Map Legal Structure
```
Act/Statute
  ├── Sections/Articles
  │   ├── Subsections
  │   └── Clauses
  ├── Rules/Regulations
  │   ├── Rules
  │   │   ├── Sub-rules
  │   └── Schedules
  └── Notifications/Guidelines
      ├── Commencement notifications
      ├── Exemptions
      └── Procedural rules
```

#### 3. Track Effective Dates
Many laws have phased commencement. Document:
- Each provision's effective date
- Commencement notification reference
- Applicability conditions (who/what it applies to)
- Any transitional provisions

### Phase 2: Create Domain Entities

#### 1. JurisdictionRegistry
```csharp
var jurisdiction = new JurisdictionRegistry
{
    Code = "XX",           // ISO 3166-1 alpha-2
    Name = "Country Name",
    Type = "country",      // country, state, region, supranational
    Alpha3Code = "XXX",
    NumericCode = "123",
    OfficialLanguages = "en,xx",
    IsActive = true
};
```

#### 2. LegalFrameworkRegistry
```csharp
var framework = new LegalFrameworkRegistry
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

#### 3. LegalSourceDocument
```csharp
var doc = new LegalSourceDocument
{
    JurisdictionId = jurisdictionId,
    LegalFrameworkId = frameworkId,
    DocumentType = "act",  // act, rule, notification, guideline, circular
    Reference = "Official reference",
    Title = "Document title",
    PublicationDate = new DateTime(202X, X, X),
    EffectiveDate = new DateTime(202X, X, X),
    GazetteUrl = "https://gazette.gov/...",
    SourceUrl = "https://official.gov/...",
    Language = "en",
    Summary = "Brief summary",
    IsVerified = true
};
```

#### 4. LegalEffectiveDate
```csharp
var ed = new LegalEffectiveDate
{
    LegalFrameworkId = frameworkId,
    ProvisionReference = "Article 6(1), Article 7",
    Description = "Lawful processing and consent",
    CommencementNotification = "Official Journal L 119",
    GazetteReference = "OJ L 119, 4.5.2016",
    SourceUrl = "https://eur-lex.europa.eu/...",
    EffectiveDate = new DateTime(2018, 5, 25),
    IsEffective = true,
    ApplicabilityCondition = "all_controllers_processors"
};
```

#### 5. LegalRequirement
```csharp
var req = new LegalRequirement
{
    LegalFrameworkId = frameworkId,
    RequirementCode = "GDPR-A6-1",  // Jurisdiction-Framework-Section
    ActNumber = "Regulation (EU) 2016/679",
    RuleSection = "Article 6(1)",
    GazetteReference = "OJ L 119, 4.5.2016",
    SourceUrl = "https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=CELEX:32016R0679",
    PublicationDate = new DateTime(2016, 5, 4),
    EffectiveDate = new DateTime(2018, 5, 25),
    ApplicabilityCondition = "all_controllers",
    ResponsibleRole = "controller",
    SoftwareImplementation = "Must implement lawful basis selection for each processing activity",
    EvidenceRequirement = "Processing activity register with lawful basis per activity",
    ReviewStatus = "pending_review",
    IsHistorical = false
};
```

#### 6. ComplianceEvidenceRequirement
```csharp
var ev = new ComplianceEvidenceRequirement
{
    LegalRequirementId = requirementId,
    EvidenceType = "document",  // document, log, configuration, export, audit_report
    Description = "Record of processing activities (Article 30)",
    ExpectedFormat = "json",
    IsMandatory = true,
    CollectionFrequency = "on_change",
    IsAutoGeneratable = true,
    GenerationEndpoint = "/api/processing-activities/export"
};
```

#### 7. CompliancePack
```csharp
var pack = new CompliancePack
{
    Code = "eu-gdpr",
    Name = "EU GDPR Compliance Pack",
    JurisdictionId = euJurisdictionId,
    Description = "EU General Data Protection Regulation compliance pack",
    Version = "1.0.0",
    IsEnabled = false,
    IsCorePack = false,
    MinimumOrbitTrustVersion = "1.0.0",
    Maintainer = "Community Contributors",
    SourceUrl = "https://github.com/orbit-trust/compliance-pack-eu-gdpr",
    License = "Apache-2.0"
};
```

### Phase 3: Seed Data Script

Create a seed script following the pattern in `OrbitTrustSeed.cs`:

```csharp
public static async Task SeedCustomPackAsync(OrbitTrustDbContext context)
{
    // 1. Jurisdiction
    var jurisdiction = await EnsureJurisdiction(context, "XX", "Country Name");
    
    // 2. Framework
    var framework = await EnsureFramework(context, jurisdiction.Id, "LAW", "Law Name");
    
    // 3. Source Documents
    await EnsureSourceDocuments(context, jurisdiction.Id, framework.Id);
    
    // 4. Effective Dates
    await EnsureEffectiveDates(context, framework.Id);
    
    // 5. Requirements
    await EnsureRequirements(context, framework.Id);
    
    // 6. Evidence Requirements
    await EnsureEvidenceRequirements(context);
    
    // 6. Compliance Pack
    await EnsureCompliancePack(context, jurisdiction.Id);
}
```

### Phase 4: Testing & Validation

#### 1. Run Migration
```bash
dotnet ef migrations add "AddCustomCompliancePack"
dotnet ef database update
```

#### 2. Verify Seed Data
```bash
dotnet run --project src/backend/src/Orbit.Trust.Api --seed-only
```

#### 3. Validate Requirements Coverage
```bash
curl -X GET "http://localhost:5000/api/legal-requirements?frameworkId={id}" \
  -H "Authorization: Bearer {token}"
```

#### 3. Test Applicability Assessment
```bash
curl -X POST "http://localhost:5000/api/applicability-assessments/batch" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{"organizationId":"...", "legalFrameworkId":"...", "assessments":[...]}'
```

### Phase 5: Documentation

Create the following documentation files:

1. **PACK_NAME_PACK.md** - Main pack documentation (like INDIA_DPDP_PACK.md)
2. **PACK_NAME_EFFECTIVE_DATE_MATRIX.md** - Effective date timeline
3. **PACK_NAME_APPLICABILITY_GUIDE.md** - Applicability assessment guide
4. **LEGAL_SOURCES.md** - Table of all official sources with URLs and verification status

### Phase 5: Community Submission

#### Contribution Process
1. Fork the ORBIT TRUST repository
2. Create compliance pack in `src/compliance-packs/{pack-code}/`
4. Add documentation in `docs/compliance/{pack-code}/`
5. Add seed data in `OrbitTrustSeed.cs` (or separate seed file)
6. Add migration
6. Submit Pull Request with:
   - Legal research summary
   - Official source verification
   - Test results
   - Documentation

#### Review Criteria
- ✅ Official sources verified (Gazette, official government URLs)
- ✅ Effective dates match official commencement notifications
- ✅ Requirements mapped to actual legal text (not interpretations)
- ✅ No legal advice - only software capability mappings
- ✅ No claim of certification or government approval
- ✅ Apache 2.0 license for code, CC-BY-4.0 for documentation
- ✅ No proprietary/licensed third-party content

## Example: EU GDPR Pack Structure

```
src/compliance-packs/eu-gdpr/
├── seed/
│   ├── Jurisdiction_EU.cs
│   ├── Framework_GDPR.cs
│   ├── SourceDocuments.cs
│   ├── EffectiveDates.cs
│   ├── Requirements_ChapterII.cs   # Principles
│   ├── Requirements_ChapterIII.cs  # Rights
│   ├── Requirements_ChapterIV.cs   # Controller/Processor
│   ├── Requirements_ChapterV.cs    # Transfers
│   ├── EvidenceRequirements.cs
│   └── CompliancePack.cs
├── docs/
│   ├── EU_GDPR_PACK.md
│   ├── GDPR_EFFECTIVE_DATE_MATRIX.md
│   ├── GDPR_APPLICABILITY_GUIDE.md
│   └── LEGAL_SOURCES.md
└── tests/
    ├── SeedDataTests.cs
    └── ApplicabilityTests.cs
```

## Best Practices

### Legal Accuracy
- ✅ Quote exact legal text in SourceUrl references
- ✅ Link to official Gazette/Journal, not secondary sources
- ❌ Don't interpret law - map to software capabilities only
- ❌ Don't claim "compliance guaranteed"

### Versioning
- Start at 1.0.0 for initial release
- Increment Minor for new requirements
- Increment Patch for corrections
- Preserve historical versions (IsHistorical)

### Testing
- Test seed data idempotency (re-run safe)
- Test organization pack enable/disable
- Test applicability assessment workflow
- Test evidence generation endpoints

### Maintenance
- Monitor official sources for amendments
- Process LegalAmendment within 30 days
- Notify pack users of changes
- Update pack version per semantic versioning

## Legal Disclaimer for Pack Authors

**All compliance packs must include this disclaimer:**

> This compliance pack is a software implementation aid only. It does not constitute legal advice, guarantee legal compliance, or constitute government certification. Organizations must engage qualified legal counsel for jurisdiction-specific advice. The pack authors and ORBIT TRUST do not assume liability for legal compliance outcomes.

## Resources

- [Compliance Pack Architecture](../COMPLIANCE_PACK_ARCHITECTURE.md)
- [Legal Versioning & Amendments](../LEGAL_VERSIONING.md)
- [India DPDP Pack Example](../INDIA_DPDP_PACK.md)
- [ORBIT TRUST GitHub](https://github.com/tejasultronai-alt/orbit-trust)
