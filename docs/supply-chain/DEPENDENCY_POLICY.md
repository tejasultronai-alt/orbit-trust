# Dependency Management Policy

## Purpose

This policy governs how ORBIT TRUST manages external dependencies across all ecosystems (.NET/NuGet, npm, Docker, GitHub Actions).

## Principles

1. **Security First** — Vulnerable dependencies are treated as critical bugs
2. **Minimal Surface** — Fewer dependencies = smaller attack surface
3. **Transparency** — All dependencies documented in SBOM
4. **Reproducibility** — Locked versions, deterministic builds
5. **License Compliance** — Only Apache-2.0 compatible licenses

---

## Version Pinning Strategy

### Direct Dependencies

| Ecosystem | Policy | Implementation |
|-----------|--------|----------------|
| NuGet | Exact version in `.csproj` | `<PackageReference Include="X" Version="1.2.3" />` |
| npm | Exact version in `package.json` | `"package": "1.2.3"` (no `^` or `~`) |
| Docker | Digest pinning for prod | `FROM base@sha256:...` |
| GitHub Actions | SHA pinning | `uses: actions/checkout@abc123...` |

### Transitive Dependencies

| Mechanism | Tool |
|-----------|------|
| NuGet | `packages.lock.json` (committed) |
| npm | `package-lock.json` (committed) |
| Docker | Multi-stage builds, base image digests |

---

## Update Cadence

| Update Type | Trigger | Cadence | Approval | Testing |
|-------------|---------|---------|----------|---------|
| **Security (CVSS ≥ 7)** | CVE published | Within 24h | Auto-merge if tests pass | Full suite |
| **Security (CVSS 4-6.9)** | CVE published | Weekly | Maintainer review | Full suite |
| **Security (CVSS < 4)** | CVE published | Monthly | Maintainer review | Full suite |
| **Patch/Minor** | New version | Monthly | Maintainer review | Full suite |
| **Major** | New major version | Quarterly | BDFL approval | Full + integration |

### Automation

```yaml
# .github/dependabot.yml
version: 2
updates:
  - package-ecosystem: "nuget"
    directory: "/"
    schedule:
      interval: "weekly"
      day: "monday"
    groups:
      security:
        patterns: ["*"]
        update-types: ["security"]
      openiddict:
        patterns: ["OpenIddict*"]
        update-types: ["minor", "patch"]
    commit-message:
      prefix: "deps(nuget)"
```

---

## Version Conflict Resolution

### Resolution Hierarchy

1. **Security fixes** — Always take precedence
2. **Direct dependency constraints** — Explicit version wins
3. **Transitive compatibility** — Allow NuGet/npm resolution
4. **Breaking changes** — Require major version bump + migration guide

### Conflict Resolution Process

```mermaid
graph TD
    A[Conflict Detected] --> B{Security Update?}
    B -->|Yes| C[Force Update]
    B -->|No| D{Direct Dep?}
    D -->|Yes| E[Pin Explicit Version]
    D -->|No| F[Allow Resolution]
    F --> G{Breaking Change?}
    G -->|Yes| H[Major Version Bump]
    G -->|No| I[Allow Resolution]
```

---

## Prohibited Dependencies

| Category | Reason | Examples |
|----------|--------|----------|
| GPL/copyleft | License incompatibility | GPL-2.0, GPL-3.0, AGPL |
| Unmaintained | No security updates | Abandoned > 2 years |
| Known vulnerable | Active CVE | CVE with no fix > 90 days |
| License unknown | Compliance risk | No SPDX identifier |
| Pre-release in prod | Stability | alpha, beta, rc in production |

---

## License Compliance

### Approved Licenses (SPDX)

| Category | Licenses |
|----------|----------|
| **Permissive** | MIT, BSD-2-Clause, BSD-3-Clause, Apache-2.0, ISC, CC0-1.0 |
| **Weak Copyleft** | LGPL-2.1, LGPL-3.0 (dynamic linking only) |
| **Public Domain** | CC0-1.0, Unlicense |

### Prohibited

