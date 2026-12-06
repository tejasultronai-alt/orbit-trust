# Branch Protection Configuration

## Overview

This document describes the branch protection configuration for the ORBIT TRUST repository.

---

## Branch Protection Rules

### Main Branch (`main`)

```yaml
branch_protection:
  branch_name: "main"
  required_status_checks:
    strict: true
    contexts:
      # .NET CI
      - "Build & Test"                    # dotnet-ci: build-and-test
      - "Integration Tests"               # dotnet-ci: integration-tests
      - "CodeQL Analysis"                 # dotnet-ci: codeql-analysis
      - "Docker Build"                    # docker-ci: build-api-image
      
      # Security CI
      - "NuGet Vulnerability Scan"        # security-ci: nuget-vulnerability-scan
      - "CodeQL Analysis"                 # security-ci: codeql-analysis
      - "Dependency Review"               # security-ci: dependency-review
      - "Secret Scanning"                 # security-ci: secret-scanning
      - "License Compliance"              # security-ci: license-compliance
      
    # Enforcement
    enforce_admins: true
    required_approving_review_count: 1
    dismiss_stale_reviews: true
    require_code_owner_reviews: false
    required_linear_history: true
    allow_force_pushes: false
    allow_deletions: false
    allow_auto_merge: false
```

### Required Status Checks Detail

| Check Name | Workflow | Job | Timeout |
|------------|----------|-----|---------|
| Build & Test | dotnet-ci | build-and-test | 30 min |
| Integration Tests | dotnet-ci | integration-tests | 30 min |
| CodeQL Analysis | dotnet-ci | codeql-analysis | 30 min |
| Docker Build | docker-ci | build-api-image | 30 min |
| NuGet Vuln Scan | security-ci | nuget-vulnerability-scan | 15 min |
| CodeQL Analysis | security-ci | codeql-analysis | 30 min |
| Dependency Review | security-ci | dependency-review | 10 min |
| Secret Scanning | security-ci | secret-scanning | 10 min |
| License Compliance | security-ci | license-compliance | 10 min |

### Branch Protection API

```bash
# Enable branch protection via GitHub API
gh api repos/tejasultronai-alt/orbit-trust/branches/main/protection \
  --method PUT \
  --field required_status_checks='{"strict":true,"contexts":["Build & Test","Integration Tests","CodeQL Analysis","Docker Build","NuGet Vulnerability Scan","CodeQL Analysis","Dependency Review","Secret Scanning","License Compliance"]}' \
  --field enforce_admins=true \
  --field required_approving_review_count=1 \
  --field dismiss_stale_reviews=true \
  --field require_code_owner_reviews=false \
  --field required_linear_history=true \
  --field allow_force_pushes=false \
  --field allow_deletions=false \
  --field allow_auto_merge=false
```

---

## Branch Naming Conventions

| Branch Type | Pattern | Protection | Auto-delete |
|-------------|---------|------------|-------------|
| Main | `main` | Full protection | No |
| Release | `release/v*` | Full protection | After merge |
| Feature | `feature/*` | No protection | Auto after merge |
| Fix | `fix/*` | No protection | Auto after merge |
| Hotfix | `hotfix/*` | Full protection | After merge |
| Release Candidate | `rc/*` | Full protection | After release |

---

## Pull Request Requirements

### PR Template

```markdown
<!-- .github/pull_request_template.md -->

## Description
Brief description of changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update
- [ ] Refactoring
- [ ] Dependency update
- [ ] Security fix

## Testing
- [ ] Unit tests pass
- [ ] Integration tests pass (if applicable)
- [ ] Manual testing completed
- [ ] Docker build verified

## Checklist
- [ ] Code follows project style
- [ ] Self-review completed
- [ ] Comments added for complex logic
- [ ] Documentation updated
- [ ] Tests added/updated
- [ ] No breaking changes (or documented)
- [ ] Security considerations addressed

## Related Issues
Closes #XXX
```

### PR Requirements

| Requirement | Enforcement |
|-------------|-------------|
| Description required | Template |
| Base branch | `main` only |
| Target branch | `main` only |
| Required reviews | 1 approval |
| Stale review dismissal | Enabled |
| Required status checks | All (strict) |
| Linear history | Required |
| Auto-merge | Disabled |

---

## Merge Strategies

### Allowed Merge Methods

| Method | Enabled | When to Use |
|--------|---------|-------------|
| Squash and merge | ✅ | Default for features/fixes |
| Rebase and merge | ✅ | Linear history preferred |
| Merge commit | ❌ | Not allowed |

### Auto-merge

- **Disabled** by default
- Can be enabled per-PR by maintainers
- Requires all status checks to pass

---

## Release Branch Workflow

### Release Branch Creation

```bash
# Create release branch
git checkout -b release/v1.0.0 main
git push origin release/v1.0.0

# Create PR for release branch
gh pr create --base main --head release/v1.0.0 \
  --title "Release v1.0.0" \
  --body "Release v1.0.0"
```

### Release Branch Protection

```yaml
branch_protection:
  pattern: "release/v*"
  required_status_checks:
    strict: true
    contexts: [all CI checks]
  enforce_admins: true
  required_approving_review_count: 2  # Two approvals for releases
  dismiss_stale_reviews: true
  required_linear_history: true
  allow_force_pushes: false
  allow_deletions: false
```

---

## Release Tag Protection

```yaml
tag_protection:
  pattern: "v*"
  # Tags are immutable once pushed
  # Only maintainers can create tags
  # Tag signing required
```

---

## Emergency Hotfix Process

### Hotfix Branch

