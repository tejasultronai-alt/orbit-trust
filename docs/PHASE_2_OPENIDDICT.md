# ORBIT TRUST — Phase 2: OpenIddict OAuth 2.0 Completion

## Goal
Complete the OAuth 2.0 authorization server implementation using OpenIddict 4.0.0, persisting all application/scope/authorization/token records in PostgreSQL, and enabling service-to-server authentication for ORBIT INSTA integration.

## Current State
- `services.AddOpenIddict()` only — minimal registration
- No core, server, or validation services configured
- No EF Core store integration
- No PostgreSQL-specific configuration
- No token endpoints
- No client management

## Required Capabilities

### 1. OpenIddict Core Configuration
```csharp
services.AddOpenIddict()
    .UseEntityFrameworkCore<OrbitTrustDbContext>()
    .UsePostgreSQL()
    .AddCore(options =>
    {
        options.UseAspNetCore()
            .EnablePasswordFlow()
            .EnableRefreshTokenFlow()
            .EnableExchangeCodeFlow();
    });
```

### 2. OpenIddict Server Configuration
```csharp
.AddServer(options =>
{
    // Set the authorization server's endpoints.
    options.SetAuthorizationEndpointUris("/connect/authorize")
        .SetTokenEndpointUris("/connect/token")
        .SetUserinfoEndpointUris("/connect/userinfo")
        .SetEndSessionEndpointUris("/connect/logout");

    // Define the default policy.
    options.SetDefaultPolicy(OpenIddictConstants.Policies.Default);

    // Register the ASP.NET Core authentication handler.
    options.RegisterApplicationParts();

    // Configure token production.
    options.SetAccessTokenLifespan(TimeSpan.FromHours(2));
    options.SetRefreshTokenLifespan(TimeSpan.FromDays(30));
    options.SetIntrospectionLifespan(TimeSpan.FromHours(1));

    // Allow client credentials for the password flow.
    options.AllowPasswordFlow();
    options.AllowRefreshTokenFlow();
    options.AllowClientCredentialsFlow();

    // Allow explicit flow.
    options.AllowExplicitFlow();

    // Configure endpoints.
    options.UseAspNetCore()
        .AcceptAnonymousClients()
        .EnableAuthorizationEndpointPolling()
        .SetAuthorizationEndpointPath("/connect/authorize")
        .SetTokenEndpointPath("/connect/token")
        .SetUserinfoEndpointPath("/connect/userinfo")
        .SetLogoutEndpointPath("/connect/logout");
});
```

### 3. OpenIddict Validation Configuration
```csharp
.AddValidation(options =>
{
    options.UseAspNetCore();

    options.SetIsRevocationValidator(async (context, cancellationToken) =>
    {
        var dbContext = context.GetDbContext<OrbitTrustDbContext>();
        var result = await dbContext.RevokedTokens
            .FindAsync(new object[] { context.Token }, cancellationToken);

        if (result != null) { context.Rejected(); }
    });

    options.SetResourceValidator(async (context, cancellationToken) =>
    {
        var dbContext = context.GetDbContext<OrbitTrustDbContext>();
        var result = await dbContext.AccessTokens
            .FindAsync(new object[] { context.Request }, cancellationToken);

        if (result == null) { context.Rejected("The access token is invalid or has expired."); }
    });
});
```

### 4. PostgreSQL Store Registration
```csharp
services.AddOpenIddictStores<OrbitTrustDbContext>();
// OR more explicitly:
services.AddEfcoreStores<OrbitTrustDbContext>();
```

### 5. Client Registration and Persistence
Persist OpenIddict application, scope, authorization and token records in the existing `OrbitTrustDbContext`.

```csharp
// Add the OpenIddict Db context used by the different stores.
services.AddDbContext<OpenIddictDbContext<OrbitTrustDbContext>>(...);
```

*Note: Can use the existing OrbitTrustDbContext if architecturally appropriate, avoiding a second database.*

### 5. Client Credentials Verification
```csharp
// In the resource validator or custom validator:
options.SetCustomDispatcher("token", async (context, cancellationToken) =>
{
    var dbContext = context.GetDbContext<OrbitTrustDbContext>();
    
    // Look up the client by its ID.
    var client = await dbContext.FindClientAsync(...);
    
    // Validate the client secret.
    if (client == null || client.ClientSecret != context.ClientSecret)
    {
        context.Rejected("Invalid client credentials.");
    }
});
```

### 6. Scope Registration
```csharp
options.AddScopes("api1", "api2", "custom_scope");
```

### 7. Access Token Issuance and Validation
- Token endpoint at `/connect/token`
- Standard OAuth 2.0 flows: Password, Client Credentials, Refresh
- Token expiration configured via `SetAccessTokenLifespan`
- Issuer validation: `options.SetIssuer(...)`
- Audience validation: `options.SetAudience(...)`

