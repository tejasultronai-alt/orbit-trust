# CI/CD Workflow Architecture

## Overview

This document describes the architecture of ORBIT TRUST's CI/CD pipeline, including workflow relationships, data flow, and design decisions.

---

## High-Level Architecture

```mermaid
graph TB
    subgraph "Trigger Events"
        PUSH[Push to main]
        PR[Pull Request]
        TAG[Tag Push v*]
        SCHEDULE[Weekly Schedule]
        MANUAL[Manual Dispatch]
    end

    subgraph "Core CI"
        DOTNET[.NET CI]
        DOCKER[Docker CI]
        SECURITY[Security CI]
        SBOM[SBOM Generation]
    end

    subgraph "Release Pipeline"
        PROV[Provenance]
        RELEASE[Release Verification]
    end

    subgraph "Quality Gates"
        PR_CHECKS[PR Quality Gates]
        BRANCH_PROTECT[Branch Protection]
    end

    PUSH --> DOTNET
    PUSH --> DOCKER
    PUSH --> SECURITY
    PUSH --> SBOM
    PR --> DOTNET
    PR --> SECURITY
    TAG --> PROV
    SCHEDULE --> SECURITY
    SCHEDULE --> SBOM
    MANUAL --> RELEASE
    PROV --> RELEASE
    DOTNET --> PR_CHECKS
    SECURITY --> PR_CHECKS
    DOCKER --> PR_CHECKS
    PR_CHECKS --> BRANCH_PROTECT
```

---

## Workflow Dependency Graph

### Level 0: Independent (Run in Parallel)

| Workflow | Trigger | Duration | Dependencies |
|----------|---------|----------|--------------|
| `dotnet-ci.yml` | push, PR | ~10 min | None |
| `security-ci.yml` | push, PR, schedule | ~15 min | None |
| `docker-ci.yml` (validate) | push, PR | ~5 min | None |

### Level 1: Depends on Build

| Workflow | Trigger | Duration | Dependencies |
|----------|---------|----------|--------------|
| `docker-ci.yml` (build) | push, PR, tags | ~10 min | `dotnet-ci` (build) |
| `sbom.yml` | push, tags, schedule | ~10 min | None |

### Level 2: Depends on Build + Tests

| Workflow | Trigger | Duration | Dependencies |
|----------|---------|----------|--------------|
| `integration-tests` | push, PR | ~15 min | `dotnet-ci` (build) |
| `docker-ci` (integration) | push, PR | ~15 min | `docker-ci` (build) |

### Level 3: Depends on All

| Workflow | Trigger | Dependencies |
|----------|---------|--------------|
| `security-ci` (summary) | push, PR | All security jobs |
| `docker-ci` (summary) | push, PR | All docker jobs |
| `sbom.yml` (summary) | push, tags | All SBOM jobs |
| `provenance.yml` | tags only | All build jobs |
| `release-verification` | manual | All verification jobs |

---

## Job Parallelism

### dotnet-ci.yml

```
build-and-test (10 min)
    └─ integration-tests (15 min) ← needs: build-and-test
    └─ codeql-analysis (30 min) ← parallel
    └─ docker-build (10 min) ← needs: build-and-test
    └─ build-summary ← needs: all above
```

### docker-ci.yml

```
validate-dockerfile (5 min)
    ├─ build-api-image (10 min)
    ├─ compose-validation (5 min) ← needs: validate
    ├─ compose-integration-test (15 min) ← needs: build, validate
    ├─ security-scan (20 min) ← needs: build
    └─ docker-summary ← needs: all above
```

### security-ci.yml

```
nuget-vulnerability-scan (15 min)
codeql-analysis (30 min) ──────┐
dependency-review (10 min)     │
secret-scanning (10 min)       │ → security-summary
deprecated-dependency-report   │
license-compliance (10 min)    │
                              └─
```

### sbom.yml

```
dotnet-sbom (15 min)
    └─ docker-sbom (15 min) ← needs: dotnet-sbom
    └─ npm-sbom (10 min) ← independent
    └─ sbom-summary ← needs: all
```

### provenance.yml

```
build-and-attest (45 min) ← tags only
    └─ verify-provenance (15 min) ← needs: build-and-attest
    └─ provenance-summary ← needs: both
```

---

## Data Flow

### Artifact Flow

```
Source Code
    │
    ├─► dotnet restore/build/test
    │       │
    │       ├─► Unit Test Results (artifact)
    │       ├─► Integration Test Results (artifact)
    │       ├─► Build Artifacts (DLLs, NuGet packages)
    │       └─► Test Coverage Reports
    │
    ├─► Docker Build
    │       ├─► Docker Image (GHCR)
    │       ├─► Docker SBOM (SPDX + CycloneDX)
    │       ├─► Provenance Attestation
    │       └─► Cosign Signatures
    │
    ├─► Security Scans
    │       ├─► CodeQL SARIF
    │       ├─► Trivy SARIF
    │       ├─► Vulnerability Report
    │       ├─► License Report
    │       └─► Deprecated Package Report
    │
    ├─► SBOM Generation
    │       ├─► .NET SBOM (SPDX + CycloneDX)
    │       ├─► Docker SBOM (SPDX + CycloneDX)
    │       └─► npm SBOM (when applicable)
    │
    └─► Provenance (Tags Only)
            ├─► SLSA Provenance (in-toto)
            ├─► Cosign Signatures
            └─► SBOM Signatures
```

### Artifact Flow to Release

