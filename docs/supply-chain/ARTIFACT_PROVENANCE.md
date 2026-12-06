# Build Provenance & Artifact Attestation

## Overview

ORBIT TRUST implements **SLSA Level 3** build provenance using GitHub Actions, providing cryptographic proof of how artifacts were built, from what source, and by what process.

## SLSA Level 3 Requirements

| Level | Requirement | ORBIT TRUST Status |
|-------|-------------|-------------------|
| **L1** | Build scripted | ✅ GitHub Actions |
| **L2** | Tamper-resistant | ✅ GitHub Actions + OIDC |
| **L3** | Hardened builds | ✅ Provenance + SBOM + signed artifacts |
| **L4** | Hermetic builds | 📋 Planned |

---

## Provenance Generation

### GitHub Actions Workflow

```yaml
# .github/workflows/provenance.yml
name: Build & Provenance

on:
  push:
    tags: ['v*']
  workflow_dispatch:

permissions:
  contents: read
  id-token: write      # OIDC token for provenance
  attestations: write  # For artifact attestations
  packages: write      # For package publishing

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
        with:
          fetch-depth: 0  # Full history for provenance
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
          cache: true
      
      - name: Restore
        run: dotnet restore
      
      - name: Build
        run: dotnet build -c Release --no-restore
      
      - name: Test
        run: dotnet test --no-build -c Release
      
      - name: Generate SBOM
        uses: anchore/sbom-action@v0
        with:
          format: spdx-json
          output-file: sbom.spdx.json
      
      - name: Generate Provenance
        uses: slsa-framework/slsa-github-generator/.github/workflows/generator_generic_slsa3.yml@v1.9.0
        with:
          base64-subjects: "${{ hashFiles('artifacts/**') }}"
      
      - name: Sign Artifacts
        uses: sigstore/cosign-installer@v3
        with:
          cosign-version: 'v2.2.0'
      
      - name: Sign Artifacts
        run: |
          cosign sign-blob --yes artifacts/Orbit.Trust.Api.dll \
            --output-signature artifacts/Orbit.Trust.Api.dll.sig
          cosign sign-blob --yes artifacts/sbom.spdx.json \
            --output-signature artifacts/sbom.spdx.json.sig
      
      - name: Upload Artifacts
        uses: actions/upload-artifact@v4
        with:
          name: artifacts
          path: artifacts/
      
      - name: Upload SBOM
        uses: actions/upload-artifact@v4
        with:
          name: sbom
          path: sbom.spdx.json
```

---

## Provenance Document Structure (SLSA v1)

### In-toto Statement

```json
{
  "_type": "https://in-toto.io/Statement/v0.1",
  "predicateType": "https://slsa.dev/provenance/v1",
  "subject": [
    {
      "name": "orbittrust/api",
      "digest": {
        "sha256": "abc123def456..."
      }
    },
    {
      "name": "Orbit.Trust.Api.dll",
      "digest": {
        "sha256": "def456ghi789..."
      }
    },
    {
      "name": "sbom.spdx.json",
      "digest": {
        "sha256": "ghi789jkl012..."
      }
    }
  ],
  "predicate": {
    "buildType": "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/build.yml@refs/heads/main",
    "builder": {
      "id": "https://github.com/actions/runner"
    },
    "buildConfig": {
      "sourceCommit": "abc123def456...",
      "buildArgs": {
        "Configuration": "Release",
        "TargetFramework": "net10.0"
      }
    },
    "materials": [
      {
        "uri": "git+https://github.com/tejasultronai-alt/orbit-trust.git",
        "digest": {
          "sha1": "abc123def456..."
        }
      },
      {
        "uri": "pkg:nuget/Microsoft.EntityFrameworkCore@10.0.15",
        "digest": {
          "sha256": "sha256:..."
        }
      },
      {
        "uri": "pkg:nuget/OpenIddict@7.10.1",
        "digest": {
          "sha256": "sha256:..."
        }
      }
      // ... all transitive dependencies
    ],
    "metadata": {
      "buildInvocationId": "github-actions-run-123456789",
      "buildStartedOn": "2026-12-05T10:00:00Z",
      "buildFinishedOn": "2026-12-05T10:15:00Z",
      "completeness": {
        "parameters": true,
        "environment": true,
        "materials": true
      }
    }
  }
}
```

