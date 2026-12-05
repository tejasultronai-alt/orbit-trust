using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.OpenIddict;

/// <summary>
/// OpenIddict extension methods for configuring OAuth 2.0 and OpenID Connect.
/// </summary>
public static class OpenIddictServices
{
    /// <summary>
    /// Configures OpenIddict for OAuth 2.0 and OpenID Connect.
    /// </summary>
    public static IServiceCollection OrbitTrustOpenIddict(this IServiceCollection services)
    {
        services.AddOpenIddict();

        return services;
    }
}