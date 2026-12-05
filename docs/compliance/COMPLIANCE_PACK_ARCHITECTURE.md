# Compliance Pack Architecture

## Overview

The Compliance Pack Architecture provides a generic, extensible framework for managing jurisdiction-specific legal compliance requirements within ORBIT TRUST. It separates the generic privacy/core infrastructure from country-specific legal obligations, allowing developers worldwide to select and configure the legal compliance frameworks applicable to their organization.

## Core Components

### 1. JurisdictionRegistry

Represents a legal jurisdiction (country, state, region, or supranational entity) with applicable privacy/data protection laws.

**Key Fields:**
- `Code` - ISO 3166-1 alpha-2 code (e.g., "IN", "US", "EU", "GB")
- `Name` - Full jurisdiction name
- `Type` - "country", "state", "region", "supranational"
- `ParentJurisdictionId` - For hierarchical jurisdictions (e.g., states within a country)

### 2. LegalFrameworkRegistry

Represents a legal framework (Act, Regulation, Directive, Rules) within a jurisdiction.

**Key Fields:**
- `JurisdictionId` - Foreign key to JurisdictionRegistry
- `Code` - Short code (e.g., "DPDP", "GDPR", "CCPA")
- `Name` - Full name (e.g., "Digital Personal Data Protection Act, 2023")
- `Type` - "act", "regulation", "directive", "rule", "notification"
- `Citation` - Official citation (e.g., "Act 26 of 2023")
- `EnactmentDate`, `PublicationDate` - Key dates
- `SourceUrl` - Official source URL

### 3. LegalAmendment

Tracks amendments to legal frameworks, creating new versions of affected requirements.

**Key Fields:**
- `LegalFrameworkId` - The framework being amended
- `AmendmentNumber` - Official amendment reference (e.g., "G.S.R. 846(E)")
- `GazetteReference` - Official Gazette notification
- `PublicationDate`, `EffectiveDate` - Key dates
- `IsProcessed` - Whether requirements have been versioned
- `ChangesSummary` - Summary of changes

### 4. LegalSourceDocument

Stores official legal documents for reference and verification.

**Document Types:** act, rule, notification, guideline, circular, corrigendum, amendment

**Key Fields:**
- `DocumentType` - Type of document
- `Reference` - Official reference (e.g., "G.S.R. 846(E)")
- `GazetteUrl`, `SourceUrl` - Official URLs
- `Sha256Hash` - Integrity verification
- `IsVerified` - Verification status

### 5. LegalEffectiveDate

Tracks effective dates for legal requirements and provisions, supporting multiple commencement dates for different provisions of the same Act.

**Key Fields:**
- `ProvisionReference` - What becomes effective (e.g., "Section 6(9)", "Rules 3,5-16")
- `CommencementNotification` - Notification reference (e.g., "G.S.R. 843(E)")
- `EffectiveDate` - When the provision takes legal effect
- `IsEffective` - Whether the date has passed
- `ApplicabilityCondition` - Who it applies to

### 6. LegalRequirement

Versioned legal requirements registry linked to LegalFrameworkRegistry.

**Key Fields:**
- `LegalFrameworkId` - Parent framework
- `RequirementCode` - Unique code within framework (e.g., "DPDP-S7-1")
- `ActNumber`, `RuleSection` - Legal references
- `GazetteReference`, `SourceUrl` - Official sources
- `EffectiveDate` - When applicable
- `ResponsibleRole` - "data_fiduciary", "data_processor", "customer"
- `SoftwareImplementation` - Required software capability
- `EvidenceRequirement` - Required evidence for compliance
- `ReviewStatus` - "pending_review", "verified", "out_of_date", "superseded"
- `IsHistorical` - Version tracking

### 6. ComplianceMapping

Maps legal requirements to specific software capabilities and operational processes.

