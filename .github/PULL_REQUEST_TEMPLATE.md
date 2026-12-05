## Pull Request Template

### Description

<!-- Provide a clear and concise description of the changes -->

### Type of Change

<!-- Mark the relevant option with an `x` -->

- [ ] Bug fix (non-breaking change that fixes an issue)
- [ ] New feature (non-breaking change that adds functionality)
- [ ] Breaking change (fix or feature that would cause existing functionality to not work as expected)
- [ ] Documentation update
- [ ] Compliance pack (new jurisdiction or regulation)
- [ ] Security fix
- [ ] Performance improvement
- [ ] Refactoring / Code quality
- [ ] Test addition / improvement
- [ ] CI/CD / Build / Deployment
- [ ] Dependency update

### Related Issues

<!-- Link related issues using keywords like "Fixes #123", "Closes #456", "Relates to #789" -->

Fixes #
Closes #
Relates to #

### Changes Made

<!-- List the key changes in this PR -->

- 
- 
- 

### Testing

<!-- Describe how you tested these changes -->

#### Test Environment
- [ ] Local development (Docker Compose)
- [ ] Unit tests pass (`dotnet test tests/unit`)
- [ ] Integration tests pass (`dotnet test tests/integration`)
- [ ] SDK tests pass (`dotnet test tests/SdkTests`)
- [ ] Manual API testing performed
- [ ] SamplePrivacyApp verified (`cd examples/SamplePrivacyApp && dotnet run`)

#### Test Cases
| Scenario | Test Method | Result |
|----------|-------------|--------|
|  |  |  |
|  |  |  |

### Compliance Impact

<!-- If this PR affects compliance, privacy, or security -->

- [ ] No compliance impact
- [ ] Adds/updates compliance pack (specify: )
- [ ] Changes consent handling
- [ ] Changes data principal rights handling
- [ ] Changes audit logging
- [ ] Changes data retention
- [ ] Requires legal review

### Security Considerations

<!-- Address security implications -->

- [ ] No security impact
- [ ] Input validation added/updated
- [ ] Authentication/Authorization changes
- [ ] Cryptography changes
- [ ] Secrets management changes
- [ ] Dependency vulnerability fixes
- [ ] Security headers updated

### Breaking Changes

<!-- List any breaking changes and migration path -->

| Component | Change | Migration Path |
|-----------|--------|----------------|
|  |  |  |

### Checklist

<!-- Mark completed items with `x` -->

#### Code Quality
- [ ] Code follows project style (run `dotnet format`)
- [ ] No new compiler warnings (or documented acceptances)
- [ ] Self-review completed
- [ ] Comments added for complex logic
- [ ] No hardcoded secrets or credentials

#### Testing
- [ ] Unit tests added/updated for new functionality
- [ ] Integration tests added/updated for API changes
- [ ] All existing tests pass
- [ ] Test coverage maintained or improved

#### Documentation
- [ ] README updated (if user-facing changes)
- [ ] API documentation updated (if endpoint changes)
- [ ] CHANGELOG.md updated (see format below)
- [ ] Architecture docs updated (if structural changes)
- [ ] Compliance docs updated (if compliance changes)

#### Dependencies
- [ ] No unnecessary new dependencies
- [ ] Dependencies are licensed compatibly (Apache-2.0, MIT, BSD)
- [ ] No vulnerable dependencies introduced
- [ ] `dotnet list package --vulnerable` passes

#### Compliance
- [ ] No personal data in code/commits
- [ ] No production secrets in code/commits
- [ ] Tenant isolation preserved (OrganizationId on all entities)
- [ ] Global query filters maintained

### CHANGELOG Entry

<!-- Add entry for CHANGELOG.md under appropriate section -->

```markdown
## [Unreleased]

### Added
- 

### Changed
- 

### Fixed
- 

### Security
- 
```

### Screenshots / Logs

<!-- Add screenshots, API responses, or logs if helpful -->

### Additional Notes

<!-- Any additional information for reviewers -->

---

### Reviewer Guidelines

- [ ] Code compiles and tests pass
- [ ] Changes align with project architecture
- [ ] No security regressions
- [ ] Documentation is accurate
- [ ] CHANGELOG entry is appropriate
- [ ] Compliance requirements met
- [ ] Performance impact considered