```
Tag Push (v*)
    │
    ├─► Build & Attest
    │       ├─► Artifacts (DLLs, NuGet, Docker)
    │       ├─► Signatures (Cosign)
    │       ├─► SBOMs (SPDX + CycloneDX)
    │       └─► Provenance (in-toto)
    │
    ├─► Verify Provenance
    │       ├─► SLSA Verification
    │       ├─► Signature Verification
    │       └─► SBOM Verification
    │
    └─► Release Artifacts
            ├─► GitHub Release Assets
            ├─► Docker Hub / GHCR
            ├─► NuGet.org
            └─► npm (future)
```

---

## Required Checks for PR

### Required Status Checks

```yaml
# Branch protection required checks
required_status_checks:
  strict: true
  contexts:
    - "Build & Test"           # dotnet-ci: build-and-test
    - "Integration Tests"      # dotnet-ci: integration-tests
    - "CodeQL Analysis"        # dotnet-ci: codeql-analysis
    - "Docker Build"           # docker-ci: build-api-image
    - "Security Scan"          # security-ci: nuget-vulnerability-scan
    - "CodeQL Analysis"        # security-ci: codeql-analysis
    - "Dependency Review"      # security-ci: dependency-review
    - "Secret Scanning"        # security-ci: secret-scanning
    - "License Compliance"     # security-ci: license-compliance
```

### Merge Requirements

```yaml
branch_protection:
  required_approving_review_count: 1
  dismiss_stale_reviews: true
  require_code_owner_reviews: false
  required_status_checks:
    strict: true
    contexts: [see above]
  enforce_admins: true
  allow_force_pushes: false
  allow_deletions: false
```

---

## Artifact Flow Details

### Build Artifacts

| Artifact | Source | Consumer |
|----------|--------|----------|
| `Orbit.Trust.Api.dll` | `dotnet build` | Docker build, Release |
| `Orbit.Trust.Sdk.dll` | `dotnet pack` | NuGet, Release |
| `Orbit.Trust.Sdk.nupkg` | `dotnet pack` | NuGet.org |
| `orbittrust/api` image | Docker build | Docker Hub, GHCR, Deploy |
| `sbom.spdx.json` | Syft | Release, Consumers |
| `sbom.cdx.json` | Syft | Consumers, Tools |
| `provenance.intoto.jsonl` | SLSA Generator | Consumers, Verifiers |
| `*.sig` | Cosign | Verification |

### Artifact Retention

| Artifact Type | Retention | Storage |
|---------------|-----------|---------|
| Test Results | 7 days | GitHub Artifacts |
| Build Artifacts | 30 days | GitHub Artifacts |
| Docker Images | Permanent | GHCR / Docker Hub |
| SBOMs | 90 days | GitHub Artifacts + Release |
| Provenance | Permanent | GitHub Release |
| Signatures | Permanent | GitHub Release |
| Security Reports | 30 days | GitHub Artifacts |

---

## Resource Requirements

### GitHub Actions Runners

| Job | Runner | Resources |
|-----|--------|-----------|
| dotnet-ci | ubuntu-latest | 2 CPU, 7 GB RAM |
| integration-tests | ubuntu-latest | 2 CPU, 7 GB RAM + PostgreSQL |
| docker-ci | ubuntu-latest | 2 CPU, 7 GB RAM |
| codeql-analysis | ubuntu-latest | 2 CPU, 7 GB RAM |
| security-ci | ubuntu-latest | 2 CPU, 7 GB RAM |
| sbom | ubuntu-latest | 2 CPU, 7 GB RAM |
| provenance | ubuntu-latest | 2 CPU, 7 GB RAM |

### Estimated Runtime

| Workflow | Typical Duration | Max Timeout |
|----------|------------------|-------------|
| dotnet-ci | 10 min | 30 min |
| docker-ci | 15 min | 30 min |
| security-ci | 30 min | 45 min |
| sbom | 15 min | 20 min |
| provenance | 45 min | 60 min |
| release-verification | 30 min | 60 min |

---

## Concurrency Control

```yaml
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: true
```

| Workflow | Concurrency Group | Cancel In Progress |
|----------|-------------------|-------------------|
| dotnet-ci | dotnet-ci-${{ github.ref }} | true |
| docker-ci | docker-ci-${{ github.ref }} | true |
| security-ci | security-ci-${{ github.ref }} | false |
| sbom | sbom-${{ github.ref }} | true |
| provenance | provenance-${{ github.ref }} | false |
| release-verification | release-${{ github.event.inputs.version }} | false |

---

## Failure Handling

### Retry Policy

| Job Type | Retries | Backoff |
|----------|---------|---------|
| Network-dependent | 3 | Exponential |
| Flaky tests | 2 | Linear |
| Docker pull | 3 | Exponential |
| CodeQL | 1 | None |

### Failure Notifications

| Event | Channel |
|---------|---------|
| Build failure | GitHub Checks + Slack (future) |
| Security finding | GitHub Security Advisory |
| Test failure | PR Check + GitHub Issue |
| Release failure | GitHub Issue + Slack (future) |

---

## Monitoring & Observability

### Metrics to Track

| Metric | Target | Alert Threshold |
|--------|--------|-----------------|
| Build success rate | > 95% | < 90% |
| Test pass rate | 100% | < 100% |
| Build time | < 10 min | > 15 min |
| Test duration | < 5 min | > 10 min |
| Security scan time | < 15 min | > 20 min |
| Vulnerability count | 0 Critical/High | > 0 |

### Dashboards

- GitHub Actions Insights
- Dependabot Dashboard
- CodeQL Security Dashboard
- Dependabot Alerts

---

## Future Enhancements

| Enhancement | Priority | Effort |
|-------------|----------|--------|
| Self-hosted runners | Medium | High |
| Matrix testing (OS, .NET versions) | Low | Medium |
| Performance benchmarking | Low | Medium |
| Chaos engineering | Low | High |
| Canary deployments | Low | High |
| Automated rollback | Low | High |