```bash
# Create hotfix from tag
git checkout -b hotfix/v1.0.1 v1.0.0
# Make fix
git commit -am "Fix critical issue"
git push origin hotfix/v1.0.1

# PR to main
gh pr create --base main --head hotfix/v1.0.1

# After merge, tag release
git tag -s v1.0.1 -m "Hotfix v1.0.1"
git push origin v1.0.1
```

### Hotfix Branch Protection

```yaml
branch_protection:
  pattern: "hotfix/*"
  required_status_checks:
    strict: true
    contexts: [all CI checks]
  enforce_admins: true
  required_approving_review_count: 2  # Two approvals for hotfixes
  dismiss_stale_reviews: true
  required_linear_history: true
```

---

## GitHub CLI Commands

### Configure Branch Protection

```bash
# Main branch
gh api repos/tejasultronai-alt/orbit-trust/branches/main/protection \
  --method PUT \
  --input - <<'EOF'
{
  "required_status_checks": {
    "strict": true,
    "contexts": [
      "Build & Test",
      "Integration Tests",
      "CodeQL Analysis",
      "Docker Build",
      "NuGet Vulnerability Scan",
      "CodeQL Analysis",
      "Dependency Review",
      "Secret Scanning",
      "License Compliance"
    ]
  },
  "enforce_admins": true,
  "required_approving_review_count": 1,
  "dismiss_stale_reviews": true,
  "require_code_owner_reviews": false,
  "required_linear_history": true,
  "allow_force_pushes": false,
  "allow_deletions": false,
  "allow_auto_merge": false
}
EOF
```

### Release Branch Protection

```bash
gh api repos/tejasultronai-alt/orbit-trust/branches/release/v1.0.0/protection \
  --method PUT \
  --input - <<'EOF'
{
  "required_status_checks": {
    "strict": true,
    "contexts": ["Build & Test", "Integration Tests", "CodeQL Analysis", "Docker Build", "NuGet Vulnerability Scan", "CodeQL Analysis", "Dependency Review", "Secret Scanning", "License Compliance"]
  },
  "enforce_admins": true,
  "required_approving_review_count": 2,
  "dismiss_stale_reviews": true,
  "required_linear_history": true,
  "allow_force_pushes": false,
  "allow_deletions": false,
  "allow_auto_merge": false
}
EOF
```

### Hotfix Branch Protection

```bash
gh api repos/tejasultronai-alt/orbit-trust/branches/hotfix/v1.0.1/protection \
  --method PUT \
  --input - <<'EOF'
{
  "required_status_checks": {
    "strict": true,
    "contexts": ["Build & Test", "Integration Tests", "CodeQL Analysis", "Docker Build", "NuGet Vulnerability Scan", "CodeQL Analysis", "Dependency Review", "Secret Scanning", "License Compliance"]
  },
  "enforce_admins": true,
  "required_approving_review_count": 2,
  "dismiss_stale_reviews": true,
  "required_linear_history": true,
  "allow_force_pushes": false,
  "allow_deletions": false
}
EOF
```

---

## Verification Commands

### Check Branch Protection

```bash
# Check main branch protection
gh api repos/tejasultronai-alt/orbit-trust/branches/main/protection

# Check release branch protection
gh api repos/tejasultronai-alt/orbit-trust/branches/release/v1.0.0/protection

# List all protected branches
gh api repos/tejasultronai-alt/orbit-trust/branches --jq '.[] | select(.protection.enabled == true) | .name'
```

### Verify Status Checks

```bash
# Check required status checks for a PR
gh pr checks 123 --json name,conclusion

# Check required contexts for branch
gh api repos/tejasultronai-alt/orbit-trust/branches/main/protection --jq '.required_status_checks.contexts[]'
```

---

## Emergency Override

### Break Glass Procedure

In case of emergency requiring direct push to main:

1. **Authorization**: Two maintainers must approve
2. **Documentation**: Create incident issue
2. **Temporary disable**: `gh api repos/tejasultronai-alt/orbit-trust/branches/main/protection --method DELETE`
3. **Push fix**: `git push origin main`
4. **Re-enable**: Re-apply protection
5. **Document**: Update incident log

```bash
# Emergency disable (use sparingly)
gh api repos/tejasultronai-alt/orbit-trust/branches/main/protection --method DELETE

# Emergency re-enable
gh api repos/tejasultronai-alt/orbit-trust/branches/main/protection --method PUT --input - <<'EOF'
{
  "required_status_checks": {"strict": true, "contexts": [...]},
  "enforce_admins": true,
  "required_approving_review_count": 1,
  "dismiss_stale_reviews": true,
  "required_linear_history": true,
  "allow_force_pushes": false,
  "allow_deletions": false
}
EOF
```

---

## Audit Trail

### Required Documentation

| Event | Documentation |
|-------|---------------|
| Protection change | Issue with rationale |
| Emergency override | Incident report |
| Protection bypass | Audit log entry |
| Reviewer exception | Written justification |

### Audit Log Query

```bash
# View protection changes
gh api repos/tejasultronai-alt/orbit-trust/audit-log --jq '.[] | select(.action | contains("branch_protection")) | {action, actor, timestamp, details}'
```

---

## Compliance

### Required for Compliance

- ✅ All changes to `main` require PR
- ✅ All changes require status checks
- ✅ All changes require review
- ✅ Linear history enforced
- ✅ Admins not exempt
- ✅ Force push disabled
- ✅ Deletion disabled
- ✅ Auto-merge disabled

### Audit Frequency

| Check | Frequency |
|-------|-----------|
| Branch protection config | Monthly |
| Status check relevance | Quarterly |
| Emergency override log | Per incident |
| Reviewer assignments | Quarterly |
