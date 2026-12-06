# Contributor Recognition Policy

ORBIT TRUST values all contributions. This policy defines how we recognize contributors transparently and fairly.

## Principles

1. **Inclusive** - All contribution types recognized
2. **Transparent** - Clear criteria, public records
3. **Privacy-respecting** - No personal info required
4. **No promises** - Recognition ≠ rewards, employment, or special access
5. **Evolving** - Policy adapts as community grows

## Recognized Contribution Types

| Category | Examples | Recognition |
|----------|----------|-------------|
| **Code** | Bug fixes, features, refactoring, performance | ✅ Contributors list, CHANGELOG, release notes |
| **Security** | Vulnerability reports (private) | ✅ Security advisory credit, Hall of Fame |
| **Bug Reports** | Detailed, reproducible issue reports | ✅ Issue credit, triage acknowledgment |
| **Documentation** | Fixes, guides, API docs, translations | ✅ Contributors list, doc credits |
| **Testing** | Unit tests, integration tests, manual testing | ✅ Contributors list |
| **Compliance Packs** | New jurisdiction packs, legal review | ✅ Pack author credit, compliance docs |
| **Integration Examples** | Sample apps, SDK usage demos | ✅ Showcase in docs, contributors list |
| **Translations** | UI, docs, error messages | ✅ Translation credits |
| **Community** | Answering questions, mentoring, triage | ✅ Contributors list (Community) |
| **Infrastructure** | CI/CD, build, deployment, tooling | ✅ Contributors list |

## Recognition Mechanisms

### 1. GitHub Contributors Graph

Automatic for all merged PRs:
- https://github.com/tejasultronai-alt/orbit-trust/graphs/contributors

### 2. CHANGELOG.md

Each release includes:
```markdown
## [v1.1.0] - 2026-XX-XX

### Added
- New consent purpose API by @contributor

### Fixed
- Token refresh bug fixed by @contributor

### Security
- CVE-XXXX-XXXX reported by @reporter
```

### 3. Release Notes

GitHub Release page includes:
- Contributor usernames linked to PRs
- Categorized by type (Features, Fixes, Security, Docs)

### 4. Contributors File

`CONTRIBUTORS.md` (generated periodically):
```markdown
# Contributors

## Core Contributors
- @founder - Project founder, architecture, core platform

## Code Contributors
- @contributor1 - Consent management, audit logging
- @contributor2 - SDK improvements, testing

## Security Researchers
- @researcher1 - CVE-XXXX-XXXX (auth bypass)
- @researcher2 - CVE-YYYY-YYYY (info disclosure)

## Documentation
- @docwriter1 - API docs, getting started guide
- @translator1 - Spanish translation

## Compliance Packs
- @legal1 - India DPDP pack legal review
- @dev1 - Brazil LGPD pack implementation

## Community
- @helper1 - Issue triage, Q&A support
```

### 5. Security Hall of Fame

`SECURITY_HALL_OF_FAME.md`:
```markdown
# Security Hall of Fame

| Researcher | Vulnerability | Severity | Date | Advisory |
|------------|---------------|----------|------|----------|
| @researcher1 | Auth bypass in token validation | Critical | 2026-XX-XX | GHSA-xxxx |
| @researcher2 | Info disclosure in audit logs | Medium | 2026-XX-XX | GHSA-yyyy |
```

### 6. Documentation Credits

In each doc file footer:
```markdown
---
Contributors: @author1, @reviewer1
Last updated: 2026-XX-XX
---
```

## Attribution Rules

### For Code Contributions

- **Merged PR** → Automatic inclusion in release notes
- **Significant feature** → Called out in release highlights
- **Co-authored commits** → All co-authors credited

### For Security Reports

- **Private report** → Credit in security advisory (after fix)
- **Opt-out** → Can request anonymity
- **No public disclosure** → Before coordinated release

### For Bug Reports

- **Detailed + reproducible** → Thanked in issue, credited if leads to fix
- **Minimal/duplicate** → Acknowledged, not in CHANGELOG

### For Documentation

- **Substantial additions** → Added to doc credits
- **Minor fixes** → GitHub contributors graph only

### For Compliance Packs

- **Pack author** → Named in pack README and docs
- **Legal reviewer** → Credited in pack and compliance docs

## Privacy

### What We Collect

- **GitHub username** only (from PRs, issues, discussions)
- No real names, emails, locations, affiliations

### What We Display

| Artifact | Information Shown |
|----------|-------------------|
| CHANGELOG | `@username` linked to PR |
| Release Notes | `@username` linked to PR |
| Contributors List | `@username` (optional: display name if provided) |
| Security Advisory | `@username` or "Anonymous Researcher" |
| Hall of Fame | `@username` or "Anonymous" |

### Opt-Out

Contributors can request:
- Removal from CONTRIBUTORS.md
- Anonymity in security advisories
- No display name (username only)

Contact: governance@orbit-trust.example.com

## No Promises

### Recognition Does NOT Guarantee

- ❌ Employment or contracting opportunities
- ❌ Special access to private repos or channels
- ❌ Decision-making authority
- ❌ Maintainer status (separate invitation process)
- ❌ Financial compensation
- ❌ Swag, gifts, or travel
- ❌ Priority support
- ❌ Early access to releases

### Maintainer Status

Separate from contribution recognition:
- Invited by BDFL based on **sustained, high-quality contributions**
- Requires: Code quality, collaboration, project alignment
- Not automatic after N contributions

## Implementation

### Automated

- GitHub Contributors Graph (automatic)
- Release notes (generated from PRs)
- Security advisories (manual but standard)

### Manual (Periodic)

- CONTRIBUTORS.md generation (quarterly)
- SECURITY_HALL_OF_FAME.md updates (per advisory)
- Documentation credits (per doc update)

### Tooling

```bash
# Generate contributors list
./scripts/generate-contributors.sh

# Update CHANGELOG from PRs
./scripts/update-changelog.sh
```

## Dispute Resolution

If attribution is incorrect or missing:

1. Comment on relevant PR/issue
2. Email governance@orbit-trust.example.com
3. BDFL makes final determination

## Policy Evolution

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2026-12-05 | Initial policy |

Changes proposed via:
- GitHub Issue (Feature Request)
- Discussion in Governance category
- BDFL approval

---

## Summary

| You Contribute | You Get |
|----------------|---------|
| Code (merged PR) | CHANGELOG, Release Notes, Contributors Graph |
| Security Report | Advisory Credit, Hall of Fame (or anonymous) |
| Bug Report | Issue thanks, CHANGELOG if leads to fix |
| Documentation | Doc credits, Contributors Graph |
| Testing | Contributors List |
| Compliance Pack | Pack Author credit |
| Translation | Translation credits |
| Community Help | Contributors List (Community) |

**No personal info required. No promises of rewards. Recognition only.**

---

*Questions? governance@orbit-trust.example.com*
