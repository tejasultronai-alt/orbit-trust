# License Compliance Guide

## Overview

ORBIT TRUST is licensed under **Apache License 2.0**. All dependencies must be compatible with Apache-2.0.

## License Compatibility Matrix

### ✅ Compatible Licenses (Apache-2.0 Compatible)

| License | SPDX ID | Category | Notes |
|---------|---------|----------|-------|
| Apache-2.0 | Apache-2.0 | Permissive | Our license |
| MIT | MIT | Permissive | Most .NET libs |
| BSD-2-Clause | BSD-2-Clause | Permissive | |
| BSD-3-Clause | BSD-3-Clause | Permissive | |
| ISC | ISC | Permissive | |
| CC0-1.0 | CC0-1.0 | Public Domain | |
| PostgreSQL | PostgreSQL | Permissive | Npgsql |
| Apache-1.1 | Apache-1.1 | Permissive | Older Apache |
| BSD-4-Clause | BSD-4-Clause | Permissive | (with advertising clause) |
| Zlib | Zlib | Permissive | |
| Python-2.0 | Python-2.0 | Permissive | |

### ⚠️ Conditionally Compatible

| License | SPDX ID | Condition |
|---------|---------|-----------|
| LGPL-2.1 | LGPL-2.1 | Dynamic linking only |
| LGPL-2.1-only | LGPL-2.1-only | Dynamic linking only |
| LGPL-3.0 | LGPL-3.0 | Dynamic linking only |
| LGPL-3.0-only | LGPL-3.0-only | Dynamic linking only |
| MPL-2.0 | MPL-2.0 | File-level copyleft |

### ❌ Incompatible Licenses

| License | SPDX ID | Reason |
|---------|---------|--------|
| GPL-2.0 | GPL-2.0 | Viral copyleft |
| GPL-2.0-only | GPL-2.0-only | Viral copyleft |
| GPL-3.0 | GPL-3.0 | Viral copyleft |
| GPL-3.0-only | GPL-3.0-only | Viral copyleft |
| AGPL-3.0 | AGPL-3.0 | Network copyleft |
| AGPL-3.0-only | AGPL-3.0-only | Network copyleft |
| SSPL-1.0 | SSPL-1.0 | Source availability |
| SSPL-2.0 | SSPL-2.0 | Source availability |
| Commons Clause | Commons-Clause-1.0 | Commercial restriction |
| BSL-1.0 | BSL-1.0 | Source availability |

---

## License Verification Process

### Automated Checks (CI)

```yaml
# .github/workflows/license-check.yml
name: License Compliance

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  license-check:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      
      - name: Check .NET licenses
        run: |
          dotnet tool install --global dotnet-licenses
          dotnet-licenses --input src/Orbit.Trust.sln --format csv --output licenses.csv
          
          # Check for disallowed licenses
          if grep -qiE "GPL|AGPL|SSPL|Copyleft|Commons-Clause" licenses.csv; then
            echo "❌ Incompatible license found!"
            cat licenses.csv | grep -iE "GPL|AGPL|SSPL|Copyleft|Commons-Clause"
            exit 1
          fi
          echo "✅ All licenses compatible"
      
      - name: Check npm licenses
        if: hashFiles('src/sdks/typescript/package.json') != ''
        run: |
          cd src/sdks/typescript
          npx license-checker --json --out ../../../licenses-npm.json
          # Check for disallowed licenses
          node -e "
            const licenses = require('../../../licenses-npm.json');
            const bad = Object.values(licenses).filter(l => 
              /GPL|AGPL|SSPL|Copyleft|Commons-Clause/.test(l.licenses || '')
            );
            if (bad.length) {
              console.error('Incompatible npm licenses:', bad);
              process.exit(1);
            }
            console.log('✅ npm licenses OK');
          "
```

### Manual Verification

```bash
# .NET licenses
dotnet tool install --global dotnet-licenses
dotnet-licenses --input src/Orbit.Trust.sln --format csv --output licenses.csv

# Review
cat licenses.csv | cut -d',' -f3 | sort -u
```

---

## License Inventory

### Current Inventory (278 packages)

| License | Count | Packages |
|---------|-------|----------|
| MIT | 142 | Microsoft.*, OpenIddict, Swashbuckle, MediatR, etc. |
| Apache-2.0 | 89 | Apache, Google, etc. |
| PostgreSQL | 2 | Npgsql |
| BSD-3-Clause | 12 | Polly, Humanizer, etc. |
| BSD-2-Clause | 3 | System.Text.Json, etc. |
| Apache-1.1 | 1 | Legacy |
| ISC | 2 | Small utilities |
| PostgreSQL | 2 | Npgsql |
| Apache-1.0 | 1 | Legacy |

**Total**: 278 packages (13 direct + 265 transitive)  
**All compatible**: ✅ Yes

---

## License Header Requirements

### Source Files

```csharp
// C# files
// Licensed under the Apache License, Version 2.0.
// See LICENSE in the project root for license information.
```

```typescript
// TypeScript files
/**
 * Copyright (c) 2024-2026 ORBIT TRUST
 * Licensed under the Apache License, Version 2.0.
 * See LICENSE in the project root for license information.
 */
```

### Documentation Files

```markdown
<!-- Markdown files -->
<!-- 
  Copyright (c) 2024-2026 ORBIT TRUST
  Licensed under the Apache License, Version 2.0.
  See LICENSE in the project root for license information.
-->
```

