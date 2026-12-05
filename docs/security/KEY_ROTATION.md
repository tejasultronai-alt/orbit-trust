# ORBIT TRUST — Key Rotation Procedures

## Overview

This document describes the procedures for rotating cryptographic keys used by the ORBIT TRUST OpenIddict authorization server.

## Key Types

| Key Type | Purpose | Rotation Frequency |
|----------|---------|-------------------|
| Signing Key (RS256) | Signs JWT access tokens | 90 days |
| Encryption Key | Encrypts tokens and sensitive data | 90 days |
| Client Secrets | Service-to-service authentication | 180 days |
| Certificate Password | Protects PFX certificate files | 180 days |

## Development Environment

In development, ephemeral keys are generated automatically by OpenIddict on each startup. No rotation procedures are needed.

```csharp
// Program.cs - Development configuration
if (builder.Environment.IsDevelopment())
{
    options.AddDevelopmentEncryptionCertificate()
        .AddDevelopmentSigningCertificate();
}
```

## Production Environment

In production, certificates are loaded from secure storage:

```csharp
// Program.cs - Production configuration
var certPath = builder.Configuration["OPENIDDICT_SIGNING_CERT_PATH"] ?? "/app/certs/signing.pfx";
var encCertPath = builder.Configuration["OPENIDDICT_ENCRYPTION_CERT_PATH"] ?? "/app/certs/encryption.pfx";
var certPassword = File.Exists("/run/secrets/openiddict_cert_password") 
    ? File.ReadAllText("/run/secrets/openiddict_cert_password").Trim() 
    : Environment.GetEnvironmentVariable("OPENIDDICT_CERT_PASSWORD");
```

### Certificate Storage

Production certificates are stored as PFX files in a secure volume mounted at `/app/certs/`:
- `/app/certs/signing.pfx` - RS256 signing certificate
- `/app/certs/encryption.pfx` - Encryption certificate

The certificate password is provided via Docker secret at `/run/secrets/openiddict_cert_password`.

## Key Rotation Procedure

### 1. Generate New Certificates

```bash
# Generate new signing certificate (RSA 2048, 1 year validity)
openssl req -x509 -newkey rsa:2048 -keyout signing.key -out signing.crt -days 365 -nodes -subj "/CN=orbit-trust-signing"

# Generate new encryption certificate (RSA 2048, 1 year validity)  
openssl req -x509 -newkey rsa:2048 -keyout encryption.key -out encryption.crt -days 365 -nodes -subj "/CN=orbit-trust-encryption"

# Convert to PFX format
openssl pkcs12 -export -out signing.pfx -inkey signing.key -in signing.crt -passout pass:<secure-password>
openssl pkcs12 -export -out encryption.pfx -inkey encryption.key -in encryption.crt -passout pass:<secure-password>
```

### 2. Deploy New Certificates

1. Store new PFX files in secure location (Azure Key Vault, HashiCorp Vault, AWS Secrets Manager)
2. Update Docker secret with new password
3. Mount new certificates to `/app/certs/` in all API containers
4. Perform rolling restart of API containers to pick up new certificates

### 3. Overlap Period (Key Validation During Rotation)

During rotation, both old and new keys must be valid for token validation:

```csharp
// OpenIddict automatically validates tokens against all registered signing keys
// To support key rotation, register multiple signing certificates:
options.AddSigningCertificate(newSigningCertificate);
options.AddSigningCertificate(oldSigningCertificate); // Keep old for validation during overlap
```

**Overlap Period: 24-48 hours** — During this period, tokens signed with either key are accepted.

### 4. Client Secret Rotation

Service client secrets are rotated via the OpenIddict Application Manager:

```csharp
// Rotate client secret
var client = await manager.FindByClientIdAsync("orbit-insta-service");
var newSecret = GenerateSecureSecret();

await manager.UpdateAsync(new OpenIddictApplicationDescriptor
{
    Id = client.Id,
    ClientId = client.ClientId,
    ClientSecret = newSecret, // OpenIddict will hash automatically
    DisplayName = client.DisplayName,
    Permissions = client.Permissions
});
```

**Rotation Steps:**
1. Generate new secret
2. Update client in OpenIddict store
3. Update secret in ORBIT INSTA configuration (secure channel)
4. Verify ORBIT INSTA can obtain new token
5. Wait for old tokens to expire (max 2 hours)

### 5. Certificate Expiry Monitoring

Monitor certificate expiry using:
- OpenIddict logs (logs certificate loading)
- Kubernetes cert-manager or similar for automated renewal
- Alerting at 30 days before expiry

```bash
# Check certificate expiry
openssl x509 -in /app/certs/signing.crt -text -noout | grep "Not After"
openssl x509 -in /app/certs/encryption.crt -text -noout | grep "Not After"
```

## Recovery Procedures

### Lost Signing Key

1. Generate new signing certificate
2. Deploy to all instances
3. All existing tokens become invalid (max 2 hour disruption)
4. Clients must re-authenticate

### Lost Encryption Key

1. Generate new encryption certificate
2. Deploy to all instances
3. Previously encrypted data cannot be decrypted
4. Re-encrypt sensitive data if needed

### Compromised Key

1. Immediately revoke compromised certificate
2. Generate and deploy new certificates
3. Rotate all client secrets
4. Force all clients to re-authenticate
5. Audit access logs for unauthorized token usage

## Automation

For production deployments, use automated key management:
- **cert-manager** (Kubernetes) for certificate lifecycle
- **HashiCorp Vault** for secret storage and rotation
- **Azure Key Vault** / **AWS Secrets Manager** for cloud deployments
- **GitOps** for certificate deployment via ArgoCD/Flux

## Emergency Contacts

| Role | Contact | Responsibility |
|------|---------|----------------|
| Security Lead | security@orbit.example.com | Approve emergency rotations |
| DevOps Lead | devops@orbit.example.com | Execute rotation procedures |
| Architecture | arch@orbit.example.com | Approve key algorithm changes |

## Audit Trail

All key rotation events must be logged:
- Certificate generation timestamp
- Deployment timestamp
- Rotation reason (scheduled / emergency / compromise)
- Personnel involved
- Validation results

Store audit logs in immutable storage (append-only database, CloudTrail, etc.).