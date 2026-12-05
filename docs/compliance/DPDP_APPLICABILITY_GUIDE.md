# DPDP Applicability Assessment Guide

## Purpose

This guide helps organizations determine whether the DPDP Act applies to their operations and which specific provisions are relevant to their data processing activities.

## Applicability Assessment Framework

### Step 1: Determine Territorial Scope

The DPDP Act applies if **ANY** of the following conditions are met:

| Criterion | Applies If | Assessment Question |
|-----------|------------|---------------------|
| **Territorial** | Processing occurs in India | Does your organization process personal data within India? |
| **Targeting** | Processing relates to offering goods/services to Indian residents | Do you offer goods/services to individuals in India? |
| **Profiling** | Processing involves profiling of Indian residents | Do you analyze behavior of individuals in India? |

**If YES to ANY → DPDP Act applies**

### Step 2: Determine Your Legal Role

| Role | Definition | Key Obligations |
|------|------------|-----------------|
| **Data Fiduciary** | Determines purpose and means of processing | Full DPDP compliance (consent, rights, security, breach, retention) |
| **Data Processor** | Processes on behalf of a Data Fiduciary | Contractual obligations, security, sub-processor management |
| **Data Principal** | Individual to whom personal data relates | Rights holder (access, correction, erasure, etc.) |

**An entity can be BOTH a Data Fiduciary (for its own processing) AND a Data Processor (for customer data).**

### Step 3: Assess Personal Data Categories

| Category | Examples | Special Requirements |
|----------|----------|---------------------|
| **Personal Data** | Name, email, phone, IP address | Standard DPDP compliance |
| **Sensitive Personal Data** | Health, biometric, financial, caste, religious beliefs | Enhanced security, explicit consent |
| **Children's Data** | Data of individuals under 18 | Verifiable parental consent (Section 9) |
| **Anonymized Data** | Irreversibly de-identified | Outside DPDP scope |

### Step 4: Map Processing Activities to Provisions

For each processing activity, assess applicability:

| Processing Activity | Key Provisions | ORBIT TRUST Mapping |
|---------------------|----------------|---------------------|
| User registration/account creation | Section 7, 8, Rule 3, 4 | Consent, notice, consent management |
| Payment processing | Section 7, 8, Rule 3, 4 | Consent, contract performance |
| Marketing communications | Section 7, 8, Rule 3, 4, 5 | Consent, withdrawal |
| Analytics/tracking | Section 7, 8, Rule 3, 4, 5 | Consent, withdrawal |
| Employee data processing | Section 7, Section 8 (exemptions may apply) | Consent/legal obligation |
| Payment processing for customers | Section 7, 13, Rule 11 | DPA, processor contracts |
| Cross-border data transfers | Section 14, Rule 12 | Adequacy/SCCs/BCRs |
| Security monitoring | Section 12, Rule 7 | Breach notification |
| Data retention | Section 12, Rule 8 | Retention policies, legal hold |
| Government requests | Section 16, Rule 10 | Legal verification, evidence export |

### Step 5: Identify Exemptions

| Exemption | Provision | Applies If |
|-----------|-----------|------------|
| **Household/Personal** | Section 3(b) | Processing by individual for personal/domestic purposes |
| **Journalistic/Artistic** | Section 3(c) | Processing for journalistic, artistic, literary purposes |
| **Research/Statistical** | Rule 22 | Processing for research/statistical purposes with safeguards |
| **Legal Obligation** | Section 7(1)(b) | Processing required by law |
| **Court/Judicial** | Section 3(d) | Processing for court/tribunal orders |
| **Emergency/Medical** | Section 7(1)(c) | Vital interests, medical emergencies |
| **Employment** | Section 7(1)(e) | Employment-related processing (limited) |

**Note:** Exemptions must be documented with legal basis in ApplicabilityAssessment.

### Step 6: Determine Applicability Result

For each requirement, record one of:

| Result | When to Use | Required Documentation |
|--------|-------------|------------------------|
| `APPLICABLE` | Requirement clearly applies | None required |
| `NOT_APPLICABLE` | Requirement does not apply | **Mandatory: documented reason** |
| `LEGAL_REVIEW_REQUIRED` | Uncertain applicability | Legal counsel opinion required |
| `PENDING_ASSESSMENT` | Not yet assessed | Assessment due date |
| `IMPLEMENTED` | Fully implemented with evidence | Evidence references |
| `EVIDENCE_REQUIRED` | Applicable but evidence missing | Evidence collection plan |
| `OVERDUE` | Past due date for implementation | Escalation required |

### Step 7: Document Assessment

