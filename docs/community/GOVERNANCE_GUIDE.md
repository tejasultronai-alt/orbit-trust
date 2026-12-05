# ORBIT TRUST Governance Guide

Practical guide to how ORBIT TRUST is governed, how decisions are made, and how the community can participate.

## Current Governance Model: Founder-Maintained

### Why This Model?

- **Early stage** - Project not yet public, limited external contributors
- **Clear accountability** - Single point of responsibility for direction
- **Compliance-critical** - Privacy platform requires legal/architectural coherence
- **Evolves with community** - Transitions to distributed governance as contributors join

---

## Roles & Responsibilities

### BDFL (Benevolent Dictator For Life) - Project Founder

| Responsibility | Authority |
|----------------|-----------|
| Project vision & strategy | Final |
| Architecture decisions | Final (with RFC input) |
| Release management | Final |
| Maintainer appointments | Final |
| Security policy | Final (with security team) |
| Governance changes | Final (with community input) |
| Trademark/branding | Final |

**Current**: ORBIT (Individual Proprietor)  
**Contact**: governance@orbit-trust.example.com

### Maintainers

| Responsibility | Authority |
|----------------|-----------|
| Day-to-day project management | Delegated |
| PR reviews & merges | Delegated (within guidelines) |
| Issue triage | Delegated |
| Release preparation | Delegated |
| Community support | Delegated |

**Selection**: Invited by BDFL based on:
- Sustained high-quality contributions (6+ months)
- Demonstrated collaboration skills
- Alignment with project values
- Technical competence in relevant areas

**Current**: Listed in MAINTAINERS.md (when created)

### Security Team

| Responsibility | Authority |
|----------------|-----------|
| Vulnerability intake & assessment | Delegated |
| Security advisory publication | Delegated |
| Dependency monitoring | Delegated |
| Security release coordination | Delegated |

**Contact**: security@orbit-trust.example.com

### Contributors

| Role | Description |
|------|-------------|
| Code Contributor | Merged PRs |
| Security Reporter | Private vulnerability reports |
| Bug Reporter | Detailed, reproducible issues |
| Documentation Contributor | Docs, guides, translations |
| Compliance Pack Author | New jurisdiction packs |
| Community Helper | Issue triage, Q&A, mentoring |

---

## Decision Making

### Decision Categories

| Category | Authority | Process |
|----------|-----------|---------|
| **Architecture** | BDFL | RFC → Discussion → Decision |
| **New Features** | Maintainers (consensus) | Issue → Design → PR → Review |
| **Bug Fixes** | Maintainers | Issue → PR → Review |
| **Compliance Packs** | BDFL + Legal Review | Proposal → Legal Review → Implementation |
| **Security Fixes** | Security Team | Private → Fix → Advisory → Release |
| **Dependencies** | Maintainers | Dependabot → Review → Merge |
| **Documentation** | Maintainers | PR → Review |
| **Governance Changes** | BDFL | Proposal → Discussion → Decision |
| **Releases** | BDFL | Release checklist → Tag → Publish |

### Consensus-Seeking Process

For non-security, non-architecture decisions:

1. **Proposal** - Open issue/PR with clear proposal
2. **Discussion** - 7 days minimum for community input
3. **Consensus Check** - Maintainers indicate 👍/👎/🤷
4. **Decision** - If consensus, proceed. If blocked, BDFL decides.

### RFC (Request for Comments) Process

For architectural changes:

1. **Draft** - Create RFC document in `/docs/rfc/`
2. **Announce** - GitHub Discussion + Discord/Slack (if exists)
3. **Comment Period** - 14 days minimum
4. **Revision** - Address feedback
5. **Decision** - BDFL approves/rejects/modifies
6. **Implementation** - Tracked via linked issues/PRs

### Emergency Decisions

For critical security issues or production incidents:
- Security team or BDFL acts immediately
- Documented retroactively
- Community informed within 48 hours

---

## Contribution Acceptance

### Pull Request Requirements

| Requirement | Enforced By |
|-------------|-------------|
| CI passes (build, tests, security) | GitHub Actions |
| At least 1 maintainer approval | Branch protection |
| No unresolved security findings | CodeQL, Trivy, Dependabot |
| CHANGELOG entry | PR template |
| Documentation updated | PR review |
| License header (if new file) | PR review |

### Review Criteria

| Criterion | Weight |
|-----------|--------|
| Correctness & completeness | High |
| Code quality & style | High |
| Test coverage | High |
| Security implications | Critical |
| Performance impact | Medium |
| Breaking changes documented | High |
| Compliance impact assessed | Critical (if applicable) |
| Documentation accuracy | Medium |

### Merge Authority

| PR Type | Required Approvals |
|---------|-------------------|
| Bug fix | 1 maintainer |
| Feature | 1 maintainer + design consensus |
| Security fix | Security team + 1 maintainer |
| Compliance pack | BDFL + legal review |
| Architecture | BDFL |
| Documentation | 1 maintainer |
| Dependency update | 1 maintainer (if tests pass) |
| Refactoring | 1 maintainer |

---

## Pull Request Review Process

### Standard Flow

```
Contributor opens PR
       │
       ▼
CI Runs (build, test, security, SBOM)
       │
       ▼
Maintainer assigned (auto or manual)
       │
       ▼
Review: Code quality, tests, security, docs
       │
       ├── Request changes → Contributor updates → Re-review
       │
       └── Approve → Merge (squash or rebase)
```

### Review Timeline