---

## Artifact Signing

### Cosign Keyless Signing

```bash
# Install cosign
cosign version  # v2.2.0+

# Sign artifact (keyless - uses OIDC)
cosign sign-blob --yes artifacts/Orbit.Trust.Api.dll \
  --output-signature artifacts/Orbit.Trust.Api.dll.sig

# Verify signature
cosign verify-blob artifacts/Orbit.Trust.Api.dll \
  --signature artifacts/Orbit.Trust.Api.dll.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"
```

### Docker Image Signing

```bash
# Sign container image
cosign sign --yes orbittrust/api:v1.0.0

# Verify
cosign verify orbittrust/api:v1.0.0 \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"
```

### SBOM Signing

```bash
# Sign SBOM
cosign sign-blob --yes sbom.spdx.json \
  --output-signature sbom.spdx.json.sig

# Verify SBOM
cosign verify-blob sbom.spdx.json \
  --signature sbom.spdx.json.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*"
```

---

## Verification Procedures

### Consumer Verification

```bash
# Verify artifact
cosign verify-blob Orbit.Trust.Api.dll \
  --signature Orbit.Trust.Api.dll.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify Docker image
cosign verify orbittrust/api:v1.0.0 \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# Verify SBOM
cosign verify-blob sbom.spdx.json \
  --signature sbom.spdx.json.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*"
```

### SLSA Verification

```bash
# Verify SLSA provenance
slsa-verifier verify-artifact \
  --provenance-path provenance.intoto.jsonl \
  --source-uri github.com/tejasultronai-alt/orbit-trust \
  --source-tag v1.0.0 \
  artifact Orbit.Trust.Api.dll
```

---

## Artifact Integrity Verification

### Hash Verification

```bash
# SHA256 verification
sha256sum -c <<EOF
abc123def456...  Orbit.Trust.Api.dll
def456ghi789...  sbom.spdx.json
ghi789jkl012...  Orbit.Trust.Sdk.dll
EOF
```

### In-toto Verification

```bash
# Verify in-toto layout
in-toto-verify --layout layout.json
```

---

## Build Environment Attestation

### GitHub Actions OIDC Token

The GitHub Actions OIDC token provides:

```json
{
  "iss": "https://token.actions.githubusercontent.com",
  "sub": "repo:tejasultronai-alt/orbit-trust:ref:refs/tags/v1.0.0",
  "repository": "tejasultronai-alt/orbit-trust",
  "repository_owner": "orbit-trust",
  "run_id": "123456789",
  "run_number": "42",
  "run_attempt": "1",
  "actor": "dependabot[bot]",
  "workflow": "build.yml",
  "ref": "refs/tags/v1.0.0",
  "sha": "abc123def456...",
  "ref_type": "tag"
}
```

### Build Environment Metadata

```json
{
  "buildEnvironment": {
    "os": "ubuntu-22.04",
    "architecture": "x86_64",
    "runtime": ".NET 10.0.404",
    "docker": "24.0.7",
    "git": "2.43.0"
  },
  "compiler": {
    "name": "Roslyn",
    "version": "4.10.0"
  },
  "buildCommand": "dotnet build -c Release --no-restore",
  "buildStartTime": "2026-12-05T10:00:00Z",
  "buildEndTime": "2026-12-05T10:15:00Z"
}
```

---

## Verification by Consumers

### Quick Verification Script