| License | Reason |
|---------|--------|
| GPL-2.0/3.0 | Viral copyleft |
| AGPL-3.0 | Network copyleft |
| SSPL | Source availability requirement |
| Custom/Unknown | Cannot verify compliance |

### Verification Process

```bash
# Automated check in CI
dotnet-licenses --input src/Orbit.Trust.sln --format csv --output licenses.csv
# Check for disallowed licenses
grep -E "GPL|AGPL|SSPL|Copyleft" licenses.csv && exit 1 || exit 0
```

---

## Security Practices

### Supply Chain Attacks Prevention

| Vector | Mitigation |
|--------|------------|
| Typosquatting | Exact version pinning, no wildcards |
| Dependency confusion | Private NuGet/npm feed for internal packages |
| Compromised maintainer | Signed commits, 2FA on maintainer accounts |
| Build compromise | Reproducible builds, SLSA provenance |
| Malicious PR | Required reviews, status checks |

### Signing & Verification

| Artifact | Signing | Verification |
|----------|---------|--------------|
| NuGet packages | Cosign/keyless | `dotnet nuget verify` |
| Docker images | Cosign/keyless | `cosign verify` |
| Git commits | GPG/SSH | `git verify-commit` |
| Release artifacts | Cosign/keyless | `cosign verify-blob` |

---

## Audit Requirements

### Quarterly Audit

| Check | Tool | Frequency |
|-------|------|-----------|
| Vulnerability scan | `dotnet list package --vulnerable` | Weekly (CI) |
| License compliance | `dotnet-licenses` | Monthly |
| Deprecated packages | `dotnet list package --deprecated` | Monthly |
| License scan | `dotnet-licenses` | Monthly |
| SBOM freshness | SBOM timestamp | Per release |

### Annual Review

- [ ] Full dependency tree review
- [ ] License compatibility re-verification
- [ ] Deprecated package migration plan
- [ ] Security policy update
- [ ] Vendor risk assessment (critical vendors)

---

## Exception Process

### Requesting Exception

1. Open GitHub Issue with `dependency-exception` label
2. Provide:
   - Package name & version
   - Business justification
   - Risk assessment
   - Mitigation plan
   - Expiration date
2. Review by maintainers + legal (if license)
3. BDFL approval required
4. Document in `DEPENDENCY_EXCEPTIONS.md`

### Exception Template

```markdown
## Dependency Exception Request

**Package**: Newtonsoft.Json 13.0.1
**Reason**: Required by legacy integration X
**Risk**: Low (no known CVEs, MIT license)
**Mitigation**: Migrate to System.Text.Json in v2.0
**Expires**: 2027-06-01
**Approved By**: @maintainer
```

---

## Emergency Procedures

### Critical Vulnerability (CVSS ≥ 9.0)

1. **Immediate**: Create hotfix branch
2. **Within 2 hours**: Patch + test + merge
3. **Within 4 hours**: Release patch version
4. **Within 24 hours**: Publish advisory (GitHub Security Advisory)
5. **Within 48 hours**: Publish patched Docker image

### Compromised Dependency

1. **Immediate**: Remove from all lockfiles
2. **Within 1 hour**: Force-push corrected lockfiles
4. **Within 4 hours**: Rebuild & redeploy all affected artifacts
5. **Within 24 hours**: Rotate any exposed credentials

---

## Enforcement

| Violation | Consequence |
|-----------|-------------|
| Unpinned version in PR | PR blocked by CI |
| GPL dependency added | PR rejected |
| Unreviewed major update | PR blocked |
| Missing license info | PR blocked |
| Expired exception | Auto-revert |

---

## Review & Updates

| Review | Frequency | Owner |
|--------|-----------|-------|
| Policy review | Quarterly | BDFL |
| Exception review | Monthly | Maintainers |
| Tooling updates | Quarterly | Maintainers |
| Emergency drill | Semi-annual | Security team |

---

**Policy Version**: 1.0  
**Effective**: 2026-12-05  
**Next Review**: 2027-03-05  
**Owner**: ORBIT TRUST Security Team