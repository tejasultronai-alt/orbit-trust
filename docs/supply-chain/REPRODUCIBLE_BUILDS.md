# Reproducible Builds Guide

## Overview

ORBIT TRUST aims for **bit-for-bit reproducible builds** — identical source code produces bit-for-bit identical artifacts every time.

## Requirements

| Requirement | Status | Implementation |
|-------------|--------|----------------|
| Deterministic compilation | ✅ | `<Deterministic>true</Deterministic>` |
| Fixed timestamps | ✅ | `<ContinuousIntegrationBuild>true</ContinuousIntegrationBuild>` |
| Fixed SDK version | 📋 Planned | `global.json` |
| Locked dependencies | ✅ | `packages.lock.json` |
| No non-deterministic inputs | ✅ | No timestamps, GUIDs, random in build |
| Documented build env | ✅ | This document |

---

## .NET Configuration

### Project-Level Settings

```xml
<PropertyGroup>
  <!-- Deterministic builds -->
  <Deterministic>true</Deterministic>
  <ContinuousIntegrationBuild>true</ContinuousIntegrationBuild>
  
  <!-- Disable non-deterministic features -->
  <DebugType>portable</DebugType>
  <DebugSymbols>false</DebugSymbols>
  
  <!-- Assembly versioning -->
  <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
  <GenerateDocumentationFile>false</GenerateDocumentationFile>
</PropertyGroup>
```

### Solution-Level (Directory.Build.props)

```xml
<!-- Directory.Build.props (planned) -->
<Project>
  <PropertyGroup>
    <Deterministic>true</Deterministic>
    <ContinuousIntegrationBuild>true</ContinuousIntegrationBuild>
    <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
    <DebugType>portable</DebugType>
    <DebugSymbols>false</DebugSymbols>
  </PropertyGroup>
</Project>
```

### Global SDK Pinning (global.json)

```json
{
  "sdk": {
    "version": "10.0.404",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
```

### Central Package Management

```xml
<!-- Directory.Packages.props (planned) -->
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="Microsoft.EntityFrameworkCore" Version="10.0.15" />
    <PackageVersion Include="OpenIddict" Version="7.10.1" />
    <PackageVersion Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="10.0.1" />
    <!-- ... all versions centralized -->
  </ItemGroup>
</Project>
```

---

## Lockfiles

### NuGet Lockfile

```bash
# Generate
dotnet restore --use-lock-file

# Verify
dotnet restore --locked-mode

# Commit
git add **/packages.lock.json
```

### Commit Lockfiles

```gitignore
# DO NOT ignore lockfiles
!**/packages.lock.json
!**/package-lock.json
!**/yarn.lock
```

---

## Docker Reproducibility

### Base Image Pinning

```dockerfile
# ❌ Non-reproducible (tag can change)
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# ✅ Reproducible (digest pinning)
FROM mcr.microsoft.com/dotnet/aspnet:10.0@sha256:abc123...
```

### Build Arguments

```dockerfile
# Pin all build args
ARG DOTNET_VERSION=10.0.404
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION}@sha256:... AS build
```

### Build Context

```dockerfile
# Deterministic copy order
COPY ["*.sln", "."]
COPY ["src/**/*.csproj", "src/"]
# ... explicit copy order

# No ADD with URLs
# No RUN with timestamps
# No random/date commands
```

### BuildKit Determinism

```dockerfile
# Enable BuildKit
# DOCKER_BUILDKIT=1

# Deterministic output
ENV SOURCE_DATE_EPOCH=1701787200  # Fixed timestamp
ENV BUILDKIT_PROGRESS=plain
```

---

## Verification Process

### Local Verification Script

```bash
#!/bin/bash
# verify-reproducible.sh

set -euo pipefail

echo "🔍 Verifying reproducible build..."

# Clean build 1
dotnet clean
dotnet restore
dotnet build -c Release

HASH1=$(sha256sum src/backend/src/Orbit.Trust.Api/bin/Release/net10.0/Orbit.Trust.Api.dll | cut -d' ' -f1)
echo "Build 1: $HASH1"

# Clean build 2
dotnet clean
dotnet restore
dotnet build -c Release

HASH2=$(sha256sum src/backend/src/Orbit.Trust.Api/bin/Release/net10.0/Orbit.Trust.Api.dll | cut -d' ' -f1)
echo "Build 2: $HASH2"

if [ "$HASH1" = "$HASH2" ]; then
    echo "✅ REPRODUCIBLE: Build artifacts are bit-for-bit identical"
    exit 0
else
    echo "❌ NON-REPRODUCIBLE: Hashes differ"
    echo "Build 1: $HASH1"
    echo "Build 2: $HASH2"
    exit 1
fi
```