```bash
#!/bin/bash
# verify-release.sh v1.0.0

VERSION="v1.0.0"
ARTIFACT="Orbit.Trust.Api.dll"

echo "🔍 Verifying ORBIT TRUST $VERSION artifacts..."

# 1. Verify signatures
echo "🔐 Verifying signatures..."
cosign verify-blob Orbit.Trust.Api.dll \
  --signature Orbit.Trust.Api.dll.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com" \
  || { echo "❌ Signature verification failed"; exit 1; }

# 2. Verify hashes
echo "🔐 Verifying hashes..."
sha256sum -c <<EOF || { echo "❌ Hash mismatch"; exit 1; }
abc123...  Orbit.Trust.Api.dll
def456...  Orbit.Trust.Sdk.dll
ghi789...  sbom.spdx.json
EOF

# 3. Verify SBOM
echo "📋 Verifying SBOM..."
cosign verify-blob sbom.spdx.json \
  --signature sbom.spdx.json.sig \
  --certificate-identity-regexp "https://github.com/tejasultronai-alt/orbit-trust/.github/workflows/.*" \
  --certificate-oidc-issuer "https://token.actions.githubusercontent.com"

# 4. Verify SLSA provenance
echo "📋 Verifying provenance..."
slsa-verifier verify-artifact \
  --provenance-path provenance.intoto.jsonl \
  --source-uri github.com/tejasultronai-alt/orbit-trust \
  --source-tag v1.0.0 \
  artifact Orbit.Trust.Api.dll

echo "✅ All verifications passed!"
```

---

## Storage & Distribution

### Provenance Storage

| Artifact | Location | Retention |
|----------|----------|-----------|
| Provenance (in-toto) | GitHub Release assets | Permanent |
| Signatures (.sig) | GitHub Release assets | Permanent |
| SBOM | GitHub Release assets | Permanent |
| Build logs | GitHub Actions | 90 days |
| OIDC tokens | Ephemeral | Not stored |

### Distribution Channels

| Channel | Artifacts | Provenance |
|---------|-----------|------------|
| GitHub Releases | Binaries, SBOM, signatures | Full provenance |
| Docker Hub / GHCR | Docker images | Cosign signatures |
| NuGet.org | .NET packages | Package signing |
| npm | TypeScript SDK | npm provenance |

---

## Audit Trail

### Provenance Audit Log

| Field | Value |
|-------|-------|
| Build ID | github-actions-123456 |
| Commit SHA | abc123def456... |
| Tag | v1.0.0 |
| Timestamp | 2026-12-05T10:15:00Z |
| Builder | GitHub Actions (ubuntu-22.04) |
| SBOM Hash | sha256:abc123... |
| Artifact Hashes | See manifest |

### Audit Verification

```bash
# Verify build was triggered by tag push
gh run view 123456789 --json event,headBranch,headSha

# Verify workflow was not modified
gh api repos/tejasultronai-alt/orbit-trust/actions/workflows/build.yml --jq '.updated_at'

# Verify no manual dispatch
gh run view 123456789 --json trigger --jq '.trigger == "push"'
```

---

## Incident Response

### Compromised Build

1. **Revoke** compromised certificates/keys
2. **Revoke** compromised GitHub tokens
3. **Revoke** compromised Docker credentials
4. **Rebuild** all affected artifacts from clean source
5. **Publish** new signatures + provenance
6. **Notify** consumers via security advisory

### Verification Failure Response

| Failure | Action |
|---------|--------|
| Signature mismatch | Do not use artifact; report to security@ |
| Hash mismatch | Do not use; rebuild from source |
| Provenance missing | Do not use; report to security@ |
| Expired certificate | Rotate keys; re-sign artifacts |

---

## Resources

- [SLSA Provenance Spec](https://slsa.dev/provenance/v1)
- [in-toto Attestation](https://github.com/in-toto/attestation)
- [Cosign Documentation](https://docs.sigstore.dev/cosign/overview/)
- [SLSA GitHub Generator](https://github.com/slsa-framework/slsa-github-generator)
- [Sigstore Cosign](https://docs.sigstore.dev/cosign/overview/)
- [GitHub OIDC](https://docs.github.com/en/actions/deployment/security-hardening-your-deployments/about-security-hardening-with-openid-connect)