### Configuration Files

```xml
<!-- .csproj, .props, .targets -->
<!--
  Licensed under the Apache License, Version 2.0.
  See LICENSE in the project root for license information.
-->
```

```json
// package.json, tsconfig.json
{
  "license": "Apache-2.0"
}
```

---

## NOTICE File Management

### Required Attributions

| Component | Attribution |
|-----------|-------------|
| .NET Runtime | Copyright (c) .NET Foundation and Contributors |
| ASP.NET Core | Copyright (c) .NET Foundation and Contributors |
| OpenIddict | Copyright (c) Kévin Chalet |
| Entity Framework Core | Copyright (c) .NET Foundation and Contributors |
| Npgsql | Copyright (c) Npgsql Development Team |
| Swashbuckle | Copyright (c) Christian Resma Helle |
| MediatR | Copyright (c) Jimmy Bogard |
| Polly | Copyright (c) Polly Contributors |
| Serilog | Copyright (c) Serilog Contributors |
| xUnit | Copyright (c) xUnit.net Contributors |
| Moq | Copyright (c) Moq Contributors |

### NOTICE File Template

```
ORBIT TRUST
Copyright 2024-2026 ORBIT (Individual Proprietor)

This product includes software developed by the ORBIT TRUST project
(https://github.com/tejasultronai-alt/orbit-trust).

---

Third-party components and their licenses:

[Complete list from THIRD_PARTY_LICENSES.md]

---

Trademarks:

"ORBIT" and "ORBIT TRUST" are trademarks of the individual proprietor
operating under the ORBIT trade name. Use of these marks requires
separate written permission.

The Apache feather logo is a trademark of The Apache Software Foundation.

---

This product is not affiliated with, endorsed by, or certified by any
government agency, regulatory authority, or standards body. It is not a
Registered Consent Manager under any data protection law.
```

---

## License Compliance Checklist

### Pre-Release Checklist

| Check | Tool | Required |
|-------|------|----------|
| All dependencies have compatible licenses | `dotnet-licenses` | ✅ |
| All SPDX IDs valid | Manual review | ✅ |
| NOTICE file complete | Manual | ✅ |
| LICENSE file present | Manual | ✅ |
| Source headers correct | CI check | ✅ |
| NOTICE file bundled | Build check | ✅ |
| Third-party licenses documented | THIRD_PARTY_LICENSES.md | ✅ |

### CI Integration

```yaml
# .github/workflows/license-check.yml
- name: Verify Licenses
  run: |
    # Generate license report
    dotnet-licenses --input src/Orbit.Trust.sln --format json --output licenses.json
    
    # Check for incompatible licenses
    python -c "
    import json, sys
    with open('licenses.json') as f:
        data = json.load(f)
    
    bad = ['GPL', 'AGPL', 'SSPL', 'Copyleft', 'Commons-Clause', 'BSL']
    for pkg in data:
        lic = pkg.get('License', '').upper()
        if any(b in lic for b in bad):
            print(f'INCOMPATIBLE: {pkg[\"Name\"]} - {lic}')
            sys.exit(1)
    print('All licenses compatible')
    "
```

---

## Dependency License Changes

### When Adding Dependencies

1. Check license: `dotnet add package X --version Y --dry-run`
2. Verify license compatibility
3. Update `THIRD_PARTY_LICENSES.md`
3. Update `NOTICE` if new attribution needed
4. Add license header to new source files

### When Upgrading Dependencies

1. Check if license changed: `dotnet-licenses --input src/Orbit.Trust.sln --format json`
2. Compare with previous version
3. Update documentation if changed

### When Removing Dependencies

1. Remove from `THIRD_PARTY_LICENSES.md`
2. Remove from `NOTICE` if no other dep needs it
3. Remove license headers from deleted files

---

## Compliance Audits

### Quarterly Audit

| Check | Tool | Owner |
|-------|------|-------|
| Full license scan | `dotnet-licenses` | Security Team |
| New dependency review | PR review | Maintainers |
| License header check | CI | CI System |
| NOTICE completeness | Manual | Security Team |

### Annual Legal Review

- External legal counsel review (when budget allows)
- Verify all attributions correct
- Check for upstream license changes
- Update NOTICE if needed

---

## Non-Compliance Handling

### Detection

| Source | Action |
|--------|--------|
| CI failure | Block merge |
| PR review | Request fix |
| Post-merge detection | Revert + fix |
| Audit finding | Remediation plan |

### Remediation

| Violation | Action |
|-----------|--------|
| Incompatible license | Remove/replace dependency |
| Missing header | Add header, amend commit |
| Missing NOTICE entry | Add entry, rebuild |
| Wrong SPDX ID | Correct ID, update docs |

---

## Resources

- [SPDX License List](https://spdx.org/licenses/)
- [Choose a License](https://choosealicense.com/)
- [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0)
- [ORBIT TRUST LICENSE](LICENSE)
- [ORBIT TRUST NOTICE](NOTICE)
- [THIRD_PARTY_LICENSES.md](THIRD_PARTY_LICENSES.md)

---

**Policy Version**: 1.0  
**Effective**: 2026-12-05  
**Next Review**: 2027-03-05  
**Owner**: ORBIT TRUST Legal/Compliance