Create `ApplicabilityAssessment` records for each requirement:

```json
{
  "legalRequirementId": "DPDP-S8-1",
  "organizationId": "org-123",
  "productId": "prod-456",
  "assessmentResult": "APPLICABLE",
  "reason": "Organization operates user registration with consent-based processing",
  "legalBasis": "Section 8(1) - consent as lawful ground",
  "factorsConsidered": "User registration collects personal data via consent form",
  "exemptionsClaimed": "None",
  "assessedAt": "2026-01-15T10:00:00Z",
  "assessedBy": "user-789",
  "legalReviewCompleted": true,
  "legalReviewedAt": "2026-01-15T14:00:00Z",
  "legalReviewedBy": "legal-counsel-001",
  "nextReviewDue": "2027-01-15T10:00:00Z"
}
```

## Organization-Specific Assessment Checklist

### For Startups/Small Businesses
- [ ] Identify all personal data collected
- [ ] Determine lawful basis for each processing activity
- [ ] Implement consent management (if consent is basis)
- [ ] Create privacy notice (Rule 4 - by 13 Nov 2026)
- [ ] Implement consent withdrawal (Rule 5 - by 13 May 2027)
- [ ] Basic security measures (Section 12)

### For Enterprises
- [ ] Complete data mapping/inventory
- [ ] DPIA for high-risk processing (Rule 10)
- [ ] Data Protection Officer appointment (Rule 11)
- [ ] Data Processor contracts (Section 13, Rule 11)
- [ ] Cross-border transfer mechanisms (Section 14, Rule 12)
- [ ] Breach notification procedures (Rule 7)
- [ ] Data Principal rights workflow (Rule 6)
- [ ] Retention policies with legal hold (Rule 8)
- [ ] Government request procedures (Rule 10)
- [ ] DPIA for high-risk processing (Rule 10)

### For B2B SaaS Providers (Data Processors)
- [ ] DPA with each customer (Data Fiduciary)
- [ ] Subprocessor management (Rule 11)
- [ ] Security obligations per DPA
- [ ] Data return/deletion at contract end
- [ ] Incident notification to customers
- [ ] Audit/certification evidence (ISO 27001, SOC 2)

## Using ORBIT TRUST for Assessment

### 1. Create Organization & Products
```bash
POST /api/organizations
POST /api/products
```

### 2. Register Processing Activities
```bash
POST /api/processing-activities
{
  "name": "User Registration",
  "legalRole": "data_fiduciary",
  "legalBasis": "consent",
  "dataCategories": "name,email,phone",
  "purpose": "Account creation and authentication",
  "productId": "prod-123"
}
```

### 3. Run Applicability Assessment
```bash
POST /api/applicability-assessments/batch
{
  "organizationId": "org-123",
  "legalFrameworkId": "dpdp-framework-id",
  "assessments": [
    {"legalRequirementId": "req-1", "assessmentResult": "APPLICABLE", "reason": "..."},
    {"legalRequirementId": "req-2", "assessmentResult": "NOT_APPLICABLE", "reason": "No children's data processed"}
  ]
}
```

### 4. Generate Compliance Report
```bash
GET /api/compliance-evidence/dashboard?organizationId=org-123&legalFrameworkId=dpdp-framework-id
```

## Common Assessment Pitfalls

| Pitfall | Solution |
|---------|----------|
| Assuming exemption without documentation | Document all exemptions with legal basis |
| Applying foreign law exemptions | DPDP exemptions are India-specific |
| Ignoring Data Processor role | Separate assessment for processor role |
| Overlooking cross-border transfers | Map all data flows including subprocessors |
| Missing children's data assessment | Age verification for all user-facing products |
| Assuming consent is only basis | Evaluate all Section 7 grounds |

## Next Steps

1. **Complete organizational assessment** using the checklist above
2. **Create ApplicabilityAssessment records** in ORBIT TRUST
3. **Enable India DPDP compliance pack** for your organization
4. **Map requirements to software capabilities** using ComplianceMapping
5. **Schedule periodic reviews** (quarterly or per amendment)
6. **Engage legal counsel** for `LEGAL_REVIEW_REQUIRED` items

## Resources

- [DPDP Act 2023 PDF](https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf)
- [DPDP Rules 2025 PDF](https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf)
- [Commencement Notification](https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf)
- [MeitY DPDP Page](https://www.meity.gov.in/documents/act-and-policies)
- [ORBIT TRUST Compliance Pack Architecture](../COMPLIANCE_PACK_ARCHITECTURE.md)
- [DPDP Effective Date Matrix](../DPDP_EFFECTIVE_DATE_MATRIX.md)