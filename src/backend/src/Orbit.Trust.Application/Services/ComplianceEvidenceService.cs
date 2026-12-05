using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for ComplianceEvidence operations.
/// </summary>
public class ComplianceEvidenceService : BaseService<ComplianceEvidence, Guid>, IComplianceEvidenceService
{
    public ComplianceEvidenceService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ComplianceEvidence>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(ce => ce.ProductId == productId)
            .OrderByDescending(ce => ce.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceEvidence>> GetByTenantAsync(Guid tenantId)
    {
        return await _dbSet
            .Where(ce => ce.TenantId == tenantId)
            .OrderByDescending(ce => ce.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceEvidence>> GetByCustomerAsync(Guid customerId)
    {
        return await _dbSet
            .Where(ce => ce.CustomerId == customerId)
            .OrderByDescending(ce => ce.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceEvidence>> GetByStatusAsync(string status)
    {
        return await _dbSet
            .Where(ce => ce.Status == status)
            .OrderByDescending(ce => ce.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceEvidence>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        return await _dbSet
            .Where(ce => ce.CreatedAt >= from && ce.CreatedAt <= to)
            .OrderByDescending(ce => ce.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceEvidence>> GetByLegalRoleAsync(string legalRole)
    {
        return await _dbSet
            .Where(ce => ce.LegalRole == legalRole)
            .OrderByDescending(ce => ce.CreatedAt)
            .ToListAsync();
    }

    public async Task<ComplianceEvidence> RegisterEvidenceAsync(ComplianceEvidence evidence)
    {
        evidence.Id = Guid.NewGuid();
        evidence.EvidenceId = GenerateEvidenceId();
        evidence.Status = "PENDING_REVIEW";
        evidence.CreatedAt = DateTime.UtcNow;
        evidence.UpdatedAt = DateTime.UtcNow;

        _dbSet.Add(evidence);
        await _context.SaveChangesAsync();
        return evidence;
    }

    public async Task<ComplianceEvidence> UpdateStatusAsync(Guid id, string status)
    {
        var evidence = await GetByIdAsync(id);
        if (evidence == null)
        {
            throw new InvalidOperationException($"Compliance evidence with ID {id} not found.");
        }

        evidence.Status = status;
        evidence.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return evidence;
    }

    public async Task<ComplianceEvidence> ReviewEvidenceAsync(Guid id, Guid reviewerId, string status, string? notes = null)
    {
        var evidence = await GetByIdAsync(id);
        if (evidence == null)
        {
            throw new InvalidOperationException($"Compliance evidence with ID {id} not found.");
        }

        evidence.Status = status;
        evidence.LastReviewedAt = DateTime.UtcNow;
        evidence.OperatorId = reviewerId;
        evidence.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrEmpty(notes))
        {
            evidence.EvidenceSummary = (evidence.EvidenceSummary ?? "") + $"\n[Review: {notes}]";
        }

        await _context.SaveChangesAsync();
        return evidence;
    }

    public async Task<IEnumerable<ComplianceEvidence>> GetDashboardAsync(
        Guid? productId = null,
        Guid? tenantId = null,
        Guid? customerId = null,
        string? status = null,
        DateTime? from = null,
        DateTime? to = null)
    {
        var query = _dbSet.AsQueryable();

        if (productId.HasValue)
            query = query.Where(ce => ce.ProductId == productId.Value);

        if (tenantId.HasValue)
            query = query.Where(ce => ce.TenantId == tenantId.Value);

        if (customerId.HasValue)
            query = query.Where(ce => ce.CustomerId == customerId.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(ce => ce.Status == status);

        if (from.HasValue)
            query = query.Where(ce => ce.CreatedAt >= from.Value);

        if (to.HasValue)
            query = query.Where(ce => ce.CreatedAt <= to.Value);

        return await query
            .OrderByDescending(ce => ce.CreatedAt)
            .ToListAsync();
    }

    public override async Task<ComplianceEvidence> CreateAsync(ComplianceEvidence entity)
    {
        return await RegisterEvidenceAsync(entity);
    }

    public override async Task<ComplianceEvidence?> UpdateAsync(Guid id, ComplianceEvidence entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }

    private static string GenerateEvidenceId()
    {
        return $"EVD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}