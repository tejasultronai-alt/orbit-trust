# India DPDP Compliance Pack

## Overview

The India DPDP Compliance Pack (`india-dpdp`) provides a comprehensive implementation of the Digital Personal Data Protection Act, 2023 (DPDP Act) and the Digital Personal Data Protection Rules, 2025 (DPDP Rules) within the ORBIT TRUST platform.

**Pack Code:** `india-dpdp`
**Jurisdiction:** India (IN)
**Version:** 1.0.0
**Maintainer:** ORBIT TRUST Team

## Legal Sources

### Primary Legislation

| Document | Reference | Source URL | Publication Date |
|----------|-----------|------------|------------------|
| Digital Personal Data Protection Act, 2023 | Act 26 of 2023 | [MeitY Official](https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf) | 11 August 2023 |
| Digital Personal Data Protection Rules, 2025 | G.S.R. 846(E) | [MeitY Official](https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf) | 13 November 2025 |
| Commencement Notification | G.S.R. 843(E) | [MeitY Official](https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf) | 13 November 2025 |

### Official Gazette References

- **DPDP Act 2023:** Gazette of India, Extraordinary, Part II, Section 1, dated 11 August 2023
- **DPDP Rules 2025:** G.S.R. 846(E), dated 13 November 2025
- **Commencement Notification:** G.S.R. 843(E), dated 13 November 2025

## Effective Date Timeline

| Date | Provisions | Status |
|------|------------|--------|
| **13 November 2025** | Rules 1, 2, 17-21 (Preliminary, definitions, miscellaneous) | ✅ Effective |
| **13 November 2026** | Section 6(9) (Consent Manager registration), Section 27(1)(d) (Data Protection Board), Rule 4 (Consent notice) | ⏳ Future |
| **13 May 2027** | Rules 3, 5-16, 22, 23 (Remaining procedural rules) | ⏳ Future |

## Mapped Legal Requirements

The following 20 key DPDP provisions are mapped to ORBIT TRUST software capabilities:

| Code | Provision | Title | Effective Date | Responsible Role | Software Capability |
|------|-----------|-------|----------------|------------------|---------------------|
| DPDP-S7-1 | Section 7(1) | Lawful processing grounds | 13 Nov 2025 | Data Fiduciary | Consent management with granular consent per purpose |
| DPDP-S7-2 | Section 7(2) | Notice at collection | 13 Nov 2025 | Data Fiduciary | Privacy notice version linked to consent records |
| DPDP-S8-1 | Section 8(1) | Consent requirements | 13 Nov 2025 | Data Fiduciary | Granular consent with clear affirmative action |
| DPDP-S8-2 | Section 8(2) | Consent withdrawal | 13 Nov 2025 | Data Fiduciary | Withdrawal mechanism with immediate effect |
| DPDP-S9-1 | Section 9(1) | Children's data / parental consent | 13 Nov 2025 | Data Fiduciary | Verifiable parental consent with age threshold |
| DPDP-S10-1 | Section 10(1) | Data Principal rights (access, correction, erasure) | 13 Nov 2025 | Data Fiduciary | Data Principal request workflow with identity verification |
| DPDP-S10-2 | Section 10(2) | Nomination | 13 Nov 2025 | Data Fiduciary | Nomination records with nominee details |
| DPDP-S12-1 | Section 12(1) | Security safeguards | 13 Nov 2025 | Data Fiduciary | Security incident register with breach notification |
| DPDP-S12-2 | Section 12(2) | Breach notification | 13 Nov 2025 | Data Fiduciary | Breach notification with Board reference and 72-hour timeline |
| DPDP-S13-1 | Section 13(1) | Data Processor contracts | 13 Nov 2025 | Data Fiduciary | DPA register with processor details and subprocessor register |
| DPDP-S14-1 | Section 14(1) | Cross-border transfers | 13 Nov 2025 | Data Fiduciary | Transfer records with adequacy/SCCs/BCRs |
| DPDP-S16-1 | Section 16(1) | Data Protection Board cooperation | 13 Nov 2025 | Data Fiduciary | Government request register with legal verification |
| DPDP-S17-1 | Section 17(1) | Penalties / compliance evidence | 13 Nov 2025 | Data Fiduciary | Compliance evidence dashboard with audit trail |
| DPDP-R4-1 | Rule 4 | Consent notice requirements | 13 Nov 2026 | Data Fiduciary | Versioned privacy notice registry with itemized content |
| DPDP-R5-1 | Rule 5 | Consent withdrawal | 13 May 2027 | Data Fiduciary | Withdrawal mechanism as easy as giving consent |
| DPDP-R6-1 | Rule 6 | Data Principal rights procedure | 13 May 2027 | Data Fiduciary | Data Principal request workflow with timeline tracking |
| DPDP-R7-1 | Rule 7 | Personal data breach notification | 13 May 2027 | Data Fiduciary | Breach notification with 72-hour timeline and Board reference |
| DPDP-R8-1 | Rule 8 | Retention and erasure | 13 May 2027 | Data Fiduciary | Purpose-based retention with legal hold and erasure audit |
| DPDP-R10-1 | Rule 10 | Government information requests | 13 May 2027 | Data Fiduciary | Government request register with legal verification and SHA-256 manifest |

