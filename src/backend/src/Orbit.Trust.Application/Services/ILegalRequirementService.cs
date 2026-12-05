using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service interface for LegalRequirement operations.
/// </summary>
public interface ILegalRequirementService : IBaseService<LegalRequirement, Guid>
{
    Task<IEnumerable<LegalRequirement>> GetByProductAsync(Guid productId);
    Task<IEnumerable<LegalRequirement>> GetByEffectiveDateRangeAsync(DateTime from, DateTime to);
    Task<IEnumerable<LegalRequirement>> GetByReviewStatusAsync(string status);
    Task<IEnumerable<LegalRequirement>> GetApplicableAsync(Guid productId, DateTime asOfDate);
    Task<LegalRequirement> CreateRequirementAsync(LegalRequirement requirement);
    Task<LegalRequirement> UpdateReviewStatusAsync(Guid id, string status, DateTime? verifiedAt = null);
    Task<LegalRequirement> CreateNewVersionAsync(Guid originalId, LegalRequirement newVersion);
}