using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for ProcessingActivity operations.
/// </summary>
public class ProcessingActivityService : BaseService<ProcessingActivity, Guid>, IProcessingActivityService
{
    public ProcessingActivityService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ProcessingActivity>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(pa => pa.ProductId == productId)
            .OrderBy(pa => pa.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProcessingActivity>> GetByOrganizationAsync(Guid organizationId)
    {
        return await _dbSet
            .Where(pa => pa.OrganizationId == organizationId)
            .OrderBy(pa => pa.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProcessingActivity>> GetByLegalRoleAsync(string legalRole)
    {
        return await _dbSet
            .Where(pa => pa.LegalRole == legalRole)
            .OrderBy(pa => pa.Name)
            .ToListAsync();
    }

    public async Task<ProcessingActivity?> GetByNameAsync(Guid productId, string name)
    {
        return await _dbSet
            .FirstOrDefaultAsync(pa => pa.ProductId == productId && pa.Name == name);
    }

    public override async Task<ProcessingActivity> CreateAsync(ProcessingActivity entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.CreateAsync(entity);
    }

    public override async Task<ProcessingActivity?> UpdateAsync(Guid id, ProcessingActivity entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }
}