## ORBIT TRUST Software Capabilities Mapping

Each requirement is mapped to specific ORBIT TRUST capabilities:

### Consent Management
- **ConsentLedger**: Append-only ledger with SHA-256 hash chain integrity
- **PrivacyNoticeRegistry**: Versioned notices with publication workflow
- **ConsentLedgerService**: Granular consent recording, withdrawal, chain verification

### Data Principal Rights
- **DataPrincipalRequest**: Access, correction, erasure, nomination workflows
- **Identity verification**: Proportionate verification methods
- **Resolution tracking**: Timeline tracking with resolution summaries

### Security & Breach
- **SecurityIncident**: Breach impact assessment, containment, root cause
- **PersonalDataBreach**: Rule 7 compliance with Board/Data Principal notification
- **72-hour timeline**: Automated timeline tracking with Board reference

### Data Processing Agreements
- **DataProcessingAgreement**: Written contracts with processing instructions
- **SubprocessorRegistry**: Subprocessor register with DPA signing and notification
- **Cross-border tracking**: Adequacy decisions, SCCs, BCRs

### Retention & Erasure
- **RetentionPolicy**: Purpose-based retention with legal hold
- **LegalHold**: Prevents deletion during litigation/investigation
- **Erasure audit trail**: Complete audit trail for compliance

### Government Requests
- **GovernmentRequest**: Legal verification before disclosure
- **EvidenceExport**: SHA-256 manifest, encrypted storage, approval workflow
- **Disclosure history**: Complete audit trail of what was disclosed

### Compliance Evidence
- **ComplianceEvidence**: Neutral statuses (COMPLIANT_EVIDENCE_AVAILABLE, ACTION_REQUIRED, etc.)
- **ComplianceMapping**: Law-to-implementation traceability
- **ApplicabilityAssessment**: Organization-specific legal assessment

## Applicability Assessment

Each organization must assess applicability based on:

| Factor | Consideration |
|--------|---------------|
| Organization Type | Individual, sole proprietorship, partnership, company |
| Country of Operation | India, or processing Indian residents' data |
| Data Principal Location | Indian residents' personal data |
| Processing Location | Processing occurring in India |
| Data Types | Personal data, sensitive personal data, children's data |
| Legal Role | Data Fiduciary, Data Processor, or both |
| Products | Which products process personal data |
| Exemptions | Research, statistical, journalistic exemptions |

## Compliance Evidence Requirements

For each requirement, the following evidence types are needed:

| Evidence Type | Format | Frequency | Auto-generatable |
|---------------|--------|-----------|------------------|
| Consent records | JSON/CSV | On change | Yes |
| Privacy notice versions | PDF/JSON | On publish | Yes |
| Data Principal request logs | JSON/CSV | On request | Yes |
| Breach notification records | PDF/JSON | On incident | Partial |
| DPA register | JSON/CSV | On change | Yes |
| Retention policies | JSON/CSV | On change | Yes |
| Government request logs | JSON/CSV | On request | Partial |
| Compliance review reports | PDF | Periodic | No |

## Enabling the Pack

```bash
# Enable India DPDP pack for your organization
POST /api/compliance-packs/india-dpdp/enable
{
  "organizationId": "your-org-id",
  "configuration": {
    "ageThreshold": 18,
    "breachNotificationHours": 72,
    "dataPrincipalResponseDays": 30
  }
}
```

## Compliance Dashboard

The dashboard shows:
- Enabled jurisdictions and frameworks
- Applicable requirements with status
- Upcoming effective dates
- Pending assessments
- Missing evidence
- Overdue actions
- Legal amendments

## Limitations & Legal Review Required

**This compliance pack does not constitute legal advice.** The following items require external legal review:

- Determination of "Significant Data Fiduciary" status
- Cross-border transfer adequacy assessments
- Industry-specific exemptions (healthcare, financial services)
- Government notification exemptions
- Penalty calculations and enforcement proceedings

**ORBIT TRUST does not claim to be a Registered Consent Manager** under Section 6(9) of the DPDP Act. The Consent Manager registration requirement (effective 13 November 2026) applies to entities seeking formal registration with the Data Protection Board.

## Corrigendum & Amendments

**Corrigendum dated 16 December 2025:** The official corrigendum to the DPDP Rules 2025 has been reviewed. No substantive changes to the mapped requirements were identified. The corrigendum primarily addresses typographical corrections and clarification of rule numbering.

## Verification & Sources

All legal references in this pack are traced to official sources:

| Requirement | Official Source | Verified |
|-------------|----------------|----------|
| DPDP Act 2023 | [MeitY Official PDF](https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf) | ✅ |
| DPDP Rules 2025 | [MeitY Official PDF](https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf) | ✅ |
| Commencement Notification | [MeitY Official PDF](https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf) | ✅ |

## Disclaimer

**This compliance pack is a software implementation aid only.** It does not guarantee legal compliance. Organizations must:

1. Conduct their own legal applicability assessment
2. Engage qualified legal counsel for jurisdiction-specific advice
3. Maintain independent compliance documentation
4. Monitor for legislative amendments
4. Not rely solely on software-generated evidence for regulatory submissions

**ORBIT TRUST is not a Registered Consent Manager** and does not claim government certification. This pack is a software implementation aid for organizations building their own compliance programs.