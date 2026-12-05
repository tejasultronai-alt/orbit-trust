# Governance

## Project Governance

ORBIT TRUST is an open source project governed by a **Benevolent Dictator For Life (BDFL)** model with community input.

## Leadership

### BDFL (Project Founder)
- **Role**: Final decision authority on project direction, architecture, releases
- **Current**: ORBIT (Individual Proprietor)
- **Contact**: governance@orbit-trust.example.com

### Maintainers
- **Role**: Day-to-day project management, PR reviews, releases
- **Selection**: Invited by BDFL based on sustained contributions
- **Current**: Listed in [MAINTAINERS.md](MAINTAINERS.md) (when created)

### Security Team
- **Role**: Vulnerability management, security advisories
- **Contact**: security@orbit-trust.example.com

## Decision Making

### Consensus-Seeking
- Most decisions made through consensus on GitHub Discussions/PRs
- BDFL has final authority when consensus cannot be reached

### Decision Categories

| Category | Decision Authority | Process |
|----------|-------------------|---------|
| **Architecture** | BDFL | RFC process, community input |
| **Features** | Maintainers | PR review, community feedback |
| **Bug Fixes** | Maintainers | Standard PR review |
| **Security** | Security Team | Private disclosure, coordinated fix |
| **Legal/Compliance** | BDFL + Legal Counsel | Mandatory legal review |
| **Releases** | BDFL | Versioning policy, release notes |
| **Governance Changes** | BDFL | Community consultation |

### RFC Process

For significant changes:
1. Open GitHub Discussion with `rfc` label
2. 2-week comment period
5. Maintainers summarize feedback
6. BDFL makes final decision
6. Document decision in `docs/decisions/`

## Project Structure

### Repository Organization
```
orbit-trust/
├── .github/                 # GitHub workflows, templates
├── src/                     # Source code
│   ├── backend/             # .NET backend
│   └── sdks/                # SDKs
├── docs/                    # Documentation
├── contracts/               # OpenAPI contracts
├── tests/                   # Tests
├── deployment/              # Deployment configs
├── scripts/                 # Utility scripts
├── .github/                 # GitHub configs
└── docs/                    # Documentation
```

### Branch Strategy
- `main` - Production-ready, protected
- `develop` - Integration branch (if used)
- `feature/*` - Feature branches
- `fix/*` - Bug fix branches
- `release/*` - Release preparation
- `hotfix/*` - Emergency fixes

### Branch Protection
- `main`: Required reviews (2), status checks, linear history
- `develop`: Required reviews (1), status checks

## Release Management

### Versioning
- **Semantic Versioning** (MAJOR.MINOR.PATCH)
- MAJOR: Breaking changes, new major packs
- MINOR: New features, new packs
- PATCH: Bug fixes, security, docs

### Release Process
1. Update version in `Directory.Build.props`
3. Update CHANGELOG.md
3. Create release branch: `release/vX.Y.Z`
4. Run full test suite
4. Create git tag: `git tag -a vX.Y.Z -m "Release vX.Y.Z"`
5. Push tag: `git push origin vX.Y.Z`
6. GitHub Actions builds, tests, publishes
6. Create GitHub Release with changelog
6. Announce in Discussions

### Release Cadence
- **Major**: ~Annual
- **Minor**: ~Quarterly
- **Patch**: ~Monthly (or as needed for security)

## Contribution Policy

### License
- All contributions licensed under Apache 2.0
- Contributors retain copyright
- DCO (Developer Certificate of Origin) implied by PR submission

### Contributor License Agreement
By submitting a PR, you agree that your contribution is licensed under Apache 2.0 and that you have the right to contribute it.

### Code of Conduct
All contributors must follow [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).

## Security Governance

### Vulnerability Management
- Private disclosure to security@orbit-trust.example.com
- Security team triages within 48 hours
- Coordinated disclosure per [SECURITY.md](SECURITY.md)
- Security advisories published via GitHub Security Advisories

### Dependency Management
- Dependabot enabled for all ecosystems
- Monthly dependency review
- Automated vulnerability scanning in CI
- License compatibility verification

### Security Reviews
- Mandatory for auth/authz changes
- Mandatory for cryptography changes
- Mandatory for new compliance packs
- External audit annually (when resources permit)

## Compliance Governance

### Legal Review Requirements
- All compliance packs require legal review by qualified counsel
- Review documented in pack metadata
- Reviewer credentials documented
- Review date tracked

### Compliance Claims
- **No legal compliance guarantees** - Software aid only
- **No government certification** claimed
- **No legal advice** provided
- Clear disclaimers in all packs and documentation

### Jurisdiction Accuracy
- Primary sources only (official gazettes, legislative databases)
- No secondary sources (blogs, news, commentaries)
- Verified URLs for all sources
- Official translations preferred

## Financial Governance

### Current Model
- **No funding** - Volunteer maintained
- **No sponsorship** accepted currently
- **No paid features** - All features open source
- **No dual licensing** - Pure Apache 2.0

### Future Considerations
- Open Collective / GitHub Sponsors (if community grows)
- Transparent financial reporting
- No paid features or enterprise editions planned

## Community Governance

### Communication Channels
- **GitHub Discussions** - General discussion, Q&A, RFCs
- **GitHub Issues** - Bugs, features, tasks
- **GitHub PRs** - Code changes, reviews
- **Email** - Security, governance, legal

### Community Roles
- **Users** - Use the software, report issues
- **Contributors** - Submit PRs, improve docs
- **Reviewers** - Regular PR reviewers
- **Maintainers** - Merge authority, project management
- **Security Team** - Vulnerability management
- **BDFL** - Final authority

### Conflict Resolution
1. Direct discussion between parties
2. Maintainer mediation
3. BDFL final decision

## Legal

### Trademarks
- "ORBIT" and "ORBIT TRUST" are trademarks of the individual proprietor
- Use requires written permission
- See [TRADEMARKS.md](TRADEMARKS.md)

### License
- Apache License 2.0 for code
- CC-BY-4.0 for documentation
- See [LICENSE](LICENSE) and [NOTICE](NOTICE)

### Liability
- No warranty, AS IS basis
- No liability for compliance outcomes
- See [LICENSE](LICENSE) for full terms

## Amendments

This governance document may be amended by:
1. BDFL decision (with community consultation for significant changes)
2. Documented in CHANGELOG.md
3. Announced in GitHub Discussions

---

**Last Updated**: December 2026
**Version**: 1.0
**Next Review**: Q2 2027