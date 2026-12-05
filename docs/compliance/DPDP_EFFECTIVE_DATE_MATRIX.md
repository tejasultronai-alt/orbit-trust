# DPDP Effective Date Matrix

## Overview

This matrix tracks the effective dates for all provisions of the Digital Personal Data Protection Act, 2023 (DPDP Act) and the Digital Personal Data Protection Rules, 2025 (DPDP Rules), as specified in the official Gazette notifications.

## Official Gazette References

| Notification | Reference | Date | Source |
|--------------|-----------|------|--------|
| DPDP Act Enactment | Act 26 of 2023 | 11 August 2023 | [MeitY](https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf) |
| DPDP Rules 2025 | G.S.R. 846(E) | 13 November 2025 | [MeitY](https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf) |
| Commencement Notification | G.S.R. 843(E) | 13 November 2025 | [MeitY](https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf) |

## Effective Date Matrix

### Phase 1: 13 November 2025 (Immediate)

| Provision | Reference | Description | ORBIT TRUST Requirement Code |
|-----------|-----------|-------------|------------------------------|
| Preliminary | Rule 1 | Short title, extent, commencement | - |
| Definitions | Rule 2 | Definitions of terms used in Rules | - |
| Miscellaneous | Rules 17-21 | Repeal, savings, transitional provisions | - |

**Applicable to:** All Data Fiduciaries operating in India or processing Indian residents' data.

### Software Impact
- Basic definitions and scope apply immediately
- No specific software implementation required for these provisions
- Foundation for subsequent provisions

---

### Phase 2: 13 November 2026 (1 Year After Notification)

| Provision | Reference | Description | ORBIT TRUST Requirement Code |
|-----------|-----------|-------------|------------------------------|
| Consent Manager Registration | Section 6(9) | Registration of Consent Managers with Data Protection Board | DPDP-R4-1 (partial) |
| Data Protection Board | Section 27(1)(d) | Establishment and functions of Data Protection Board | DPDP-S16-1 |
| Consent Notice Requirements | Rule 4 | Itemized consent notice with specific elements | DPDP-R4-1 |

**Applicable to:** Data Fiduciaries requiring Consent Manager registration; Data Protection Board establishment; all Data Fiduciaries for consent notice requirements.

### Software Impact
- **Consent Manager Registration (Section 6(9))**: ORBIT TRUST is NOT a Consent Manager. Organizations seeking registration must apply directly to the Data Protection Board.
- **Data Protection Board (Section 27(1)(d))**: Government request handling with legal verification before disclosure.
- **Consent Notice (Rule 4)**: Versioned privacy notice registry with itemized consent notice requirements.

---

### Phase 3: 13 May 2027 (18 Months After Notification)

| Provision | Reference | Description | ORBIT TRUST Requirement Code |
|-----------|-----------|-------------|------------------------------|
| Consent Framework | Rule 3 | Consent requirements and conditions | DPDP-S8-1, DPDP-S8-2 |
| Consent Withdrawal | Rule 5 | Consent withdrawal procedure | DPDP-R5-1 |
| Data Principal Rights | Rule 6 | Procedure for exercising rights | DPDP-R6-1 |
| Personal Data Breach | Rule 7 | Breach notification requirements | DPDP-R7-1, DPDP-S12-2 |
| Data Retention & Erasure | Rule 8 | Retention and erasure requirements | DPDP-R8-1, DPDP-S12-1 |
| Children's Data | Rule 9 | Processing of children's personal data | DPDP-S9-1 |
| Data Protection Impact Assessment | Rule 10 | DPIA requirements | (Future) |
| Data Protection Officer | Rule 11 | DPO appointment requirements | (Future) |
| Data Processor | Rule 11 | Data Processor obligations | DPDP-S13-1 |
| Cross-Border Transfers | Rule 12 | Cross-border data transfer requirements | DPDP-S14-1 |
| Data Protection Board | Rule 13 | Board procedures | DPDP-S16-1 |
| Penalties | Rule 14 | Penalty provisions | DPDP-S17-1 |
| Government Information Requests | Rule 10 | Government information requests | DPDP-R10-1, DPDP-R10-1 |
| Research Exemption | Rule 22 | Research and statistical purposes | (Future) |
| Miscellaneous | Rule 23 | Miscellaneous provisions | - |

**Applicable to:** All Data Fiduciaries and Data Processors operating in India or processing Indian residents' data.

### Software Impact
Full implementation of all procedural requirements:
- Consent management with granular controls
- Data Principal rights workflows
- Breach notification within 72 hours
- Purpose-based retention with legal hold
- Children's data with parental consent
- Cross-border transfer tracking
- Government request handling with legal verification
- Compliance evidence collection

---

## Effective Date Summary Table

| Phase | Date | Provisions | Key Software Capabilities |
|-------|------|------------|---------------------------|
| 1 | 13 Nov 2025 | Rules 1, 2, 17-21 | Foundation definitions |
| 2 | 13 Nov 2026 | Section 6(9), Section 27(1)(d), Rule 4 | Consent Manager reg, DP Board, Consent notice |
| 3 | 13 May 2027 | Rules 3, 5-16, 22, 23 | Full procedural implementation |

---

## Verification Checklist

### For Organizations Implementing ORBIT TRUST

#### By 13 November 2025
- [ ] Review DPDP Act definitions and scope
- [ ] Identify if organization is a Data Fiduciary/Processor
- [ ] Map personal data processing activities
- [ ] Assess current consent mechanisms

#### By 13 November 2026
- [ ] Implement versioned privacy notice registry (Rule 4)
- [ ] Prepare for Consent Manager registration if applicable (Section 6(9))
- [ ] Establish Data Protection Board cooperation procedures (Section 27(1)(d))
- [ ] Review and update consent notices for itemized requirements (Rule 4)

#### By 13 May 2027
- [ ] Implement granular consent management (Rule 3)
- [ ] Deploy consent withdrawal mechanism (Rule 5)
- [ ] Deploy Data Principal rights workflow (Rule 6)
- [ ] Implement breach notification within 72 hours (Rule 7)
- [ ] Deploy purpose-based retention with legal hold (Rule 8)
- [ ] Implement children's data parental consent (Rule 9)
- [ ] Implement cross-border transfer tracking (Rule 12)
- [ ] Deploy government request handling with legal verification (Rule 10)
- [ ] Implement compliance evidence dashboard (Rule 14)
- [ ] Configure applicable exemptions (Rule 22)

---

## Monitoring & Updates

### Official Sources to Monitor
1. **MeitY Website**: https://www.meity.gov.in/documents/act-and-policies
2. **Official Gazette**: https://www.egazette.nic.in/
3. **Data Protection Board Website** (when established)
4. **Parliamentary Updates**: Digital Personal Data Protection (Amendment) Bills

### Amendment Tracking
ORBIT TRUST tracks amendments through:
- `LegalAmendment` entity for framework amendments
- `LegalEffectiveDate` for provision-level commencement dates
- `LegalRequirement.IsHistorical` for versioned requirements
- `ComplianceReviewHistory` for reassessment triggers

---

## Disclaimer

**This matrix is a software implementation reference only.** It does not constitute legal advice. Organizations must:

1. Verify all dates against official Gazette notifications
2. Engage qualified legal counsel for applicability assessment
3. Monitor official sources for amendments and corrigenda
4. Not rely solely on this matrix for regulatory compliance decisions

**Last Updated:** Based on G.S.R. 843(E) dated 13 November 2025 and G.S.R. 846(E) dated 13 November 2025.
**Corrigendum:** Reviewed corrigendum dated 16 December 2025 - no substantive changes to effective dates.