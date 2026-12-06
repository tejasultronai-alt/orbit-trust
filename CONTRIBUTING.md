# Contributing to ORBIT TRUST

Thank you for your interest in contributing to ORBIT TRUST! This document provides guidelines for contributing to the project.

## Ways to Contribute

1. **Code Contributions** - Bug fixes, new features, performance improvements
2. **Documentation** - Fixes, improvements, translations
3. **Compliance Packs** - New jurisdiction packs (see [Building Custom Compliance Packs](docs/compliance/BUILDING_CUSTOM_COMPLIANCE_PACKS.md))
3. **Testing** - Unit tests, integration tests, security tests
4. **Security** - Vulnerability reports (see [SECURITY.md](SECURITY.md))
5. **Legal Review** - Compliance pack legal accuracy review

## Getting Started

### Prerequisites
- .NET 10 SDK
- PostgreSQL 15+
- Git

### Development Setup

```bash
# Fork and clone
git clone https://github.com/tejasultronai-alt/orbit-trust.git
cd orbit-trust

# Build
dotnet build src/Orbit.Trust.sln

# Run tests
dotnet test

# Run API locally
cd src/backend/src/Orbit.Trust.Api
dotnet run
```

## Contribution Process

### 1. Find or Create an Issue
- Check existing [issues](https://github.com/tejasultronai-alt/orbit-trust/issues)
- Create new issue if needed with clear description

### 2. Fork and Branch
```bash
git checkout -b feature/your-feature-name
# or
git checkout -b fix/your-bug-fix
```

### 3. Make Changes
- Follow coding standards (see below)
- Add tests for new functionality
- Update documentation if needed

### 4. Commit
```bash
git add .
git commit -m "feat: add amazing feature

- Detail 1
- Detail 2

Closes #123"
```

### 5. Push and PR
```bash
git push origin feature/your-feature-name
# Open Pull Request on GitHub
```

## Coding Standards

### C# (.NET)
- Follow [.NET Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use `var` when type is obvious
- Prefer `async`/`await` over `.Result`/`.Wait()`
- Use `null` checks with `?` and `??`
- Prefer immutable types (`record`, `readonly`)
- XML documentation for public APIs

### TypeScript
- Follow [TypeScript Style Guide](https://google.github.io/styleguide/tsguide.html)
- Strict mode enabled
- Prefer `interface` over `type` for object shapes
- Use `const` by default, `let` only when needed

### SQL / Migrations
- Use EF Core migrations (additive only)
- No breaking changes to existing columns
- Index foreign keys
- Use snake_case for table/column names

### Git Commits
Follow [Conventional Commits](https://www.conventionalcommits.org/):

```
<type>[optional scope]: <description>

[optional body]

[optional footer(s)]
```

Types:
- `feat` - New feature
- `fix` - Bug fix
- `docs` - Documentation only
- `style` - Formatting, no code change
- `refactor` - Code restructuring
- `perf` - Performance improvement
- `test` - Adding tests
- `chore` - Maintenance
- `security` - Security fix
- `legal` - Legal/compliance update

Examples:
```
feat(consent): add granular consent withdrawal API

- Add ConsentLedgerService.RecordWithdrawalAsync
- Add ConsentLedgerController.WithdrawConsent endpoint
- Add withdrawal audit trail

Closes #456
```

```
fix(security): fix SQL injection vulnerability in query

- Use parameterized queries in ConsentRecordRepository
- Add integration test for SQL injection prevention

Fixes #789
Security: CVE-2026-XXXXX
```

## Testing Requirements

### Unit Tests
- Place in `tests/unit/`
- Name: `ClassNameTests.cs`
- Use xUnit, Moq, FluentAssertions
- Target: >80% coverage for new code

### Integration Tests
- Place in `tests/integration/`
- Use real PostgreSQL (Testcontainers or local)
- Test full request/response cycles
- Test multi-org isolation

### Security Tests
- Place in `tests/security/`
- Test authentication/authorization boundaries
- Test cross-org isolation
- Test injection prevention
- Test rate limiting

## Compliance Pack Contributions

See [Building Custom Compliance Packs](docs/compliance/BUILDING_CUSTOM_COMPLIANCE_PACKS.md) for detailed guide.

### Requirements for New Packs
1. Official legal sources only (government gazette, legislative database)
3. Verified source URLs (must return 200 OK)
4. No legal interpretations - only software capability mappings
5. No claim of government certification
6. Apache 2.0 license for code, CC-BY-4.0 for documentation
6. Must include disclaimer
7. Legal review by qualified counsel (documented)

## Code Review Process

### Reviewer Checklist
- [ ] Code follows style guidelines
- [ ] Tests added and passing
- [ ] Documentation updated
- [ ] No breaking changes (unless major version)
- [ ] Security considerations addressed
- [ ] Multi-org isolation verified
- [ ] Legal/compliance changes reviewed by qualified person
- [ ] Breaking changes documented in CHANGELOG

### Approval Process
- 1 approval required for minor changes
- 2 approvals required for:
  - Security changes
  - Legal/compliance changes
  - Breaking changes
  - New compliance packs

## Reporting Security Issues

See [SECURITY.md](SECURITY.md) for responsible disclosure process.

## Code of Conduct

See [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).

## Questions?

- Open a [Discussion](https://github.com/tejasultronai-alt/orbit-trust/discussions)
- Check [FAQ](docs/FAQ.md) if available
- Review existing [PRs](https://github.com/tejasultronai-alt/orbit-trust/pulls)

Thank you for contributing to ORBIT TRUST!