### Docker Image Verification

```bash
#!/bin/bash
# verify-docker-reproducible.sh

# Build 1
docker compose build --no-cache
docker save orbittrust/api:test1 -o image1.tar
HASH1=$(sha256sum image1.tar | cut -d' ' -f1)

# Build 2
docker compose build --no-cache
docker save orbittrust/api:test2 -o image2.tar
HASH2=$(sha256sum image2.tar | cut -d' ' -f1)

if [ "$HASH1" = "$HASH2" ]; then
  echo "✅ Docker image reproducible"
else
  echo "❌ Docker image NOT reproducible"
  exit 1
fi
```

---

## CI/CD Integration

### GitHub Actions

```yaml
# .github/workflows/reproducible.yml
name: Verify Reproducible Build

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  reproducible:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
        with:
          fetch-depth: 0
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
          cache: true
      
      - name: Build 1
        run: |
          dotnet clean
          dotnet restore
          dotnet build -c Release
          sha256sum src/backend/src/Orbit.Trust.Api/bin/Release/net10.0/Orbit.Trust.Api.dll > hash1.txt
      
      - name: Build 2
        run: |
          dotnet clean
          dotnet restore
          dotnet build -c Release
          sha256sum src/backend/src/Orbit.Trust.Api/bin/Release/net10.0/Orbit.Trust.Api.dll > hash2.txt
      
      - name: Compare
        run: |
          if diff hash1.txt hash2.txt; then
            echo "✅ Reproducible"
          else
            echo "❌ Non-reproducible"
            exit 1
          fi
```

---

## Common Non-Determinism Sources

| Source | Problem | Fix |
|--------|---------|-----|
| `DateTime.Now` in build | Timestamps in assembly | Use `SOURCE_DATE_EPOCH` |
| `Guid.NewGuid()` | Random GUIDs | Fixed GUIDs or deterministic generation |
| File timestamps | FS timestamps | `SOURCE_DATE_EPOCH` |
| Random GUIDs in code | Non-deterministic IDs | Deterministic GUID generation |
| Parallel build order | Non-deterministic order | Single-threaded or deterministic ordering |
| File system order | OS-dependent | Explicit file lists |

### Environment Variables

```bash
# Set in CI/CD
export SOURCE_DATE_EPOCH=1701787200  # Fixed: 2023-12-05 00:00:00 UTC
export DOTNET_DETERMINISTIC=true
export DOTNET_CLI_TELEMETRY_OPTOUT=1
```

---

## Verification Checklist

### Pre-Release Checklist

- [ ] `dotnet build -c Release` produces identical hashes on clean rebuilds
- [ ] Docker image hashes match across rebuilds
- [ ] All lockfiles committed (`packages.lock.json`, `package-lock.json`)
- [ ] `global.json` pins .NET SDK version
- [ ] Docker base images pinned by digest
- [ ] `SOURCE_DATE_EPOCH` set in CI
- [ ] No `DateTime.Now`, `Guid.NewGuid()`, `Random` in build-time code
- [ ] SBOMs match across builds

### Automation

```yaml
# .github/workflows/reproducibility.yml
name: Verify Reproducibility
on: [push, pull_request]
jobs:
  reproducible:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
        with:
          fetch-depth: 0
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
      - run: ./scripts/verify-reproducible.sh
```

---

## Troubleshooting

### Common Non-Determinism

| Symptom | Cause | Fix |
|---------|-------|-----|
| Different PE headers | Timestamps in PE header | `Deterministic=true` + `ContinuousIntegrationBuild=true` |
| Different MVID | Random MVID generation | `Deterministic=true` |
| Different file order | FS iteration order | Explicit file lists in `.csproj` |
| Different timestamps | Build timestamps | `ContinuousIntegrationBuild=true` |
| Different GUIDs | `Guid.NewGuid()` | Remove or use deterministic GUID |

### Debugging

```bash
# Compare two builds
diff <(dotnet build -c Release --verbosity diagnostic 2>&1 | grep -E "Hash|MVID|Timestamp") \
      <(dotnet build -c Release --verbosity diagnostic 2>&1 | grep -E "Hash|MVID|Timestamp")

# Inspect PE headers
dotnet-peheader Orbit.Trust.Api.dll | head -50
```

---

## Resources

- [Deterministic Builds in .NET](https://learn.microsoft.com/en-us/dotnet/core/project-sdk/msbuild-props#deterministic)
- [Source Date Epoch](https://reproducible-builds.org/docs/source-date-epoch/)
- [Reproducible Builds Project](https://reproducible-builds.org/)
- [Docker Reproducible Builds](https://docs.docker.com/build/building/reproducible/)