# Release Verification Guide

## Overview

This guide describes the release verification process for ORBIT TRUST releases.

---

## Release Verification Workflow

The release verification workflow (`.github/workflows/release-verification.yml`) is a manually triggered workflow that validates a release candidate before publication.

### Trigger

Manual workflow dispatch with inputs:
- `version`: Release version to verify (e.g., `v1.0.0`)
- `skip-tests`: Skip test execution (not recommended)

### Verification Steps

```
┌─────────────────┐
│ Pre-flight      │
│ Checks          │
└────────┬────────┘
         │
         ▼
┌─────────────────┐     ┌─────────────────┐     ┌─────────────────┐
│ Build           │     │ Test            │     │ Security        │
│ Verification    │     │ Verification    │     │ Verification    │
└────────┬────────┘     └────────┬────────┘     └────────┬────────┘
         │                       │                       │
         ▼                       ▼                       ▼
┌─────────────────┐     ┌─────────────────┐     ┌─────────────────┐
│ Docker          │     │ SBOM            │     │ Docker          │
│ Verification    │     │ Verification    │     │ Verification    │
└────────┬────────┘     └────────┬────────┘     └────────┬────────┘
         │                       │                       │
         └───────────────────────┼───────────────────────┘
                                 ▼
                    ┌─────────────────────┐
                    │ Release Summary     │
                    └─────────────────────┘
```

---

## Verification Steps Detail

### 1. Pre-flight Checks

| Check | Description | Pass Criteria |
|-------|-------------|---------------|
| Tag exists | Verify tag exists in repo | Tag exists in refs/tags/ |
| Tag signed | Verify GPG signature | `git verify-tag` passes |
| No uncommitted changes | Clean working tree | `git diff --quiet` passes |

### 2. Build Verification

| Check | Command | Pass Criteria |
|-------|---------|---------------|
| Clean build | `dotnet build -c Release` | Exit code 0 |
| API DLL exists | `ls bin/Release/net10.0/Orbit.Trust.Api.dll` | File exists |
| SDK DLL exists | `ls bin/Release/net10.0/Orbit.Trust.Sdk.dll` | File exists |
| Hash verification | `sha256sum` | Matches expected |

### 3. Test Verification

| Test Type | Command | Pass Criteria |
|-----------|---------|---------------|
| Unit tests | `dotnet test tests/unit` | All pass |
| Integration tests | `dotnet test tests/integration` | All pass |
| SDK tests | `dotnet test tests/SdkTests` | All pass |

### 4. Security Verification

| Check | Command | Pass Criteria |
|-------|---------|---------------|
| Vulnerability scan | `dotnet list package --vulnerable` | 0 vulnerabilities |
| Deprecated packages | `dotnet list package --deprecated` | Only accepted risks |
| License compliance | `dotnet-licenses` | 0 incompatible licenses |

### 4. Docker Verification

| Check | Command | Pass Criteria |
|-------|---------|---------------|
| Image builds | `docker build` | Exit code 0 |
| Image runs | `docker run --rm image dotnet App.dll --version` | Version output |
| Trivy scan | `trivy image --severity CRITICAL,HIGH` | 0 CRITICAL/HIGH |

### 5. SBOM Verification

| Check | Command | Pass Criteria |
|-------|---------|---------------|
| SBOM generated | `syft dir . -o spdx-json` | File created |
| SPDX valid | `syft validate` | Valid |
| CycloneDX valid | `cyclonedx-cli validate` | Valid |
| Required fields | `jq` query | All required fields present |

### 6. Docker Verification (Extended)

| Check | Command | Pass Criteria |
|-------|---------|---------------|
| Image builds | `docker build` | Exit code 0 |
| Image runs | `docker run --rm image dotnet App.dll --version` | Version output |
| Trivy scan | `trivy image --severity CRITICAL,HIGH` | 0 CRITICAL/HIGH |

### 6. SBOM Verification (Extended)

| Check | Command | Pass Criteria |
|-------|---------|---------------|
| SBOM generated | `syft dir . -o spdx-json` | File created |
| SPDX valid | `syft validate` | Valid |
| Required fields | `jq` query | All present |

---

## Running Release Verification

### Via GitHub Actions (Recommended)

```bash
# Trigger via GitHub CLI
gh workflow run release-verification.yml \
  -f version=v1.0.0 \
  -f skip-tests=false

# Monitor progress
gh run watch
```

