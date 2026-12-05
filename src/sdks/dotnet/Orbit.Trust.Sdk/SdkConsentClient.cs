using Orbit.Trust.Domain;

namespace Orbit.Trust.Sdk;

/// <summary>
/// SDK client for consent management operations.
/// Provides typed methods for creating, retrieving, and withdrawing consent records
/// via the ORBIT Trust API.
/// </summary>
public class SdkConsentClient
{
    private readonly OrbitTrustApiClient _apiClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="SdkConsentClient"/> class.
    /// </summary>
    /// <param name="apiClient">The ORBIT Trust API client with configured HttpClient.</param>
    public SdkConsentClient(OrbitTrustApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <summary>
    /// Creates a new consent record for the specified user and product.
    /// </summary>
    /// <param name="userId">The unique identifier of the data principal (user).</param>
    /// <param name="productCode">The code identifying the product/service.</param>
    /// <param name="purpose">The consent purpose describing why data is processed.</param>
    /// <param name="legalBasis">The legal basis for processing (e.g., 'consent', 'contract').</param>
    /// <returns>The created consent record with server-assigned ID.</returns>
    public async Task<ConsentRecord> CreateConsentAsync(
        string userId,
        string productCode,
        string purpose,
        string legalBasis)
    {
        var consent = new ConsentRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProductCode = productCode,
            Purpose = purpose,
            Basis = legalBasis,
            NoticeVersion = "2026-12-04-v2",
            GivenAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
            // IsActive is computed: true when WithdrawnAt is null
        };

        // TODO: In full implementation, call _apiClient.PostConsentAsync(...)
        // For now, return the constructed consent record
        return consent;
    }

    /// <summary>
    /// Retrieves consent records for a specific user and product.
    /// </summary>
    /// <param name="userId">The unique identifier of the data principal (user).</param>
    /// <param name="productCode">The code identifying the product/service.</param>
    /// <returns>A collection of active consent records.</returns>
    public async Task<IEnumerable<ConsentRecord>> GetConsentsByUserAndProductAsync(
        string userId,
        string productCode)
    {
        // TODO: In full implementation, call _apiClient.GetConsentsByUserAndProductAsync(...)
        // For now, return empty enumeration
        return System.Linq.Enumerable.Empty<ConsentRecord>();
    }

    /// <summary>
    /// Withdraws an existing consent record, marking it inactive.
    /// </summary>
    /// <param name="consentRecordId">The unique identifier of the consent record to withdraw.</param>
    /// <returns>The withdrawn consent record (IsActive computed from WithdrawnAt).</returns>
    public async Task<ConsentRecord> WithdrawConsentAsync(string consentRecordId)
    {
        // TODO: In full implementation, call _apiClient.WithdrawConsentAsync(consentRecordId)
        // For now, return a withdrawn consent record
        // IsActive is computed: withdrawn when WithdrawnAt is set
        return new ConsentRecord
        {
            Id = Guid.Parse(consentRecordId),
            WithdrawnAt = DateTime.UtcNow,
            WithdrawalAction = "stopped",
            UpdatedAt = DateTime.UtcNow
        };
    }
}