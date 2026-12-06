using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for RetentionPolicy operations.
/// </summary>
public interface IRetentionPolicyService : IBaseService<RetentionPolicy, Guid>
{
    Task<IEnumerable<RetentionPolicy>> GetByProductAsync(Guid productId);
    Task<IEnumerable<RetentionPolicy>> GetByTenantAsync(Guid tenantId);
    Task<IEnumerable<RetentionPolicy>> GetByDataCategoryAsync(string dataCategory);
    Task<IEnumerable<RetentionPolicy>> GetActiveAsync();
    Task<IEnumerable<RetentionPolicy>> GetWithLegalHoldAsync();
    Task<RetentionPolicy> ApplyLegalHoldAsync(Guid id, string reason, Guid appliedBy);
    Task<RetentionPolicy> ReleaseLegalHoldAsync(Guid id, Guid releasedBy);
    Task<RetentionPolicy> CreatePolicyAsync(RetentionPolicy policy);
    Task<RetentionPolicy?> EvaluateRetentionAsync(Guid productId, string dataCategory, string processingPurpose);
}