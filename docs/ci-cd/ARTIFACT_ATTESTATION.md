# Artifact Attestation Guide

## Overview

ORBIT TRUST implements **artifact attestation** using **Sigstore Cosign** for keyless signing and **SLSA v1.0 provenance** for build transparency.

---

## What is Artifact Attestation?

Artifact attestation provides cryptographic proof that:
1. **What** was built (artifact identity + hash)
2. **How** it was built (build process, dependencies, environment)
3. **Who** built it (GitHub Actions workflow, commit, tag)
4. **When** it was built (timestamp)

---

## Attestation Types

| Attestation Type | Format | Purpose |
|-----------------|--------|---------|
| **Artifact Signature** | Cosign (.sig) | Authenticity + Integrity |
| **SBOM Signature** | Cosign (.sig) | SBOM Authenticity |
| **Provenance** | in-toto (SLSA v1) | Build Process Transparency |
| **Docker Attestation** | Cosign + SBOM | Container Integrity |

---

## Artifact Signing

### Cosign Keyless Signing

ORBIT TRUST uses **Sigstore Cosign keyless signing** — no private keys to manage.

```bash
# Sign .NET DLL
cosign sign-blob --yes artifacts/api/Orbit.Trust.Api.dll \
  --output-signature artifacts/api/Orbit.Trust.Api.dll.sig

# Sign NuGet package
cosign sign-blob --yes artifacts/sdk/Orbit.Trust.Sdk.nupkg \
  --output-signature artifacts/sdk/Orbit.Trust.Sdk.nupkg.sig

# Sign SBOM
cosign sign-blob --yes sbom.spdx.json \
  --output-signature sbom.spdx.json.sig

# Sign Provenance
cosign sign-blob --yes provenance.intoto.jsonl \
  --output-signature provenance.intoto.jsonl.sig

# Sign Docker Image
cosign sign --yes orbittrust/api:v1.0.0
```

### Signature Verification

```bash
# Verify .NET DLL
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

# Verify Provenance
cosign verify-blob provenance.intoto.jsonl \
  --signature provenance.intoto.jsonl.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"
```

---

## SLSA Provenance (Build Level 3)

### SLSA Levels Achieved

| Level | Requirement | ORBIT TRUST Status |
|-------|-------------|-------------------|
| **L1** | Build scripted | ✅ GitHub Actions |
| **L2** | Tamper-resistant | ✅ GitHub Actions + OIDC |
| **L3** | Hardened builds | ✅ Provenance + SBOM + Signatures |
| **L4** | Hermetic builds | 📋 Planned |

### Provenance Document (in-toto / SLSA v1)

```json
{
  "_type": "https://in-toto.io/Statement/v0.1",
  "predicateType": "https://slsa.dev/provenance/v1",
  "subject": [
    {"name": "orbittrust/api", "digest": {"sha256": "abc123..."}},
    {"name": "Orbit.Trust.Api.dll", "digest": {"sha256": "def456..."}},
    {"name": "Orbit.Trust.Sdk.dll", "digest": {"sha256": "ghi789..."}},
    {"name": "sbom.spdx.json", "digest": {"sha256": "jkl012..."}}
  ],
  "predicate": {
    "buildType": "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/provenance.yml@refs/heads/main",
    "builder": {"id": "https://github.com/actions/runner"},
    "buildConfig": {
      "sourceCommit": "abc123...",
      "buildArgs": {"Configuration": "Release", "TargetFramework": "net10.0"}
    },
    "materials": [
      {"uri": "git+https://github.com/tejasultronai-alt/orbit-trust.git", "digest": {"sha1": "abc123..."}},
      {"uri": "pkg:nuget/Microsoft.EntityFrameworkCore@10.0.15", "digest": {"sha256": "..."}},
      {"uri": "pkg:nuget/OpenIddict@7.10.1", "digest": {"sha256": "..."}}
    ],
    "metadata": {
      "buildInvocationId": "github-actions-123",
      "buildStartedOn": "2026-12-05T10:00:00Z",
      "buildFinishedOn": "2026-12-05T10:15:00Z",
      "completeness": {"parameters": true, "environment": true, "materials": true}
    }
  }
}
```

---

## Verification Procedures

### For Consumers

```bash
# 1. Verify .NET DLL
cosign verify-blob Orbit.Trust.Api.dll \
  --signature Orbit.Trust.Api.dll.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify NuGet package
cosign verify-blob Orbit.Trust.Sdk.nupkg \
  --signature Orbit.Trust.Sdk.nupkg.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify Docker image
cosign verify orbittrust/api:v1.0.0 \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify SBOM
cosign verify-blob sbom.spdx.json \
  --signature sbom.spdx.json.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify Provenance
cosign verify-blob provenance.intoto.jsonl \
  --signature provenance.intoto.jsonl.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify SLSA Provenance
slsa-verifier verify-artifact \
  --provenance-path provenance.intoto.jsonl \
  --source-uri github.com/tejasultronai-alt/orbit-trust \
  --source-tag v1.0.0 \
  artifact Orbit.Trust.Api.dll
```

---

## GitHub OIDC Identity

### Token Claims Used

| Claim | Value | Purpose |
|-------|-------|---------|
| `iss` | `https://token.actions.githubusercontent.com` | Issuer |
| `sub` | `repo:tejasultronai-alt/orbit-trust:ref:refs/tags/v1.0.0` | Subject |
| `repository` | `tejasultronai-alt/orbit-trust` | Repository |
| `repository_owner` | `orbit-trust` | Owner |
| `run_id` | `123456789` | Run ID |
| `run_number` | `42` | Run Number |
| `workflow` | `provenance.yml` | Workflow |
| `ref` | `refs/tags/v1.0.0` | Git Ref |
| `sha` | `abc123...` | Commit SHA |

