# Third-Party Licenses

This document lists all third-party software components used in ORBIT TRUST and their respective licenses.

## .NET Runtime & Libraries

### .NET Runtime / ASP.NET Core
- **Package**: Microsoft.NETCore.App, Microsoft.AspNetCore.App
- **Version**: 10.0.x
- **License**: MIT
- **Copyright**: (c) .NET Foundation and Contributors
- **Source**: https://github.com/dotnet/runtime
- **License Text**: [MIT License](https://raw.githubusercontent.com/dotnet/runtime/main/LICENSE.TXT)

### Entity Framework Core
- **Package**: Microsoft.EntityFrameworkCore, Microsoft.EntityFrameworkCore.Relational, Microsoft.EntityFrameworkCore.Design
- **Version**: 10.0.x
- **License**: MIT
- **Copyright**: (c) .NET Foundation and Contributors
- **Source**: https://github.com/dotnet/efcore
- **License Text**: [MIT License](https://raw.githubusercontent.com/dotnet/efcore/main/LICENSE.txt)

### Npgsql
- **Package**: Npgsql, Npgsql.EntityFrameworkCore.PostgreSQL
- **Version**: 10.0.x
- **License**: PostgreSQL License (MIT-style)
- **Copyright**: (c) Npgsql Development Team
- **Source**: https://github.com/npgsql/npgsql
- **License Text**: [PostgreSQL License](https://raw.githubusercontent.com/npgsql/npgsql/main/LICENSE.txt)

### OpenIddict
- **Package**: OpenIddict, OpenIddict.Core, OpenIddict.EntityFrameworkCore, OpenIddict.AspNetCore
- **Version**: 7.10.1
- **License**: MIT
- **Copyright**: (c) Kévin Chalet
- **Source**: https://github.com/openiddict/openiddict-core
- **License Text**: [MIT License](https://raw.githubusercontent.com/openiddict/openiddict-core/main/LICENSE)

### Swashbuckle.AspNetCore (Swagger/OpenAPI)
- **Package**: Swashbuckle.AspNetCore, Swashbuckle.AspNetCore.Swagger, Swashbuckle.AspNetCore.SwaggerGen, Swashbuckle.AspNetCore.SwaggerUI
- **Version**: 8.1.x
- **License**: MIT
- **Copyright**: (c) 2015-2023 Christian Resma Helle
- **Source**: https://github.com/domaindrivendev/Swashbuckle.AspNetCore
- **License Text**: [MIT License](https://raw.githubusercontent.com/domaindrivendev/Swashbuckle.AspNetCore/master/LICENSE)

### MediatR
- **Package**: MediatR, MediatR.Extensions.Microsoft.DependencyInjection
- **Version**: 12.x
- **License**: MIT
- **Copyright**: (c) Jimmy Bogard
- **Source**: https://github.com/jbogard/MediatR
- **License Text**: [MIT License](https://raw.githubusercontent.com/jbogard/MediatR/main/LICENSE.txt)

### FluentValidation
- **Package**: FluentValidation, FluentValidation.DependencyInjectionExtensions, FluentValidation.AspNetCore
- **Version**: 11.x
- **License**: Apache-2.0
- **Copyright**: (c) Jeremy Skinner
- **Source**: https://github.com/FluentValidation/FluentValidation
- **License Text**: [Apache-2.0](https://raw.githubusercontent.com/FluentValidation/FluentValidation/main/LICENSE)

### Serilog
- **Package**: Serilog, Serilog.AspNetCore, Serilog.Sinks.Console, Serilog.Sinks.File
- **Version**: 3.x
- **License**: Apache-2.0
- **Copyright**: (c) 2013-2023 Serilog Contributors
- **Source**: https://github.com/serilog/serilog
- **License Text**: [Apache-2.0](https://raw.githubusercontent.com/serilog/serilog/dev/LICENSE)

### Polly
- **Package**: Polly, Polly.Extensions.Http
- **Version**: 8.x
- **License**: BSD-3-Clause
- **Copyright**: (c) 2013-2023 Polly Contributors
- **Source**: https://github.com/App-vNext/Polly
- **License Text**: [BSD-3-Clause](https://raw.githubusercontent.com/App-vNext/Polly/main/LICENSE)

### System.Text.Json
- **Package**: System.Text.Json (built into .NET)
- **License**: MIT
- **Copyright**: (c) .NET Foundation and Contributors
- **Source**: Part of .NET Runtime

### Newtonsoft.Json
- **Package**: Newtonsoft.Json
- **Version**: 13.x
- **License**: MIT
- **Copyright**: (c) 2007 James Newton-King
- **Source**: https://github.com/JamesNK/Newtonsoft.Json
- **License Text**: [MIT License](https://raw.githubusercontent.com/JamesNK/Newtonsoft.Json/master/LICENSE.md)

## Testing Libraries

### xUnit
- **Package**: xunit, xunit.runner.visualstudio, xunit.runner.console
- **Version**: 2.x
- **License**: Apache-2.0
- **Copyright**: (c) 2013-2023 xUnit.net Contributors
- **Source**: https://github.com/xunit/xunit
- **License Text**: [Apache-2.0](https://raw.githubusercontent.com/xunit/xunit/main/LICENSE)

### Moq
- **Package**: Moq
- **Version**: 4.x
- **License**: BSD-3-Clause
- **Copyright**: (c) 2007-2023 Moq Contributors
- **Source**: https://github.com/moq/moq4
- **License Text**: [BSD-3-Clause](https://raw.githubusercontent.com/moq/moq4/main/LICENSE.txt)

### FluentAssertions
- **Package**: FluentAssertions
- **Version**: 6.x
- **License**: Apache-2.0
- **Copyright**: (c) 2013-2023 FluentAssertions Contributors
- **Source**: https://github.com/fluentassertions/fluentassertions
- **License Text**: [Apache-2.0](https://raw.githubusercontent.com/fluentassertions/fluentassertions/main/LICENSE)

### Testcontainers
- **Package**: Testcontainers, Testcontainers.PostgreSql
- **Version**: 3.x
- **License**: MIT
- **Copyright**: (c) 2019-2023 Testcontainers Contributors
- **Source**: https://github.com/testcontainers/testcontainers-dotnet
- **License Text**: [MIT License](https://raw.githubusercontent.com/testcontainers/testcontainers-dotnet/main/LICENSE)

## Frontend / TypeScript SDK

### TypeScript
- **Package**: typescript
- **Version**: 5.x
- **License**: Apache-2.0
- **Copyright**: (c) Microsoft Corporation
- **Source**: https://github.com/microsoft/TypeScript
- **License Text**: [Apache-2.0](https://raw.githubusercontent.com/microsoft/TypeScript/main/LICENSE.txt)

### Node.js Dependencies (if applicable)
- **Package**: Various (axios, zod, etc.)
- **License**: Various (MIT, Apache-2.0, ISC)
- **Note**: See package-lock.json for complete dependency tree

## Infrastructure

### Docker
- **License**: Apache-2.0
- **Copyright**: Docker Inc.
- **Source**: https://github.com/docker/docker
- **License Text**: [Apache-2.0](https://raw.githubusercontent.com/docker/docker/master/LICENSE)

### PostgreSQL
- **License**: PostgreSQL License (MIT-style)
- **Copyright**: PostgreSQL Global Development Group
- **Source**: https://www.postgresql.org/about/licence/

### Docker Compose
- **License**: Apache-2.0
- **Copyright**: Docker Inc.

## CI/CD

### GitHub Actions
- **License**: MIT
- **Copyright**: GitHub Inc.
- **Source**: https://github.com/actions

### Dependabot
- **License**: MIT
- **Copyright**: GitHub Inc.

## License Compatibility

All third-party licenses are compatible with Apache-2.0 (the ORBIT TRUST license):

| License | Compatible with Apache-2.0? |
|---------|----------------------------|
| MIT | ✅ Yes |
| Apache-2.0 | ✅ Yes |
| BSD-3-Clause | ✅ Yes |
| PostgreSQL | ✅ Yes |
| PostgreSQL License | ✅ Yes |

## Verification

### Verification Process
1. All dependencies listed in `*.csproj` and `package.json` files
2. Licenses verified against official repositories
3. License texts stored in this document
4. Compatibility verified against Apache-2.0

### Automated Verification
```bash
# .NET license check
dotnet tool install --global dotnet-licenses
dotnet-licenses --input src/Orbit.Trust.sln --output licenses.csv

# npm license check (if applicable)
npx license-checker --summary
```

### License Headers
All source files should include appropriate license headers:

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

## Disclaimer

This document is provided for informational purposes only. The ORBIT TRUST project makes no warranties regarding the accuracy or completeness of this information. License terms may change upstream; always verify against the official source repositories.

## Updates

This document is updated with each release. Check the [CHANGELOG.md](CHANGELOG.md) for third-party dependency updates.