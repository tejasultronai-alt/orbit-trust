using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for RetentionPolicy operations.
/// </summary>
public class RetentionPolicyService : BaseService<RetentionPolicy, Guid>, IRetentionPolicyService
{
    public RetentionPolicyService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<RetentionPolicy>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(rp => rp.ProductId == productId)
            .OrderBy(rp => rp.DataCategory)
            .ToListAsync();
    }

    public async Task<IEnumerable<RetentionPolicy>> GetByTenantAsync(Guid tenantId)
    {
        return await _dbSet
            .Where(rp => rp.TenantId == tenantId)
            .OrderBy(rp => rp.DataCategory)
            .ToListAsync();
    }

    public async Task<IEnumerable<RetentionPolicy>> GetByDataCategoryAsync(string dataCategory)
    {
        return await _dbSet
            .Where(rp => rp.DataCategory == dataCategory)
            .OrderBy(rp => rp.ProductId)
            .ToListAsync();
    }

    public async Task<IEnumerable<RetentionPolicy>> GetActiveAsync()
    {
        return await _dbSet
            .Where(rp => rp.IsActive)
            .OrderBy(rp => rp.DataCategory)
            .ToListAsync();
    }

    public async Task<IEnumerable<RetentionPolicy>> GetWithLegalHoldAsync()
    {
        return await _dbSet
            .Where(rp => rp.LegalHold)
            .OrderBy(rp => rp.DataCategory)
            .ToListAsync();
    }

    public async Task<RetentionPolicy> ApplyLegalHoldAsync(Guid id, string reason, Guid appliedBy)
    {
        var policy = await GetByIdAsync(id);
        if (policy == null)
        {
            throw new InvalidOperationException($"Retention policy with ID {id} not found.");
        }

        policy.LegalHold = true;
        policy.HoldReason = reason;
        policy.HoldAppliedAt = DateTime.UtcNow;
        policy.HoldAppliedBy = appliedBy.ToString();
        policy.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return policy;
    }

    public async Task<RetentionPolicy> ReleaseLegalHoldAsync(Guid id, Guid releasedBy)
    {
        var policy = await GetByIdAsync(id);
        if (policy == null)
        {
            throw new InvalidOperationException($"Retention policy with ID {id} not found.");
        }

        policy.LegalHold = false;
        policy.HoldLiftedAt = DateTime.UtcNow;
        policy.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return policy;
    }

    public async Task<RetentionPolicy> CreatePolicyAsync(RetentionPolicy policy)
    {
        policy.Id = Guid.NewGuid();
        policy.IsActive = true;
        policy.CreatedAt = DateTime.UtcNow;
        policy.UpdatedAt = DateTime.UtcNow;

        _dbSet.Add(policy);
        await _context.SaveChangesAsync();
        return policy;
    }

    public async Task<RetentionPolicy?> EvaluateRetentionAsync(Guid productId, string dataCategory, string processingPurpose)
    {
        // Find the most specific matching policy
        var policy = await _dbSet
            .Where(rp => rp.ProductId == productId &&
                         rp.DataCategory == dataCategory &&
                         rp.IsActive &&
                         !rp.LegalHold &&
                         (rp.ProcessingPurpose == null || rp.ProcessingPurpose == processingPurpose))
            .OrderByDescending(rp => rp.ProcessingPurpose != null) // Prefer purpose-specific policies
            .FirstOrDefaultAsync();

        if (policy == null)
        {
            // Fallback to product-level policy without purpose
            policy = await _dbSet
                .Where(rp => rp.ProductId == productId &&
                             rp.DataCategory == dataCategory &&
                             rp.IsActive &&
                             !rp.LegalHold)
                .FirstOrDefaultAsync();
        }

        return policy;
    }

    public override async Task<RetentionPolicy> CreateAsync(RetentionPolicy entity)
    {
        return await CreatePolicyAsync(entity);
    }

    public override async Task<RetentionPolicy?> UpdateAsync(Guid id, RetentionPolicy entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }
}