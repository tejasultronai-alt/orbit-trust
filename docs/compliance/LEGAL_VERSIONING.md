# Legal Versioning & Amendment Tracking

## Overview

This document describes how ORBIT TRUST handles legal versioning, amendment tracking, and requirement evolution to ensure compliance evidence remains valid and traceable as laws change.

## Versioning Principles

### 1. Immutable Historical Records
- **Never delete or overwrite** legal requirements
- **Mark superseded versions** with `IsHistorical = true`
- **Preserve original evidence** linked to historical requirements
- **Full audit trail** from original to current version

### 2. Semantic Versioning for Legal Requirements
```
Major.Minor.Patch
```
- **Major**: Fundamental change in legal obligation (new Act, repealed section)
- **Minor**: Amendment changing scope or requirements (new Rule, amended Section)
- **Patch**: Clarification, corrigendum, typographical correction

### 3. Amendment Processing Workflow

```mermaid
graph TD
    A[New Amendment Published] --> B[Create LegalAmendment Record]
    B --> C[Identify Affected Requirements]
    C --> D[For Each Requirement]
    D --> E{Substantive Change?}
    E -->|Yes| F[Create New Version]
    E -->|No| G[Update Metadata Only]
    F --> H[Mark Original IsHistorical=true]
    H --> I[Link New Version to Amendment]
    G --> J[Update ReviewStatus]
    I --> K[Generate Reassessment Tasks]
    J --> K
    K --> L[Notify Affected Organizations]
```

## Entity Relationships

```
LegalFrameworkRegistry (1) ──< (N) LegalAmendment
LegalFrameworkRegistry (1) ──< (N) LegalRequirement
LegalFrameworkRegistry (1) ──< (N) LegalSourceDocument
LegalFrameworkRegistry (1) ──< (N) LegalEffectiveDate

LegalRequirement (1) ──< (N) LegalRequirement (Historical versions)
LegalRequirement (1) ──< (N) LegalEffectiveDate
LegalRequirement (1) ──< (N) ComplianceMapping
LegalRequirement (1) ──< (N) ApplicabilityAssessment
LegalRequirement (1) ──< (N) ComplianceEvidenceRequirement
LegalRequirement (1) ──< (N) ComplianceReviewHistory

LegalAmendment (1) ──< (N) LegalRequirement (new versions)
```

## Amendment Processing

### Trigger Events
1. **Official Amendment Published** (Gazette notification)
2. **Corrigendum Issued** (Typographical/clarification corrections)
3. **New Commencement Notification** (Effective date changes)
4. **Judicial Interpretation** (Court rulings affecting interpretation)
5. **Regulatory Guidance** (Official clarifications from Data Protection Board)

### Processing Steps

#### 1. Record the Amendment
```json
{
  "legalFrameworkId": "dpdp-framework-id",
  "amendmentNumber": "G.S.R. XXX(E)",
  "title": "Amendment to DPDP Rules 2025",
  "gazetteReference": "G.S.R. XXX(E) dated DD-MM-YYYY",
  "sourceUrl": "https://www.meity.gov.in/...",
  "publicationDate": "2026-06-15",
  "effectiveDate": "2026-07-01",
  "changesSummary": "Modified Rule 7 breach notification timeline from 72 to 48 hours",
  "isProcessed": false,
  "createdAt": "2026-06-15T10:00:00Z",
  "updatedAt": "2026-06-15T10:00:00Z"
}
```

#### 2. Identify Affected Requirements
```sql
SELECT * FROM LegalRequirement
WHERE LegalFrameworkId = @frameworkId
  AND RuleSection IN ('Rule 7', 'Section 12')
  AND IsHistorical = false;
```

#### 3. For Each Affected Requirement

**If Substantive Change:**
1. Mark original: `IsHistorical = true`, `UpdatedAt = NOW()`
2. Create new version:
   - Copy all fields from original
   - `Id = NEWID()`
   - `RequirementCode` = original + "-v2" (or increment patch)
   - Update changed fields (RuleSection, EffectiveDate, SoftwareImplementation, etc.)
   - `IsHistorical = false`
   - `ReviewStatus = "pending_review"`
   - `CreatedAt = NOW()`, `UpdatedAt = NOW()`
3. Link to amendment: `LegalAmendment.LegalRequirementIds` (or separate junction table)

**If Non-Substantive (Corrigendum/Clarification):**
1. Update original in place: `UpdatedAt = NOW()`, `ReviewStatus = "pending_review"`
2. Add note to `SoftwareImplementation` or `EvidenceRequirement` about clarification

#### 4. Mark Amendment as Processed
```json
{
  "isProcessed": true,
  "processedAt": "2026-06-20T14:30:00Z",
  "processedBy": "legal-counsel-001"
}
```

#### 5. Generate Reassessment Tasks
For each affected organization:
1. Create `ApplicabilityAssessment` with `PENDING_ASSESSMENT`
2. Create `ComplianceReviewHistory` entry with `ReviewType = "amendment_triggered"`
3. Notify organization administrators
4. Update `CompliancePack` version if applicable

---

## Version Tracking in ORBIT TRUST

### RequirementCode Format
```
{Jurisdiction}-{Framework}-{Section/Rule}-{Subsection}-v{Version}
```

Examples:
- `IN-DPDP-S7-1-v1` → Section 7(1), version 1
- `IN-DPDP-S8-1-v2` → Section 8(1), version 2 (amended)
- `IN-DPDP-R7-1-v1` → Rule 7, version 1
- `EU-GDPR-A6-1-v3` → GDPR Article 6(1), version 3

