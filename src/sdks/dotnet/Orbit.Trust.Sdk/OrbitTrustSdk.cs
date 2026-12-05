using Orbit.Trust.Contracts;

namespace Orbit.Trust.Sdk;

/// <summary>
/// Main SDK class providing typed client methods for ORBIT Trust services.
/// This SDK can be consumed by ORBIT INSTA or any other ORBIT ecosystem participant.
/// </summary>
public class OrbitTrustSdk
{
    /// <summary>
    /// Gets the consent client for consent management operations.
    /// </summary>
    public SdkConsentClient Consent => new SdkConsentClient(new OrbitTrustApiClient(HttpClient));

    /// <summary>
    /// Gets the HTTP client configured for ORBIT Trust API access.
    /// </summary>
    public HttpClient HttpClient { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="OrbitTrustSdk"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client configured with the ORBIT Trust API base address.</param>
    public OrbitTrustSdk(HttpClient httpClient)
    {
        HttpClient = httpClient;
    }
}