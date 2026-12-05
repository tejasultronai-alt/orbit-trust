# ORBIT TRUST — OAuth Client Management

## Overview

This document describes the management of OAuth 2.0 client credentials for service-to-service authentication in the ORBIT TRUST ecosystem.

## Client Registration

### ORBIT INSTA Service Client

The primary service client is the ORBIT INSTA integration:

| Property | Value |
|----------|-------|
| Client ID | `orbit-insta-service` |
| Grant Type | `client_credentials` |
| Token Endpoint | `/connect/token` |
| Scopes | `consents.read`, `consents.write`, `privacy.read`, `privacy.write` |

### Registration Process

Clients are registered via OpenIddict's `IOpenIddictApplicationManager` during application startup:

```csharp
var manager = serviceProvider.GetRequiredService<OpenIddict.Abstractions.IOpenIddictApplicationManager>();
var existingClient = await manager.FindByClientIdAsync("orbit-insta-service", CancellationToken.None);

if (existingClient == null)
{
    var descriptor = new OpenIddictApplicationDescriptor
    {
        ClientId = "orbit-insta-service",
        ClientSecret = GenerateSecureSecret(), // Or load from secure config
        DisplayName = "ORBIT INSTA Service",
        Permissions =
        {
            OpenIddictConstants.Permissions.Endpoints.Token,
            OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
            OpenIddictConstants.Permissions.Prefixes.Scope + "consents.read",
            OpenIddictConstants.Permissions.Prefixes.Scope + "consents.write",
            OpenIddictConstants.Permissions.Prefixes.Scope + "privacy.read",
            OpenIddictConstants.Permissions.Prefixes.Scope + "privacy.write"
        }
    };
    await manager.CreateAsync(descriptor, CancellationToken.None);
}
```

## Credential Security

### Secret Generation

- **Length**: 32 bytes (256 bits)
- **Encoding**: Base64 URL-safe
- **Entropy**: Cryptographically secure random (RandomNumberGenerator)

```csharp
static string GenerateSecureSecret()
{
    using var rng = RandomNumberGenerator.Create();
    var bytes = new byte[32];
    rng.GetBytes(bytes);
    return Convert.ToBase64String(bytes);
}
```

### Secret Storage

| Environment | Storage Method |
|-------------|----------------|
| Development | Generated at startup, logged to console |
| Staging | Kubernetes Secret / Docker Secret |
| Production | HashiCorp Vault / Azure Key Vault / AWS Secrets Manager |

**Never:**
- Commit secrets to source control
- Include secrets in Docker images
- Log secrets in production
- Expose secrets in frontend assets

### Secret Hashing

OpenIddict automatically hashes client secrets using PBKDF2 with SHA-256. The raw secret is never stored.

```csharp
// OpenIddict handles this automatically when you set ClientSecret on the descriptor
descriptor.ClientSecret = "raw-secret"; // OpenIddict hashes this before storage
```

## Credential Rotation

### Rotation Schedule

| Credential | Rotation Frequency |
|------------|-------------------|
| Client Secrets | 180 days |
| Signing Certificates | 90 days |
| Encryption Certificates | 90 days |

### Rotation Procedure

1. **Generate new secret**
2. **Update in OpenIddict** via Application Manager
3. **Update in client configuration** (ORBIT INSTA) via secure channel
4. **Verify** new credentials work
5. **Wait** for old tokens to expire (max 2 hours)

```csharp
// Rotate client secret
var client = await manager.FindByClientIdAsync("orbit-insta-service");
var newSecret = GenerateSecureSecret();

await manager.UpdateAsync(new OpenIddictApplicationDescriptor
{
    Id = client.Id,
    ClientId = client.ClientId,
    ClientSecret = newSecret,
    DisplayName = client.DisplayName,
    Permissions = client.Permissions
});
```

### Zero-Downtime Rotation

During rotation, both old and new secrets are valid for a brief period:

1. Add new secret to client configuration (dual-secret support)
2. Update OpenIddict with new secret
3. Deploy updated client configuration
5. Remove old secret after token expiry window

## Client Revocation

To disable a client:

```csharp
await manager.DeleteAsync(client.Id, CancellationToken.None);
```

Or update the client to be inactive:

```csharp
await manager.UpdateAsync(new OpenIddictApplicationDescriptor
{
    Id = client.Id,
    ClientId = client.ClientId,
    DisplayName = client.DisplayName,
    Permissions = client.Permissions
    // Note: OpenIddict uses custom properties for enabled/disabled state
});
```

## Client Permissions

| Permission | Description |
|------------|-------------|
| `Endpoints.Token` | Access to `/connect/token` |
| `GrantTypes.ClientCredentials` | Use client credentials flow |
| `Scopes.consents.read` | Read consent records |
| `Scopes.consents.write` | Create/withdraw consent records |
| `Scopes.privacy.read` | Read privacy requests |
| `Scopes.privacy.write` | Submit privacy requests |

## Audit Requirements

All client management operations must be logged:

| Event | Logged Fields |
|-------|---------------|
| Client created | ClientId, DisplayName, Permissions, CreatedBy, Timestamp |
| Secret rotated | ClientId, RotatedBy, Timestamp, OldSecretHash (last 4 chars) |
| Client revoked | ClientId, RevokedBy, Reason, Timestamp |
| Permissions changed | ClientId, OldPermissions, NewPermissions, ChangedBy, Timestamp |

## Environment-Specific Configuration

### Development

- Auto-generated secret at startup
- Logged to console for debugging
- No persistent storage

### Staging

- Stored in Kubernetes Secret
- Injected via environment variable at container startup
- Rotated via CI/CD pipeline

### Production

- Stored in HashiCorp Vault / Azure Key Vault
- Injected via CSI driver or init container
- Rotated via automated pipeline with approval gates
- Audit trail in immutable storage

## Security Checklist

- [ ] Secrets never committed to Git
- [ ] Secrets never in Docker images
- [ ] Secrets never in frontend bundles
- [ ] Secrets never in logs (production)
- [ ] Rotation schedule documented
- [ ] Rotation procedure tested
- [ ] Audit logging implemented
- [ ] Access to secrets restricted (least privilege)
- [ ] Emergency revocation procedure documented
- [ ] Client permissions follow least privilege