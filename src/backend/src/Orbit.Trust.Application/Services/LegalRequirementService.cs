using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for LegalRequirement operations.
/// </summary>
public class LegalRequirementService : BaseService<LegalRequirement, Guid>, ILegalRequirementService
{
    public LegalRequirementService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<LegalRequirement>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(lr => lr.ProductId == productId || lr.ProductId == null)
            .OrderBy(lr => lr.EffectiveDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<LegalRequirement>> GetByEffectiveDateRangeAsync(DateTime from, DateTime to)
    {
        return await _dbSet
            .Where(lr => lr.EffectiveDate >= from && lr.EffectiveDate <= to)
            .OrderBy(lr => lr.EffectiveDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<LegalRequirement>> GetByReviewStatusAsync(string status)
    {
        return await _dbSet
            .Where(lr => lr.ReviewStatus == status)
            .OrderBy(lr => lr.EffectiveDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<LegalRequirement>> GetApplicableAsync(Guid productId, DateTime asOfDate)
    {
        return await _dbSet
            .Where(lr => (lr.ProductId == productId || lr.ProductId == null) &&
                         lr.EffectiveDate <= asOfDate &&
                         !lr.IsHistorical)
            .OrderBy(lr => lr.EffectiveDate)
            .ToListAsync();
    }

    public async Task<LegalRequirement> CreateRequirementAsync(LegalRequirement requirement)
    {
        requirement.Id = Guid.NewGuid();
        requirement.CreatedAt = DateTime.UtcNow;
        requirement.UpdatedAt = DateTime.UtcNow;
        requirement.IsHistorical = false;
        requirement.ReviewStatus = "pending_review";

        _dbSet.Add(requirement);
        await _context.SaveChangesAsync();
        return requirement;
    }

    public async Task<LegalRequirement> UpdateReviewStatusAsync(Guid id, string status, DateTime? verifiedAt = null)
    {
        var requirement = await GetByIdAsync(id);
        if (requirement == null)
        {
            throw new InvalidOperationException($"Legal requirement with ID {id} not found.");
        }

        requirement.ReviewStatus = status;
        requirement.LastVerifiedAt = verifiedAt ?? DateTime.UtcNow;
        requirement.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return requirement;
    }

    public async Task<LegalRequirement> CreateNewVersionAsync(Guid originalId, LegalRequirement newVersion)
    {
        var original = await GetByIdAsync(originalId);
        if (original == null)
        {
            throw new InvalidOperationException($"Legal requirement with ID {originalId} not found.");
        }

        // Mark original as historical
        original.IsHistorical = true;
        original.UpdatedAt = DateTime.UtcNow;

        // Create new version
        newVersion.Id = Guid.NewGuid();
        newVersion.CreatedAt = DateTime.UtcNow;
        newVersion.UpdatedAt = DateTime.UtcNow;
        newVersion.IsHistorical = false;
        newVersion.ReviewStatus = "pending_review";

        _dbSet.Add(newVersion);
        await _context.SaveChangesAsync();
        return newVersion;
    }

    public override async Task<LegalRequirement> CreateAsync(LegalRequirement entity)
    {
        return await CreateRequirementAsync(entity);
    }

    public override async Task<LegalRequirement?> UpdateAsync(Guid id, LegalRequirement entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }
}