### 8. Discovery and JWKS Endpoints
- Automatic exposure at `/connect/.well-known/openid-configuration`
- JWKS at `/connect/jwks` (configure via options)

### 9. Service Identity for ORBIT INSTA
Configure a dedicated service identity:
```csharp
// Register a persistent client for ORBIT INSTA server-to-server authentication
services.AddOpenIddict()
    .AddServer(...)
    .AddValidation(...)
    .AddEfcoreStores<OrbitTrustDbContext>();

// In the ORBIT INSTA adapter:
// Use client credentials authentication (never PKCE for server-to-server)
var token = await httpClient.PostAsync("/connect/token", formData);
```

### 10. HTTPS Transport Security
- Keep HTTPS enabled in production
- Do NOT disable TLS requirements to work around reverse proxy misconfiguration
- Configure proper reverse proxy (Cloudflare, IIS, Kestrel) before disabling TLS

## Required OAuth Tests (Verify Before Production)

| Test | Expected Result |
|------|----------------|
| Valid client gets an access token | 200 OK with Bearer token |
| Invalid client is rejected | 400 Bad Request |
| Incorrect client secret is rejected | 400 Bad Request |
| Expired access token is rejected | 401 Unauthorized |
| Incorrect issuer is rejected | 401 Unauthorized |
| Unauthorized scope is rejected | 403 Forbidden |
| Disabled client cannot obtain new tokens | 400/401 |
| Protected API rejects unauthenticated requests | 401 Unauthorized |
| Protected API accepts valid authorized requests | 200 OK with valid token |

## ORBIT INSTA Service-to-Server Authentication

The ORBIT INSTA adapter must authenticate using **Client Credentials Grant** (never Authorization Code + PKCE for server-to-server):

```csharp
// ORBIT INSTA adapter example
var form = new Dictionary<string, string>
{
    ["grant_type"] = "client_credentials",
    ["client_id"] = "orbit-insta-service",
    ["client_secret"] = "<configured-secret>"
};

var response = await httpClient.PostAsync("/connect/token", new FormUrlEncodedContent(form));
var tokenResult = JsonSerializer.Deserialize<TokenResponse>(await response.Content.ReadAsStringAsync());

// Cache token until expiry, refresh when required
```

**Never expose client secret to browser JavaScript.** All ORBIT Trust authentication for ORBIT INSTA must be server-to-server.

## Key Management

### Development
- Development-only signing and encryption credentials
- Never reuse development credentials in production
- Use `OpenIddictConstants.Parameters.SigningKey` and `OpenIddictConstants.Parameters.EncryptionKey` with development keys

### Production
- Persistent signing and encryption credentials
- Secure secret/certificate storage (Azure Key Vault, AWS Secrets Manager, etc.)
- Documented key rotation procedure
- **No private key in Git**
- **No hardcoded production credentials**

## Implementation Priority Order

1. ✅ Add `.UseEntityFrameworkCore<OrbitTrustDbContext>()` and `.UsePostgreSQL()`
2. ✅ `.AddCore()` with AspNetCore, password flow, refresh flow, exchange code flow
3. ✅ `.AddServer()` with all endpoint paths, policies, token lifespans
4. ✅ `.AddValidation()` with revocation and resource validators
5. ✅ `.AddEfcoreStores<OrbitTrustDbContext>()` or `.AddOpenIddictStores<OrbitTrustDbContext>()`
6. ✅ Client registration and credential persistence in PostgreSQL
7. ✅ Scope registration
8. ✅ Token endpoint `/connect/token` configuration
9. ✅ Discovery metadata exposure
10. ✅ JWKS endpoint configuration
11. ✅ Service identity for ORBIT INSTA
12. ✅ HTTPS transport security (production)
13. ✅ OAuth 2.0 test suite execution

## Next Steps

1. Replace the minimal `OpenIddictServices.cs` with the full configuration
2. Verify token endpoint functionality with test client
3. Configure ORBIT INSTA service identity and credentials
4. Execute OAuth 2.0 test suite
5. Document key management procedure
6. Proceed to Phase 3 (Docker Compose fixes)

---

## File Changes Required

### Modify: `src/backend/src/Orbit.Trust.Api/OpenIddict/OpenIddictServices.cs`
Replace the minimal `AddOpenIddict()` with the full configuration shown above.

### Verify: `src/backend/src/Orbit.Trust.Api/Program.cs`
Ensure `builder.Services.OrbitTrustOpenIddict()` is called and the development seed runs before the app starts.

### Test: Execute OAuth 2.0 test suite against development infrastructure.