### Verification Policy

```rego
# Cosign policy (Rego)
package cosign

# Allow signatures from ORBIT TRUST GitHub Actions
allow := {
  input.certificate_identity_matches("https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*")
  input.certificate_oidc_issuer == "https://token.actions.githubusercontent.com"
  input.certificate_github_workflow_repository == "tejasultronai-alt/orbit-trust"
}
```

---

## Verification Scripts

### Consumer Verification Script

```bash
#!/bin/bash
# verify-release.sh v1.0.0

set -euo pipefail

VERSION="v1.0.0"
ARTIFACTS_DIR="./artifacts"

echo "🔍 Verifying ORBIT TRUST $VERSION release artifacts..."

# 1. Verify DLL signatures
echo "🔐 Verifying DLL signatures..."
cosign verify-blob artifacts/api/Orbit.Trust.Api.dll \
  --signature artifacts/api/Orbit.Trust.Api.dll.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com" \
  || { echo "❌ API DLL signature verification failed"; exit 1; }

cosign verify-blob artifacts/sdk/Orbit.Trust.Sdk.dll \
  --signature artifacts/sdk/Orbit.Trust.Sdk.dll.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com" \
  || { echo "❌ SDK DLL signature verification failed"; exit 1; }

# Verify NuGet package
cosign verify-blob artifacts/sdk/Orbit.Trust.Sdk.nupkg \
  --signature artifacts/sdk/Orbit.Trust.Sdk.nupkg.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com" \
  || { echo "❌ NuGet package signature verification failed"; exit 1; }

# 2. Verify SBOM
echo "📋 Verifying SBOM..."
cosign verify-blob sbom.spdx.json \
  --signature sbom.spdx.json.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com" \
  || { echo "❌ SBOM signature verification failed"; exit 1; }

# 3. Verify Provenance
echo "📋 Verifying Provenance..."
cosign verify-blob provenance.intoto.jsonl \
  --signature provenance.intoto.jsonl.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com" \
  || { echo "❌ Provenance signature verification failed"; exit 1; }

# 3. Verify SLSA Provenance
echo "🔗 Verifying SLSA Provenance..."
slsa-verifier verify-artifact \
  --provenance-path provenance.intoto.jsonl \
  --source-uri github.com/tejasultronai-alt/orbit-trust \
  --source-tag v1.0.0 \
  artifact Orbit.Trust.Api.dll

# 3. Verify Docker Image
echo "🐳 Verifying Docker Image..."
cosign verify orbittrust/api:v1.0.0 \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com" \
  || { echo "❌ Docker image verification failed"; exit 1; }

# 4. Verify Hashes
echo "🔐 Verifying Hashes..."
sha256sum -c <<EOF
abc123def456...  Orbit.Trust.Api.dll
def456ghi789...  Orbit.Trust.Sdk.dll
ghi789jkl012...  Orbit.Trust.Sdk.nupkg
jkl012mno345...  sbom.spdx.json
mno345pqr678...  provenance.intoto.jsonl
EOF

echo "✅ All verifications passed!"
```

---

## SLSA Verification

### Using slsa-verifier

```bash
# Install slsa-verifier
go install github.com/slsa-framework/slsa-verifier/v2/cli/slsa-verifier@latest

# Verify artifact
slsa-verifier verify-artifact \
  --provenance-path provenance.intoto.jsonl \
  --source-uri github.com/tejasultronai-alt/orbit-trust \
  --source-tag v1.0.0 \
  artifact Orbit.Trust.Api.dll
```

### Expected Output

```
✅ Verification passed for Orbit.Trust.Api.dll
   ✓ Source URI matches: github.com/tejasultronai-alt/orbit-trust
   ✓ Source tag matches: v1.0.0
   ✓ Provenance predicate type: https://slsa.dev/provenance/v1
   ✓ Build type: https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/provenance.yml
   ✓ Builder ID: https://github.com/actions/runner
   ✓ Materials verified: 15 dependencies
   ✓ Subject digest matches: sha256:abc123...
```

---

## Troubleshooting

| Error | Cause | Resolution |
|-------|-------|------------|
| `certificate identity mismatch` | Wrong workflow/repo | Check `--certificate-identity-regexp` |
| `certificate oidc issuer mismatch` | Wrong issuer | Use `https://token.actions.githubusercontent.com` |
| `no matching signature` | Artifact not signed | Re-run signing workflow |
| `digest mismatch` | Artifact modified | Re-download artifact |
| `SLSA verification failed` | Provenance invalid | Check provenance document |

---

## CI/CD Integration

### Automated Verification in CI

```yaml
# .github/workflows/verify-artifacts.yml
name: Verify Artifacts
on:
  workflow_dispatch:
    inputs:
      tag:
        required: true
jobs:
  verify:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
        with:
          ref: ${{ github.event.inputs.tag }}
      
      - name: Download artifacts
        uses: actions/download-artifact@v4
        with:
          pattern: artifacts-*
          path: artifacts
      
      - name: Run verification
        run: ./scripts/verify-release.sh ${{ github.event.inputs.tag }}
```

---

## Resources

- [Sigstore Cosign](https://docs.sigstore.dev/cosign/overview/)
- [SLSA Provenance](https://slsa.dev/provenance/v1)
- [in-toto Attestation](https://github.com/in-toto/attestation)
- [SLSA GitHub Generator](https://github.com/slsa-framework/slsa-github-generator)
- [Cosign Documentation](https://docs.sigstore.dev/cosign/overview/)
- [GitHub OIDC](https://docs.github.com/en/actions/deployment/security-hardening-your-deployments/about-security-hardening-with-openid-connect)