### Local Verification

```bash
#!/bin/bash
# scripts/verify-release.sh v1.0.0

set -euo pipefail

VERSION=${1:-v1.0.0}
echo "🔍 Verifying release $VERSION"

# 1. Checkout tag
git fetch --tags
git checkout $VERSION

# 2. Pre-flight checks
echo "📋 Pre-flight checks..."
git verify-tag $VERSION || { echo "❌ Tag not signed"; exit 1; }
git diff --quiet || { echo "❌ Uncommitted changes"; exit 1; }
echo "✅ Pre-flight checks passed"

# 2. Build verification
echo "🔨 Build verification..."
dotnet clean
dotnet restore
dotnet build -c Release --no-restore

# Verify artifacts
for artifact in \
  "src/backend/src/Orbit.Trust.Api/bin/Release/net10.0/Orbit.Trust.Api.dll" \
  "src/sdks/dotnet/Orbit.Trust.Sdk/bin/Release/net10.0/Orbit.Trust.Sdk.dll"
do
  if [ ! -f "$artifact" ]; then
    echo "❌ Missing: $artifact"
    exit 1
  fi
  sha256sum "$artifact"
done
echo "✅ Build artifacts verified"

# 3. Test verification (if not skipped)
if [ "${SKIP_TESTS:-false}" != "true" ]; then
  echo "🧪 Test verification..."
  dotnet test --configuration Release --no-build
fi

# 4. Security verification
echo "🔒 Security verification..."
dotnet list package --vulnerable --include-transitive --format json > vuln.json
if [ "$(jq '.projects[].vulnerabilities | length' vuln.json)" != "0" ]; then
  echo "❌ Vulnerable packages found"
  exit 1
fi
echo "✅ No vulnerabilities"

dotnet list package --deprecated --include-transitive --format json > deprecated.json
if grep -q "Polly.Extensions.Http" deprecated.json; then
  echo "⚠️ Polly.Extensions.Http deprecated (accepted risk)"
fi

# 5. Docker verification
echo "🐳 Docker verification..."
docker build -f src/backend/Dockerfile -t orbittrust/api:verify .
docker run --rm orbittrust/api:verify dotnet Orbit.Trust.Api.dll --version

# Trivy scan
trivy image --severity CRITICAL,HIGH --exit-code 1 --ignore-unfixed orbittrust/api:verify

# 6. SBOM verification
echo "📋 SBOM verification..."
syft dir . -o spdx-json=sbom.spdx.json
syft validate sbom.spdx.json
cyclonedx-cli validate --input-file sbom.spdx.json

echo "✅ All verifications passed for $VERSION"
```

---

## Verification Checklist

### Pre-Release Checklist

- [ ] Tag exists and is signed
- [ ] No uncommitted changes in tag
- [ ] Clean build succeeds
- [ ] All artifacts exist (API DLL, SDK DLL, NuGet package)
- [ ] All unit tests pass
- [ ] All integration tests pass
- [ ] No vulnerable dependencies
- [ ] No incompatible licenses
- [ ] Accepted deprecated dependencies documented
- [ ] Docker image builds and runs
- [ ] Docker image passes Trivy scan
- [ ] SBOM generated and valid
- [ ] SBOM has required fields
- [ ] Artifacts signed with Cosign
- [ ] SLSA provenance generated
- [ ] Provenance verified
- [ ] SBOM signatures verified

### Release Artifacts Checklist

| Artifact | Required | Verification |
|----------|----------|--------------|
| `Orbit.Trust.Api.dll` | ✅ | SHA256, Cosign |
| `Orbit.Trust.Sdk.dll` | ✅ | SHA256, Cosign |
| `Orbit.Trust.Sdk.nupkg` | ✅ | SHA256, Cosign |
| `orbittrust/api` Docker image | ✅ | SHA256, Cosign, Trivy |
| `sbom.spdx.json` | ✅ | SHA256, Cosign, Valid |
| `sbom.cdx.json` | ✅ | Valid |
| `provenance.intoto.jsonl` | ✅ | Cosign, SLSA |
| `provenance.intoto.jsonl.sig` | ✅ | Cosign |

---

## Release Signing

### Cosign Signing