**Key Fields:**
- `SoftwareCapability` - Capability that implements the requirement
- `ApiEndpoint` - Endpoint implementing the capability
- `OperationalProcess` - Process implementing the requirement
- `EvidenceType` - Required evidence type
- `ImplementationStatus` - "not_implemented", "partial", "implemented", "verified"
- `VerificationStatus` - "not_verified", "self_assessed", "audited", "certified"

### 7. ApplicabilityAssessment

Records whether a legal requirement applies to a specific organization, product, or processing activity.

**Assessment Results:**
- `APPLICABLE` - Requirement applies
- `NOT_APPLICABLE` - Does not apply (requires documented reason)
- `LEGAL_REVIEW_REQUIRED` - Needs legal counsel
- `PENDING_ASSESSMENT` - Not yet assessed
- `IMPLEMENTED` - Implemented with evidence
- `EVIDENCE_REQUIRED` - Needs evidence collection
- `OVERDUE` - Past due date

### 8. ComplianceEvidenceRequirement

Defines what evidence is needed to demonstrate compliance.

**Key Fields:**
- `EvidenceType` - "document", "log", "configuration", "export", "audit_report"
- `Description` - What evidence is needed
- `ExpectedFormat` - "pdf", "json", "csv", "xml", "log"
- `IsMandatory` - Whether mandatory
- `CollectionFrequency` - "once", "daily", "monthly", "on_change"
- `IsAutoGeneratable` - Can be auto-generated

### 9. ComplianceReviewHistory

Tracks compliance review history for legal requirements.

### 10. CompliancePack

A jurisdiction-specific compliance package that can be enabled/disabled per organization.

**Key Fields:**
- `Code` - Unique identifier (e.g., "india-dpdp", "eu-gdpr")
- `JurisdictionId` - Target jurisdiction
- `IsEnabled` - Whether enabled for organization
- `Version` - Semantic versioning
- `IsCorePack` - Cannot be disabled

### 11. OrganizationCompliancePack

Links an organization to a compliance pack with organization-specific configuration.

## Extensibility

New jurisdictions can be added by:
1. Adding JurisdictionRegistry entry
2. Adding LegalFrameworkRegistry entries for each Act/Regulation
3. Adding LegalSourceDocument entries for official sources
4. Adding LegalEffectiveDate entries for commencement dates
5. Creating LegalRequirement entries for each provision
6. Creating CompliancePack for the jurisdiction

## India DPDP Implementation

The India DPDP Compliance Pack (`india-dpdp`) includes:

**Jurisdiction:** India (IN)
**Frameworks:**
- DPDP Act 2023 (Act 26 of 2023)
- DPDP Rules 2025 (G.S.R. 846(E))

**Source Documents:**
- DPDP Act 2023: https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf
- DPDP Rules 2025: https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf
- Commencement Notification: https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf (G.S.R. 843(E))

**Effective Dates:**
- 13 November 2025: Rules 1, 2, 17-21
- 13 November 2026: Section 6(9), Section 27(1)(d), Rule 4
- 13 May 2027: Rules 3, 5-16, 22, 23

**Key Requirements (20+ provisions):**
- Section 7: Lawful processing grounds
- Section 8: Consent requirements and withdrawal
- Section 9: Children's data (parental consent)
- Section 10: Data Principal rights (access, correction, erasure, nomination)
- Section 12: Security safeguards and breach notification
- Section 13: Data Processor contracts
- Section 14: Cross-border transfers
- Section 16: Data Protection Board cooperation
- Rules 4-10: Consent notices, withdrawal, Data Principal rights, breach notification, retention, government requests

## Future Jurisdiction Extensions

The architecture supports adding:
- EU GDPR (`eu-gdpr`)
- UK GDPR (`uk-gdpr`)
- US State Laws: CCPA (`us-ccpa`), VCDPA (`us-vcdpa`), CPA (`us-cpa`), CTDPA (`us-ctdpa`)
- Other national laws

Each jurisdiction pack is independent and can be enabled/disabled per organization.