### Historical Version Query
```sql
-- Get all versions of a requirement
SELECT * FROM LegalRequirement
WHERE RequirementCode LIKE 'IN-DPDP-S8-1-%'
ORDER BY CreatedAt;

-- Get current (non-historical) version
SELECT * FROM LegalRequirement
WHERE RequirementCode = 'IN-DPDP-S8-1-v2'
  AND IsHistorical = false;
```

### Evidence Preservation
When a requirement is versioned:
- **Original evidence** remains linked to historical requirement
- **New evidence** collected for new version
- **ComplianceReviewHistory** tracks transition
- **ApplicabilityAssessment** reassessed for new version

---

## Effective Date Management

### Multiple Commencement Dates
Single Act/Rule can have multiple effective dates for different provisions:

| Provision | Effective Date | Source |
|-----------|----------------|--------|
| Rules 1, 2, 17-21 | 13 Nov 2025 | G.S.R. 843(E) |
| Section 6(9), Section 27(1)(d), Rule 4 | 13 Nov 2026 | G.S.R. 843(E) |
| Rules 3, 5-16, 22, 23 | 13 May 2027 | G.S.R. 843(E) |

### Tracking in LegalEffectiveDate
```json
{
  "legalFrameworkId": "dpdp-framework-id",
  "provisionReference": "Rules 3, 5-16, 22, 23",
  "description": "Remaining procedural rules",
  "commencementNotification": "G.S.R. 843(E)",
  "gazetteReference": "G.S.R. 843(E) dated 13-11-2025",
  "sourceUrl": "https://www.meity.gov.in/...",
  "effectiveDate": "2027-05-13",
  "isEffective": false,
  "applicabilityCondition": "all_data_fiduciaries",
  "notes": "Rules 3, 5-16, 22, 23 commence on 13 May 2027 per G.S.R. 843(E)",
  "createdAt": "2025-11-15T10:00:00Z",
  "updatedAt": "2025-11-15T10:00:00Z"
}
```

### Automatic Effective Status Update
Scheduled job runs daily:
```sql
UPDATE LegalEffectiveDate
SET IsEffective = true
WHERE EffectiveDate <= GETUTCDATE()
  AND IsEffective = false;
```

---

## Compliance Pack Versioning

### Pack Versioning
- **Major**: New jurisdiction or framework added
- **Minor**: New requirements added, existing amended
- **Patch**: Bug fixes, documentation updates, metadata corrections

### Organization Pack Updates
When a CompliancePack is updated:
1. Increment pack version
2. Create new `OrganizationCompliancePack` record or update existing
3. Preserve previous configuration in history
4. Notify organization administrators
5. Trigger reassessment for changed requirements

---

## API Endpoints for Versioning

### Get Requirement History
```
GET /api/legal-requirements/{id}/history
```
Returns all versions of a requirement.

### Get Amendment Impact
```
GET /api/legal-amendments/{id}/impact
```
Returns affected requirements and reassessment status.

### Get Effective Dates
```
GET /api/legal-effective-dates?frameworkId={id}&from={date}&to={date}
```
Returns upcoming and past effective dates.

### Trigger Amendment Processing
```
POST /api/legal-amendments/{id}/process
{
  "processedBy": "legal-counsel-001"
}
```

---

## Best Practices

1. **Never delete** legal requirements - always version
2. **Process amendments promptly** - within 30 days of publication
3. **Engage legal counsel** for substantive changes
4. **Notify organizations** within 7 days of processing
5. **Preserve all evidence** linked to historical versions
5. **Test reassessment workflows** quarterly
6. **Document decisions** in `ComplianceReviewHistory`
6. **Monitor official sources** daily for new amendments

---

## India DPDP Specific Versioning

### Current Versions (as of 2025-11-15)

| Framework | Version | Status |
|-----------|---------|--------|
| DPDP Act 2023 | 1.0 (Original) | In Force |
| DPDP Rules 2025 | 1.0 (G.S.R. 846(E)) | In Force (phased) |
| Commencement | 1.0 (G.S.R. 843(E)) | Published |

### Tracked Amendments
| Amendment | Date | Status | Processed |
|-----------|------|--------|-----------|
| Corrigendum | 16 Dec 2025 | Typographical | ✅ Reviewed |
| (Future) | TBD | TBD | ⏳ Pending |

---

## Future Jurisdiction Versioning

When adding new jurisdictions (EU GDPR, US CCPA, etc.):

1. Follow same versioning scheme
2. Use jurisdiction prefix in RequirementCode (EU-GDPR-, US-CCPA-)
3. Maintain separate LegalFrameworkRegistry per jurisdiction
3. Share common entities (JurisdictionRegistry, CompliancePack) across jurisdictions
4. Enable cross-jurisdiction compliance mapping for multinational organizations

---

## Audit Trail

All versioning operations create audit entries in `AdminAuditLog`:

| ActionType | Description |
|------------|-------------|
| `LEGAL_REQUIREMENT_VERSION_CREATED` | New version created from amendment |
| `LEGAL_REQUIREMENT_MARKED_HISTORICAL` | Original marked as historical |
| `LEGAL_AMENDMENT_PROCESSED` | Amendment fully processed |
| `LEGAL_EFFECTIVE_DATE_UPDATED` | Effective date changed |
| `COMPLIANCE_PACK_VERSION_UPDATED` | Pack version incremented |