| PR Size | Target First Review | Target Merge |
|---------|---------------------|--------------|
| Small (<100 lines) | 2 business days | 5 business days |
| Medium (100-500 lines) | 5 business days | 10 business days |
| Large (>500 lines) | 10 business days | 20 business days |
| Security fix | 24 hours | 48 hours |
| Compliance pack | 2 weeks | 4 weeks |

### Stale PRs

- **14 days** no activity → Stale label
- **30 days** no activity → Closed with comment
- Contributor can reopen with updates

---

## Security Issue Handling

### Private Reporting

1. **Report** → security@orbit-trust.example.com or GitHub Security Advisories
2. **Acknowledge** → Within 48 hours
3. **Assess** → Severity, impact, affected versions
4. **Fix** → Develop patch in private fork
5. **Test** → Verify fix, check regressions
6. **Coordinate** → Disclosure timeline (typically 7-30 days)
7. **Release** → Security patch release
8. **Advisory** → Publish with credit
9. **Disclose** → Public after release

### Public Disclosure Timeline

| Severity | Target Fix | Target Disclosure |
|----------|------------|-------------------|
| Critical | 7 days | After fix release |
| High | 14 days | After fix release |
| Medium | 30 days | After fix release |
| Low | Next release | After fix release |

### Credit

- Reporter credited in advisory (unless anonymous requested)
- Added to Security Hall of Fame
- No bounty program currently (may be added later)

---

## Release Management

### Release Types

| Type | Version | Trigger | Process |
|------|---------|---------|---------|
| **Major** | X.0.0 | Breaking changes, architecture shifts | RFC → Plan → Implement → RC → Release |
| **Minor** | X.Y.0 | New features, compliance packs | Plan → Implement → RC → Release |
| **Patch** | X.Y.Z | Bug fixes, security fixes | Fix → Test → Release |
| **Security** | X.Y.Z | Vulnerability fix | Private fix → Immediate release |

### Release Checklist

- [ ] All CI passes on release branch
- [ ] CHANGELOG.md updated
- [ ] Version bumped in all projects
- [ ] Release notes drafted
- [ ] Docker images built & signed
- [ ] NuGet packages built & signed
- [ ] SBOMs generated & signed
- [ ] Provenance attestations created
- [ ] Security scan passes
- [ ] Tag signed (git tag -s)
- [ ] GitHub Release published
- [ ] Announcements sent

### Versioning

- **Semantic Versioning** (SemVer 2.0)
- **Pre-releases**: `-rc.1`, `-beta.1`, `-alpha.1`
- **Metadata**: `+build.123` (CI build number)

---

## Community Discussion

### GitHub Discussions Categories

| Category | Purpose | Who Participates |
|----------|---------|------------------|
| **Announcements** | Official updates | BDFL, Maintainers |
| **General** | Community chat | Everyone |
| **Q&A** | Technical questions | Everyone, Maintainers answer |
| **Ideas** | Feature proposals, RFCs | Everyone |
| **Showcase** | Integrations, use cases | Contributors |
| **Governance** | Process, policy discussions | Everyone |

### Discussion Guidelines

- **Search first** - Avoid duplicate discussions
- **Stay on topic** - Use appropriate category
- **Be constructive** - Propose solutions, not just problems
- **Respect decisions** - Once decided, support implementation
- **No security details** - Use private channels

### Decision Records

Major decisions documented in:
- GitHub Discussions (linked from issues/PRs)
- RFC documents in `/docs/rfc/`
- CHANGELOG.md for release decisions
- GOVERNANCE.md for policy decisions

---

## Conflict Resolution

### Technical Disagreements

1. **Discuss in PR/Issue** - Keep technical, reference data
2. **Escalate to Maintainers** - If unresolved in 5 days
3. **BDFL Decision** - Final authority

### Behavioral Issues

1. **Reference Code of Conduct** - CODE_OF_CONDUCT.md
2. **Report to Governance** - governance@orbit-trust.example.com
3. **Process** - Warning → Restriction → Ban

### Governance Disputes

1. **Open Discussion** - Governance category
2. **Community Input** - 14 days
3. **BDFL Decision** - Final

---

## Evolution Path

### Phase 1: Founder-Maintained (Current)
- BDFL makes all final decisions
- Maintainers handle day-to-day
- Security team handles vulnerabilities

### Phase 2: Maintainer Collective (When 3+ active maintainers)
- Maintainer group consensus for most decisions
- BDFL retains architecture/security veto
- Formal maintainer onboarding process

### Phase 3: Community Governance (When 10+ regular contributors)
- Elected community council (3-5 members)
- BDFL becomes advisor/emeritus
- Formal voting for major decisions
- Term limits for council members

### Phase 4: Foundation (If project scales significantly)
- Independent non-profit foundation
- Board with diverse stakeholders
- Professional management
- Trademark/IP held by foundation

---

## Transparency Commitments

| Artifact | Frequency | Location |
|----------|-----------|----------|
| BDFL decisions | As needed | GitHub Discussions |
| Maintainer meeting notes | Monthly (if meetings) | /docs/governance/meetings/ |
| Security advisory timeline | Per incident | GitHub Security Advisories |
| Release decisions | Per release | CHANGELOG.md, Release notes |
| Governance changes | As needed | GOVERNANCE.md, Discussions |
| Financials (if any) | Annually | /docs/governance/financials/ |

---

## Contact

| Matter | Contact |
|--------|---------|
| General governance | governance@orbit-trust.example.com |
| Security | security@orbit-trust.example.com |
| Maintainer applications | governance@orbit-trust.example.com |
| Legal/compliance | legal@orbit-trust.example.com |
| Trademark/branding | governance@orbit-trust.example.com |

---

*This guide describes current practice. As the community grows, governance will evolve transparently with community input.*

*Last updated: 2026-12-05*