```bash
# Sign .NET artifacts
cosign sign-blob --yes artifacts/api/Orbit.Trust.Api.dll \
  --output-signature artifacts/api/Orbit.Trust.Api.dll.sig

cosign sign-blob --yes artifacts/sdk/Orbit.Trust.Sdk.nupkg \
  --output-signature artifacts/sdk/Orbit.Trust.Sdk.nupkg.sig

# Sign SBOM
cosign sign-blob --yes sbom.spdx.json \
  --output-signature sbom.spdx.json.sig

# Sign provenance
cosign sign-blob --yes provenance.intoto.jsonl \
  --output-signature provenance.intoto.jsonl.sig

# Sign Docker image
cosign sign --yes orbittrust/api:v1.0.0
```

### Verify Signatures

```bash
# Verify DLL signature
cosign verify-blob Orbit.Trust.Api.dll \
  --signature Orbit.Trust.Api.dll.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify NuGet package
cosign verify-blob Orbit.Trust.Sdk.nupkg \
  --signature Orbit.Trust.Sdk.nupkg.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify SBOM
cosign verify-blob sbom.spdx.json \
  --signature sbom.spdx.json.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify Docker image
cosign verify orbittrust/api:v1.0.0 \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"
```

---

## SLSA Provenance Verification

```bash
# Verify SLSA provenance
slsa-verifier verify-artifact \
  --provenance-path provenance.intoto.jsonl \
  --source-uri github.com/tejasultronai-alt/orbit-trust \
  --source-tag v1.0.0 \
  artifact Orbit.Trust.Api.dll
```

---

## Release Checklist

### Final Release Checklist

- [ ] Tag created and signed (`git tag -s v1.0.0`)
- [ ] Pre-flight checks pass
- [ ] Build verification passes
- [ ] All tests pass (unit + integration)
- [ ] Security verification passes
- [ ] Docker verification passes
- [ ] SBOM verification passes
- [ ] Docker verification passes
- [ ] All artifacts signed with Cosign
- [ ] SLSA provenance generated and verified
- [ ] SBOM generated and signed
- [ ] All signatures verified
- [ ] Provenance verified
- [ ] Release notes written
- [ ] GitHub Release created
- [ ] Docker image pushed to registry
- [ ] NuGet package published
- [ ] Release notes published
- [ ] Announcement sent

---

## Rollback Procedure

If verification fails after tag push:

```bash
# 1. Delete remote tag
git push origin --delete v1.0.0

# 2. Delete local tag
git tag -d v1.0.0

# 3. Fix issues

# 4. Re-tag
git tag -s v1.0.0 -m "Release v1.0.0"
git push origin v1.0.0

# 5. Re-run verification
gh workflow run release-verification.yml -f version=v1.0.0
```

---

## Emergency Rollback

If a released version has critical issues:

```bash
# 1. Create hotfix branch
git checkout -b hotfix/v1.0.1 v1.0.0

# 2. Apply fix
# ... make changes ...

# 3. Test
# ... run verification ...

# 4. Tag hotfix
git tag -s v1.0.1 -m "Hotfix v1.0.1"

# 4. Push hotfix
git push origin v1.0.1

# 5. Update release notes
# Edit GitHub release v1.0.1
```

---

## Verification Scripts Location

| Script | Location |
|--------|----------|
| `verify-release.sh` | `scripts/verify-release.sh` |
| `release-verification.yml` | `.github/workflows/release-verification.yml` |
| Local verification | `scripts/verify-release-local.sh` |

---

## Troubleshooting

| Issue | Cause | Solution |
|-------|-------|----------|
| Tag not signed | GPG key not configured | `git config --global user.signingkey <key-id>` |
| Build fails | Dependencies not restored | `dotnet restore` |
| Tests fail | Database not ready | Wait for PostgreSQL healthcheck |
| Docker fails | BuildKit not enabled | `export DOCKER_BUILDKIT=1` |
| Trivy fails | Vulnerabilities found | Fix or document accepted risk |
| SBOM invalid | Missing packages | Run `dotnet restore` first |
| Signature fails | Cosign not installed | `cosign install` |

---

## Contact

For release verification issues:
- GitHub Issues: https://github.com/tejasultronai-alt/orbit-trust/issues
- Security: security@orbit-trust.example.com
- Maintainers: @orbit-trust/maintainers
