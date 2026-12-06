# Support

## Getting Help

### Documentation
- **Documentation**: [docs/](docs/) - Comprehensive guides and references
- **API Reference**: [Swagger UI](https://api.orbit-trust.local/swagger) (when running)
- **FAQ**: [docs/FAQ.md](docs/FAQ.md) (if available)

### Community Support
- **GitHub Discussions**: [GitHub Discussions](https://github.com/tejasultronai-alt/orbit-trust/discussions) - Questions, ideas, general discussion
- **GitHub Issues**: [GitHub Issues](https://github.com/tejasultronai-alt/orbit-trust/issues) - Bug reports, feature requests

### Professional Support
- **Email**: support@orbit-trust.example.com
- **Response Time**: 2 business days (best effort)
- **Scope**: Installation, configuration, troubleshooting

## Self-Help Resources

### Getting Started
1. Read the [README](README.md)
2. Follow [Quick Start](README.md#quick-start)
3. Review [Architecture](README.md#architecture)
5. Try the [SDK Verification](docs/sdk/SDK_VERIFICATION.md)

### Common Issues

| Issue | Solution |
|-------|----------|
| Build fails | Ensure .NET 10 SDK installed |
| Database connection fails | Check connection string, PostgreSQL running |
| Migration fails | Check database permissions, run `dotnet ef database update` |
| 401 Unauthorized | Check client credentials, token expiry |
| 403 Forbidden | Check organization context, permissions |
| 429 Rate Limited | Implement exponential backoff |

### Debugging Tips
- Enable debug logging: `Logging__LogLevel__Default=Debug`
- Check audit logs for request tracing
- Use correlation IDs for request tracing
- Verify database migrations: `dotnet ef migrations list`

## Feature Requests

We welcome feature requests! Please:
1. Search existing [issues](https://github.com/tejasultronai-alt/orbit-trust/issues) first
2. Create a new issue with the "feature" label
3. Describe the use case and expected behavior
5. Consider contributing the feature yourself

## Bug Reports

Please include:
1. **Steps to reproduce** - Minimal reproduction steps
2. **Expected behavior** - What should happen
3. **Actual behavior** - What actually happens
3. **Environment** - OS, .NET version, PostgreSQL version
4. **Logs** - Relevant logs (sanitize sensitive data)
4. **Reproduction** - Minimal code sample if possible

Use the [bug report template](.github/ISSUE_TEMPLATE/bug_report.md).

## Security Issues

**Do not open public issues for security vulnerabilities.**

Report to: security@orbit-trust.example.com

See [SECURITY.md](SECURITY.md) for details.

## Community Guidelines

- Be respectful and inclusive
- Search before posting
- Provide context and details
- Follow [Code of Conduct](CODE_OF_CONDUCT.md)

## Response Times

| Channel | Response Time |
|---------|---------------|
| Security Email | 48 hours |
| GitHub Issues | Best effort (community) |
| GitHub Discussions | Best effort (community) |
| Professional Support | 2 business days |

## No Guarantee

ORBIT TRUST is an open source project maintained by volunteers. Support is provided on a best-effort basis with no SLA or guarantee. For production use with SLA requirements, consider professional support options.

## Feedback

We value your feedback! Share your experience:
- [GitHub Discussions](https://github.com/tejasultronai-alt/orbit-trust/discussions)
- [GitHub Issues](https://github.com/tejasultronai-alt/orbit-trust/issues)
- Email: feedback@orbit-trust.example.com
