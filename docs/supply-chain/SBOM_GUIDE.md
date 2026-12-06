# SBOM Generation & Usage Guide

## Overview

This guide explains how to generate, verify, and use Software Bill of Materials (SBOM) for ORBIT TRUST.

## Tools

| Tool | Version | Purpose |
|------|---------|---------|
| **Syft** | v1.12.0 | Primary SBOM generator (SPDX 2.3, CycloneDX) |
| **dotnet CLI** | 10.0.404 | .NET dependency resolution |
| **Trivy** | 0.50.0 | Container vulnerability scanning |
| **Grype** | 0.78.0 | Alternative container scanner |

---

## Generating SBOMs

### .NET Solution SBOM

```bash
# From repository root
cd E:\OpenSource\orbit-trust

# Generate SPDX 2.3 (license-focused)
syft dir . -o spdx-json=docs/supply-chain/sbom/dotnet-sbom.spdx.json

# Generate CycloneDX (dependency analysis)
syft dir . -o cyclonedx-json=docs/supply-chain/sbom/dotnet-sbom.cdx.json

# Or use dotnet CLI
dotnet sbom --format spdx --output docs/supply-chain/sbom/dotnet-sbom.spdx.json
```

### Docker Image SBOM

```bash
# Build image first
docker compose build

# Scan built image
syft image orbittrust/api:latest -o spdx-json=docs/supply-chain/sbom/docker-sbom.spdx.json
syft image orbittrust/api:latest -o cyclonedx-json=docs/supply-chain/sbom/docker-sbom.cdx.json

# Or scan directly from Docker daemon
syft docker:orbittrust/api:latest -o cyclonedx-json=docker-sbom.cdx.json
```

### npm/TypeScript SBOM (Future)

```bash
# When TypeScript SDK is implemented
cd src/sdks/typescript
syft dir . -o spdx-json=../../../docs/supply-chain/sbom/npm-sbom.spdx.json
```

---

## Verifying SBOMs

### Validate SPDX Format

```bash
# Using spdx-tools (if available)
spdx-tools validate docs/supply-chain/sbom/dotnet-sbom.spdx.json

# Or with syft
syft validate docs/supply-chain/sbom/dotnet-sbom.spdx.json
```

### Verify CycloneDX Format

```bash
# Using cyclonedx-cli
cyclonedx-cli validate --input-file docs/supply-chain/sbom/dotnet-sbom.cdx.json
```

### Cross-Reference with Build

```bash
# Verify SBOM matches actual build
dotnet restore
dotnet build -c Release

# Compare package versions in SBOM with actual build
jq -r '.packages[] | select(.name | startswith("Microsoft.")) | "\(.name) \(.versionInfo)"' \
  docs/supply-chain/sbom/dotnet-sbom.spdx.json | sort
```

---

## Using SBOMs

### Vulnerability Scanning

```bash
# Scan SBOM for vulnerabilities (Grype)
grype sbom:docs/supply-chain/sbom/dotnet-sbom.spdx.json

# Scan Docker SBOM
grype sbom:docs/supply-chain/sbom/docker-sbom.cdx.json

# Or use Trivy with SBOM
trivy sbom docs/supply-chain/sbom/docker-sbom.spdx.json
```

### License Compliance

```bash
# Extract all licenses from SBOM
jq -r '.packages[] | "\(.name) \(.versionInfo) \(.licenseConcluded)"' \
  docs/supply-chain/sbom/dotnet-sbom.spdx.json | sort -u

# Check for incompatible licenses
jq -r '.packages[] | select(.licenseConcluded | test("GPL|AGPL|LGPL")) | "\(.name) \(.licenseConcluded)"' \
  docs/supply-chain/sbom/dotnet-sbom.spdx.json
```

### Dependency Analysis

```bash
# Show all dependencies of a specific package
jq -r '.relationships[] | select(.spdxElementId == "SPDXRef-Package-OpenIddict") | .relatedSpdxElement' \
  docs/supply-chain/sbom/dotnet-sbom.spdx.json

# Show dependency tree
jq -r '.relationships[] | select(.relationshipType == "DEPENDS_ON") | "\(.spdxElementId) -> \(.relatedSpdxElement)"' \
  docs/supply-chain/sbom/dotnet-sbom.spdx.json
```

---

## CI/CD Integration

### GitHub Actions

```yaml
# .github/workflows/sbom.yml
name: Generate SBOM

on:
  push:
    tags: ['v*']
  workflow_dispatch:

jobs:
  sbom:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      attestations: write
      id-token: write
    steps:
      - uses: actions/checkout@v4
        with:
          fetch-depth: 0
      
      - name: Generate SBOM
        uses: anchore/sbom-action@v0
        with:
          format: spdx-json
          output-file: sbom.spdx.json
      
      - name: Upload SBOM
        uses: actions/upload-artifact@v4
        with:
          name: sbom
          path: sbom.spdx.json
      
      - name: Generate Provenance
        uses: slsa-framework/slsa-github-generator/.github/workflows/generator_generic_slsa3.yml@v1.9.0
```

### Attestation Generation

```bash
# Generate SLSA provenance
slsa-github-generator \
  --github-repository tejasultronai-alt/orbit-trust \
  --github-token ${GITHUB_TOKEN} \
  --artifact orbittrust-api.dll \
  --sbom sbom.spdx.json
```

---

## SBOM Distribution

### Publishing

| Channel | Format | Audience |
|---------|--------|----------|
| GitHub Release | SPDX + CycloneDX | Public |
| Docker Hub | CycloneDX (attached) | Container users |
| Package Registry | SPDX (NuGet) | .NET consumers |
| Website | Both | Transparency |

### Retention Policy

| SBOM Type | Retention | Archive |
|-----------|-----------|---------|
| Release SBOMs | Permanent | GitHub Releases |
| Pre-release SBOMs | 90 days | CI artifacts |
| Docker SBOMs | Permanent | Docker Hub / GHCR |

---

## Troubleshooting

### Common Issues

| Issue | Cause | Resolution |
|-------|-------|------------|
| Missing packages in SBOM | Build not run before scan | Run `dotnet build` first |
| Missing transitive deps | `dotnet list package` not run | Run `dotnet list package --include-transitive` |
| Docker SBOM missing base | Base image not pulled | `docker pull` base image first |
| License missing | Package metadata missing | Check upstream package metadata |

### Performance Tips

| Tip | Impact |
|-----|--------|
| Use `syft dir .` not `syft packages` | 10x faster |
| Cache syft cache dir | 50% faster subsequent runs |
| Use `--exclude` for test dirs | Reduces noise |
| Parallel CI jobs | Faster CI pipeline |

---

## Resources

- [SPDX Specification](https://spdx.github.io/spdx-spec/v2.3/)
- [CycloneDX Specification](https://cyclonedx.org/specification/overview/)
- [Syft Documentation](https://github.com/anchore/syft)
- [NTIA SBOM Guidelines](https://www.ntia.gov/SBOM)
- [SLSA Provenance](https://slsa.dev/provenance/v1)
